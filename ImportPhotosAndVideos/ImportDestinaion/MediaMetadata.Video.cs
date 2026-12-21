using System;
using System.IO;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Reads recording dates from Matroska, WebM and AVCHD transport streams.
    /// </summary>
    //*******************************************************************************************************
    internal sealed partial class MediaMetadata
    {
        //===================================================================================================
        /// <summary>
        /// Reads an EBML variable-length ID or size without allocating an element payload.
        /// </summary>
        /// <param name="lPos">Byte position advanced as the encoded integer is consumed.</param>
        /// <param name="lEnd">Exclusive end of the enclosing element.</param>
        /// <param name="bId">True to retain the marker bit for an ID, false to decode a size.</param>
        //===================================================================================================
        private long Vint(
            ref long lPos,
            long lEnd,
            bool bId)
        {
            if (lPos >= lEnd)
                throw new EndOfStreamException();

            // The first set bit indicates how many bytes belong to this EBML integer.
            int nFirst = (int)Number(lPos++, 1);
            int nMask = 128;
            int nWidth = 1;

            while (nMask != 0 && (nFirst & nMask) == 0)
            {
                ++nWidth;
                nMask >>= 1;
            }

            if (nWidth > (bId ? 4 : 8) || nWidth - 1 > lEnd - lPos)
                throw new InvalidDataException();

            // Keep the marker bit in element IDs and strip it from encoded lengths.
            long lValue = bId ? nFirst : nFirst & (nMask - 1);

            for (int i = 1; i < nWidth; ++i)
                lValue = (lValue << 8) | Number(lPos++, 1);

            // An all-ones size field represents an unknown length that the caller must bound using the enclosing element.
            if (!bId && lValue == (1L << (7 * nWidth)) - 1)
                return -1;

            return lValue;
        }

        //===================================================================================================
        /// <summary>
        /// Matroska and WebM use signed nanoseconds relative to 2001 UTC in Segment/Info.
        /// </summary>
        /// <param name="lEnd">Exclusive end of the Matroska or WebM file.</param>
        //===================================================================================================
        private DateTime? Matroska(
            long lEnd
            )
        {
            long lPos = 0;

            if (Number(0, 4) != 0x1a45dfa3)
                return null;

            int nLevel = 0;

            while (lPos < lEnd)
            {
                long lId = Vint(ref lPos, lEnd, true);
                long lSize = Vint(ref lPos, lEnd, false);

                if (lSize < 0 && lId != 0x18538067)
                    return null;

                long lNext = lSize < 0 ? lEnd : End(lPos, lSize, lEnd);

                // Narrow the scan to Segment and then Info so dates in unrelated elements are ignored.
                if ((nLevel == 0 && lId == 0x18538067) || (nLevel == 1 && lId == 0x1549a966))
                {
                    ++nLevel;
                    lEnd = lNext;
                    continue;
                }

                if (nLevel == 2 && lId == 0x4461 && lSize == 8)
                {
                    DateTime dtmEpoch = new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                    return dtmEpoch.AddTicks(Number(lPos, 8) / 100);
                }

                lPos = lNext;
            }
            return null;
        }

        //===================================================================================================
        /// <summary>
        /// AVCHD user data is identified by its UUID and the MDPM signature.
        /// </summary>
        private static readonly byte[] s_aMdpm = {
            0x17, 0xee, 0x8c, 0x60, 0xf8, 0x4d, 0x11, 0xd9,
            0x8c, 0xd6, 0x08, 0, 0x20, 0x0c, 0x9a, 0x66,
            0x4d, 0x44, 0x50, 0x4d
        };

        //===================================================================================================
        /// <summary>
        /// Inspect at most the first MiB. Join payloads from the first video PES only,
        /// excluding TS headers, adaptation fields and interleaved audio packets.
        /// </summary>
        /// <param name="lEnd">Exclusive end of the transport stream.</param>
        private DateTime? Transport(
            long lEnd
            )
        {
            int nSync;

            // M2TS prefixes each transport packet with four timestamp bytes. Plain TS starts at the sync byte.
            int nStride;

            if (lEnd >= 192 && Number(4, 1) == 0x47 && (lEnd < 384 || Number(196, 1) == 0x47))
            {
                nSync = 4;
                nStride = 192;
            }
            else if (lEnd >= 188 && Number(0, 1) == 0x47)
            {
                nSync = 0;
                nStride = 188;
            }
            else
            {
                return null;
            }

            byte[] aPacket = new byte[188];
            byte[] aRecords = new byte[1 + 255 * 5];
            int nPid = -1;
            int nMatched = 0;
            int nLength = 0;
            int nZeros = 0;

            // Preserve the signature match across packet boundaries while limiting the scan to the file prefix.
            for (long lPos = nSync; lPos + 188 <= Math.Min(lEnd, 1024 * 1024); lPos += nStride)
            {
                Fetch(lPos, aPacket, aPacket.Length);

                if (aPacket[0] != 0x47)
                    break;

                if ((aPacket[1] & 0x80) != 0 || (aPacket[3] & 0xd0) != 0x10)
                    continue;

                int nStart = (aPacket[3] & 0x20) == 0 ? 4 : 5 + aPacket[4];
                int nCurrent = ((aPacket[1] & 31) << 8) | aPacket[2];

                // Select the video stream by its packet identifier before inspecting the payload.
                if ((aPacket[1] & 0x40) != 0 && nStart <= 179 &&
                    aPacket[nStart] == 0 && aPacket[nStart + 1] == 0 &&
                    aPacket[nStart + 2] == 1 && (aPacket[nStart + 3] & 0xf0) == 0xe0)
                {
                    if (nPid < 0)
                        nPid = nCurrent;
                    nStart += 9 + aPacket[nStart + 8];
                }

                if (nCurrent != nPid)
                    continue;

                // Match only video payload bytes so interleaved audio cannot break a partial signature.
                for (int i = nStart; i < aPacket.Length; ++i)
                {
                    byte byValue = aPacket[i];
                    if (nMatched < s_aMdpm.Length)
                    {
                        nMatched = byValue == s_aMdpm[nMatched] ? nMatched + 1 :
                            byValue == s_aMdpm[0] ? 1 : 0;

                        continue;
                    }

                    // Remove H.264 emulation-prevention bytes before counting five-byte records.
                    if (nZeros >= 2 && byValue == 3)
                    {
                        nZeros = 0;
                        continue;
                    }

                    nZeros = byValue == 0 ? nZeros + 1 : 0;
                    aRecords[nLength++] = byValue;

                    // The first record byte gives the number of five-byte records needed for a complete date search.
                    if (nLength == 1 + aRecords[0] * 5)
                    {
                        DateTime? dtmDate = RecordingDate(aRecords);

                        if (dtmDate.HasValue)
                            return dtmDate;

                        nMatched = nLength = nZeros = 0;
                    }
                }
            }
            return null;
        }

        //===================================================================================================
        /// <summary>
        /// MDPM packs the local calendar fields as BCD across records 0x18 and 0x19.
        /// </summary>
        /// <param name="aRecords">Recording metadata containing the packed date and time records.</param>
        //===================================================================================================
        private static DateTime? RecordingDate(
            byte[] aRecords
            )
        {
            for (int i = 1; i + 9 <= aRecords[0] * 5; i += 5)
            {
                if (aRecords[i] != 0x18 || aRecords[i + 5] != 0x19)
                    continue;

                // The first payload byte describes the zone. Retain the day shown on the camera.
                int[] aFields = new int[7];

                for (int j = 0; j < aFields.Length; ++j)
                {
                    // Skip the second record identifier between the month and day fields.
                    int nValue = aRecords[i + (j < 3 ? 2 : 3) + j];

                    if ((nValue & 15) > 9 || nValue > 0x99)
                        return null;

                    aFields[j] = (nValue >> 4) * 10 + (nValue & 15);
                }

                // The first two decoded fields hold the century and year within that century.
                int nYear = aFields[0] * 100 + aFields[1];

                if (nYear > 1601)
                {
                    return new DateTime(nYear, aFields[2], aFields[3], aFields[4], aFields[5], aFields[6]);
                }
            }

            return null;
        }
    }
}

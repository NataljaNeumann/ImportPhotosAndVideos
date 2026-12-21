using System;
using System.IO;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Reads capture dates from image headers, embedded previews and RIFF chunks.
    /// </summary>
    //*******************************************************************************************************
    internal sealed partial class MediaMetadata
    {
        //===================================================================================================
        /// <summary>
        /// RAF stores the offset and length of its EXIF-bearing JPEG in the fixed header.
        /// </summary>
        /// <param name="lEnd">Exclusive end of the RAF file in bytes.</param>
        //===================================================================================================
        private DateTime? Raf(
            long lEnd
            )
        {
            if (lEnd < 92 || !Text(0, 15).Equals("FUJIFILMCCD-RAW"))
                return null;
            long lStart = Number(84, 4);
            long lLimit = End(
                lStart,
                Number(88, 4),
                lEnd);
            return Jpeg(lStart, lLimit);
        }

        //===================================================================================================
        /// <summary>
        /// Walks JPEG marker lengths, stopping before compressed scan data.
        /// </summary>
        /// <param name="lStart">Offset of the JPEG start marker, including for embedded previews.</param>
        /// <param name="lEnd">Exclusive end of the JPEG data.</param>
        //===================================================================================================
        private DateTime? Jpeg(
            long lStart, 
            long lEnd
            )
        {
            if (lEnd - lStart < 2 || Number(lStart, 2) != 0xffd8)
                return null;

            long lPos = lStart + 2;

            while (lEnd - lPos >= 4 && Number(lPos++, 1) == 0xff)
            {
                // Consume marker padding before interpreting the segment identifier.
                long lMarker;
                do
                {
                    if (lPos >= lEnd)
                        return null;
                    lMarker = Number(lPos++, 1);
                } while (lMarker == 0xff);

                if (lMarker == 0xda || lMarker == 0xd9 || lEnd - lPos < 2)
                    break;

                // JPEG segment lengths include the two length bytes but exclude the marker itself.
                long lSize = Number(lPos, 2);

                if (lSize < 2 || lSize > lEnd - lPos)
                    break;

                if (lMarker == 0xe1 && lSize >= 8 && Text(lPos + 2, 6).Equals("Exif\0\0"))
                    return Tiff(lPos + 8, lPos + lSize);

                lPos += lSize;
            }
            return null;
        }

        //===================================================================================================
        /// <summary>
        /// Reads the PNG eXIf chunk without loading pixel data.
        /// </summary>
        /// <param name="lEnd">Exclusive end of the PNG file.</param>
        //===================================================================================================
        private DateTime? Png(
            long lEnd
            )
        {
            if (Number(0, 8) != unchecked((long)0x89504e470d0a1a0aUL))
                return null;

            // Each PNG chunk needs four bytes each for length, type and trailing checksum.
            for (long lPos = 8; lEnd - lPos >= 12; )
            {
                long lSize = Number(lPos, 4);

                if (lSize > lEnd - lPos - 12)
                    return null;

                string strTag = Text(lPos + 4, 4);

                if (strTag.Equals("eXIf"))
                    return Tiff(lPos + 8, lPos + 8 + lSize);

                if (strTag.Equals("IEND"))
                    break;

                lPos += lSize + 12;
            }
            return null;
        }

        //===================================================================================================
        /// <summary>
        /// Classic TIFF and TIFF-based RAW files share relative directory offsets.
        /// Inspect the primary directory and at most one EXIF directory, never thumbnail chains.
        /// </summary>
        /// <param name="lBase">Absolute position of the TIFF header used as the base for relative offsets.</param>
        /// <param name="lEnd">Exclusive end of the TIFF data.</param>
        //===================================================================================================
        private DateTime? Tiff(
            long lBase, 
            long lEnd
            )
        {
            if (lEnd - lBase < 8)
                return null;

            // Decode the byte order once and use it for all offsets relative to this TIFF header.
            long lHeader = Number(lBase, 4);
            bool bLittle = lHeader == 0x49492a00;

            if (!bLittle && lHeader != 0x4d4d002a)
                return null;

            long lOffset = Number(lBase + 4, 4, bLittle);
            DateTime? dtmDigitized = null;

            // Follow only the primary directory and its EXIF pointer, avoiding thumbnail chains and cycles.
            for (int nLevel = 0; nLevel < 2 && lOffset >= 8; ++nLevel)
            {
                if (lOffset > lEnd - lBase - 2)
                    break;

                long lPos = lBase + lOffset;
                long lCount = Number(lPos, 2, bLittle);

                lPos += 2;

                // A classic TIFF directory entry occupies twelve bytes, regardless of its field type.
                if (lCount > (lEnd - lPos) / 12)
                    break;

                lOffset = 0;
                for (int i = 0; i < lCount; ++i, lPos += 12)
                {
                    long lTag = Number(lPos, 2, bLittle);

                    // Only the EXIF subdirectory pointer and the two capture-related date tags are relevant.
                    if (lTag != 0x8769 && lTag != 0x9003 && lTag != 0x9004)
                        continue;

                    long lType = Number(lPos + 2, 2, bLittle);
                    long lLength = Number(lPos + 4, 4, bLittle);
                    long lValue = Number(lPos + 8, 4, bLittle);

                    // The pointer leads to another directory, whereas the ASCII date fields point to text.
                    if (lTag == 0x8769 && lType == 4 && lLength == 1)
                        lOffset = lValue;
                    else if (lType == 2 && lLength >= 19 && lLength <= 32 && lValue <= lEnd - lBase - lLength)
                    {
                        DateTime? dtmDate = CameraDate(Text(lBase + lValue, (int)lLength));

                        // Prefer the original capture time even if a digitization date appeared first.
                        if (lTag == 0x9003 && dtmDate.HasValue)
                            return dtmDate;

                        if (lTag == 0x9004)
                            dtmDigitized = dtmDate;
                    }
                }
            }
            return dtmDigitized;
        }

        //===================================================================================================
        /// <summary>
        /// RIFF stores WebP EXIF and AVI creation dates in word-aligned chunks.
        /// </summary>
        /// <param name="lEnd">Exclusive end of the RIFF file.</param>
        //===================================================================================================
        private DateTime? Riff(
            long lEnd
            )
        {
            if (!Text(0, 4).Equals("RIFF"))
                return null;

            long lLimit = End(8, Number(4, 4, true), lEnd);
            string strType = Text(8, 4);

            // WebP and AVI share RIFF framing but store dates in different chunks.
            if (!strType.Equals("WEBP") && !strType.Equals("AVI "))
                return null;

            return RiffChunks(12, lLimit,0);
        }

        //===================================================================================================
        /// <summary>
        /// Only enter AVI header and information lists. Skip the entire movie payload.
        /// </summary>
        /// <param name="lPos">Offset of the first chunk header in the list.</param>
        /// <param name="lEnd">Exclusive end of the enclosing RIFF container.</param>
        /// <param name="nDepth">Current nesting depth used to limit recursion.</param>
        //===================================================================================================
        private DateTime? RiffChunks(
            long lPos,
            long lEnd,
            int nDepth
            )
        {
            while (lEnd - lPos >= 8)
            {
                string strTag = Text(lPos, 4);
                long lSize = Number(lPos + 4, 4,true);

                lPos += 8;

                if (lSize > lEnd - lPos)
                    break;

                if (strTag.Equals("EXIF"))
                {
                    // Some writers include the JPEG EXIF prefix before the TIFF header in WebP.
                    int nPrefix = lSize >= 6 && Text(lPos, 6).Equals("Exif\0\0") ? 6 : 0;
                    return Tiff(lPos + nPrefix, lPos + lSize);
                }

                if ((strTag.Equals("IDIT") || strTag.Equals("ICRD")) && lSize <= 128)
                {
                    DateTime? dtmDate = CameraDate(Text(lPos, (int)lSize));
                    if (dtmDate.HasValue)
                        return dtmDate;
                }

                // Descend only into header lists to avoid walking compressed audio and video data.
                if (strTag.Equals("LIST") && lSize >= 4 && nDepth < 3)
                {
                    string strList = Text(lPos, 4);
                    if (strList.Equals("hdrl") || strList.Equals("INFO"))
                    {
                        DateTime? dtmDate = RiffChunks(
                            lPos + 4,
                            lPos + lSize,
                            nDepth + 1);

                        if (dtmDate.HasValue)
                            return dtmDate;
                    }
                }

                // An odd-sized RIFF chunk has a padding byte outside its declared payload.
                lPos += lSize + (lSize & 1);
            }
            return null;
        }
    }
}

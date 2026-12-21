using System;
using System.Collections.Generic;
using System.IO;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Resolves dates in ISO base media containers, including HEIF images and QuickTime movies.
    /// </summary>
    //*******************************************************************************************************
    internal sealed partial class MediaMetadata
    {

        //===================================================================================================
        /// <summary>
        /// Payload range of a single ISO base media box, excluding its header.
        /// </summary>
        //===================================================================================================
        private struct Box
        {
            internal long Start;
            internal long Limit;
            internal string Tag;
            internal long Length => Limit - Start;
        }

        //===================================================================================================
        /// <summary>
        /// Skips media payloads by offset, including extended 64-bit box sizes.
        /// </summary>
        /// <param name="lPos">Offset of the first child box header.</param>
        /// <param name="lLimit">Exclusive end of the parent box or file.</param>
        //===================================================================================================
        private IEnumerable<Box> Boxes(
            long lPos, 
            long lLimit
            )
        {
            while (lLimit - lPos >= 8)
            {
                long lSize = Number(lPos, 4);
                string strTag = Text(lPos + 4, 4);
                int nHeader = 8;

                // A size of one selects an extended header. Zero extends the box to the parent boundary.
                if (lSize == 1)
                {
                    if (lLimit - lPos < 16)
                        yield break;

                    lSize = Number(lPos + 8, 8);
                    nHeader = 16;
                }
                else if (lSize == 0)
                {
                    lSize = lLimit - lPos;
                }

                if (lSize < nHeader || lSize > lLimit - lPos)
                    yield break;

                yield return new Box { Tag = strTag, Start = lPos + nHeader, Limit = lPos + lSize };

                lPos += lSize;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Prefer explicit camera metadata over the creation time of a movie or media track.
        /// </summary>
        /// <param name="lEnd">Exclusive end of the media file.</param>
        //===================================================================================================
        private DateTime? Iso(long lEnd)
        {
            DateTime? dtmMovie = null;
            DateTime? dtmTrack = null;

            foreach (Box oBox in Boxes(0, lEnd))
            {
                // A still image can carry its metadata at the top level without a movie box.
                if (oBox.Tag.Equals("meta"))
                {
                    DateTime? dtmImage = Meta(oBox);

                    if (dtmImage.HasValue)
                        return dtmImage;
                }

                if (!oBox.Tag.Equals("moov"))
                    continue;

                foreach (Box oChild in Boxes(oBox.Start, oBox.Limit))
                {
                    DateTime? dtmDate = null;

                    // Keep header times as fallbacks while looking for an explicit recording date.
                    switch (oChild.Tag)
                    {
                        case "mvhd":
                            dtmMovie = MovieTime(oChild);
                            break;
                        case "trak":
                            if (!dtmTrack.HasValue)
                                dtmTrack = TrackTime(oChild);
                            break;
                        case "meta":
                            dtmDate = Meta(oChild);
                            break;
                        case "udta":
                            dtmDate = UserData(oChild);
                            break;
                        case "uuid":
                            // Canon CR3 encapsulates TIFF directories in a vendor-specific box.
                            if (oChild.Length >= 16 && Number(oChild.Start, 8) == unchecked((long)0x85c0b687820f11e0UL) &&
                                Number(oChild.Start + 8, 8) == unchecked((long)0x8111f4ce462b6a48UL))
                            {
                                foreach (Box oCanon in Boxes(oChild.Start + 16, oChild.Limit))
                                    if (oCanon.Tag.Equals("CMT2"))
                                        dtmDate = Tiff(oCanon.Start, oCanon.Limit);
                            }
                            break;
                    }

                    if (dtmDate.HasValue)
                        return dtmDate;
                }
            }

            return dtmMovie ?? dtmTrack;
        }

        //===================================================================================================
        /// <summary>
        /// Version 0 uses 32-bit seconds since 1904 UTC, version 1 uses 64 bits.
        /// </summary>
        /// <param name="oHeader">Movie or media header containing the version and creation timestamp.</param>
        //===================================================================================================
        private DateTime? MovieTime(
            Box oHeader
            )
        {
            if (oHeader.Length < 8)
                return null;

            long lVersion = Number(oHeader.Start, 1);

            if (lVersion > 1 || (lVersion == 1 && oHeader.Length < 12))
                return null;

            long lSeconds = Number(oHeader.Start + 4, lVersion == 0 ? 4 : 8);

            // Reject placeholder values before converting seconds from the QuickTime epoch.
            if (lSeconds <= 0 || lSeconds == uint.MaxValue)
                return null;

            return new DateTime(1904, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(lSeconds);
        }

        //===================================================================================================
        /// <summary>
        /// Look in the media header when the movie has no usable creation time.
        /// </summary>
        /// <param name="oTrack">Track box whose media header may supply the fallback timestamp.</param>
        //===================================================================================================
        private DateTime? TrackTime(Box oTrack)
        {
            foreach (Box oBox in Boxes(oTrack.Start, oTrack.Limit))
            {
                if (oBox.Tag.Equals("mdia"))
                {
                    foreach (Box oChild in Boxes(oBox.Start, oBox.Limit))
                    {
                        if (oChild.Tag.Equals("mdhd"))
                        {
                            return MovieTime(oChild);
                        }
                    }
                }
            }

            return null;
        }

        //===================================================================================================
        /// <summary>
        /// QuickTime user data may store a date directly or under an Apple metadata key.
        /// </summary>
        /// <param name="oParent">User data box containing date entries or nested metadata.</param>
        //===================================================================================================
        private DateTime? UserData(
            Box oParent
            )
        {
            foreach (Box oBox in Boxes(oParent.Start, oParent.Limit))
            {
                if (oBox.Tag.Equals("meta"))
                {
                    DateTime? dtmDate = Meta(oBox);
                    if (dtmDate.HasValue)
                        return dtmDate;
                }
                else if (oBox.Length >= 4 && Number(oBox.Start - 4, 4) == 0xa9646179)
                {
                    int nSize = (int)Number(oBox.Start, 2);
                    if (nSize <= 128 && nSize <= oBox.Length - 4)
                        return CameraDate(Text(oBox.Start + 4, nSize));
                }
            }
            return null;
        }

        //===================================================================================================
        /// <summary>
        /// Resolve metadata by item ID or key index, independent of child box order.
        /// </summary>
        /// <param name="oMeta">Metadata box containing item references or keyed values.</param>
        //===================================================================================================
        private DateTime? Meta(
            Box oMeta
            )
        {
            if (oMeta.Length < 8)
                return null;

            // QuickTime can omit the four full-box version and flag bytes.
            long lStart = oMeta.Start + (Number(oMeta.Start, 4) == 0 ? 4 : 0);
            Box oLocation = default;
            Box oData = default;
            Box oList = default;
            long lExif = -1;
            long lKey = -1;

            // Collect references first because an item can precede the box that describes it.
            foreach (Box oBox in Boxes(lStart, oMeta.Limit))
            {
                switch (oBox.Tag)
                {
                    case "iinf": lExif = ExifItem(oBox); break;
                    case "iloc": oLocation = oBox; break;
                    case "idat": oData = oBox; break;
                    case "keys": lKey = CreationKey(oBox); break;
                    case "ilst": oList = oBox; break;
                }
            }

            if (lExif >= 0 && oLocation.Length >= 8)
                return LocatedExif(oLocation, oData, lExif);

            // Apple metadata uses the numeric key index as the item type in the value list.
            foreach (Box oItem in Boxes(oList.Start, oList.Limit))
            {
                long lIndex = Number(oItem.Start - 4, 4);

                // Accept the indexed creation key and the legacy QuickTime date tag.
                if (lIndex != lKey && lIndex != 0xa9646179)
                    continue;

                foreach (Box oValue in Boxes(oItem.Start, oItem.Limit))
                    if (oValue.Tag.Equals("data") && oValue.Length > 8 && oValue.Length <= 136)
                        return CameraDate(Text(oValue.Start + 8, (int)oValue.Length - 8));
            }
            return null;
        }

        //===================================================================================================
        /// <summary>
        /// Apple key numbers are one-based in the associated item list.
        /// </summary>
        /// <param name="oKeys">Apple metadata key table to search for the creation date.</param>
        //===================================================================================================
        private long CreationKey(
            Box oKeys
            )
        {
            const string c_strKey = "com.apple.quicktime.creationdate";
            int nIndex = 0;

            foreach (Box oKey in Boxes(oKeys.Start + 8, oKeys.Limit))
            {
                ++nIndex;
                if (oKey.Tag.Equals("mdta") &&
                    oKey.Length == c_strKey.Length &&
                    Text(oKey.Start, c_strKey.Length).Equals(c_strKey))
                {
                    return nIndex;
                }
            }
            return -1;
        }

        //===================================================================================================
        /// <summary>
        /// HEIF item info entries use 16-bit IDs in version 2 and 32-bit IDs in version 3.
        /// </summary>
        /// <param name="oInfo">Item information box containing the HEIF item descriptions.</param>
        //===================================================================================================
        private long ExifItem(
            Box oInfo
            )
        {
            if (oInfo.Length < 6)
                return -1;

            long lStart = oInfo.Start + (Number(oInfo.Start, 1) == 0 ? 6 : 8);

            foreach (Box oItem in Boxes(lStart, oInfo.Limit))
            {
                if (!oItem.Tag.Equals("infe") || oItem.Length < 12)
                    continue;

                long lVersion = Number(oItem.Start, 1);

                // The item ID width changes between versions and shifts the following item type.
                int nWidth = lVersion == 2 ? 2 : 4;

                if ((lVersion == 2 || lVersion == 3) &&
                    oItem.Length >= 10 + nWidth &&
                    Text(oItem.Start + 6 + nWidth, 4).Equals("Exif"))
                {
                    return Number(oItem.Start + 4, nWidth);
                }
            }
            return -1;
        }

        //===================================================================================================
        /// <summary>
        /// Consumes one variable-width unsigned field within its enclosing box.
        /// </summary>
        /// <param name="lPos">Current byte offset, advanced past the field on success.</param>
        /// <param name="nBytes">Width of the unsigned field in bytes.</param>
        /// <param name="lEnd">Exclusive end of the containing box.</param>
        //===================================================================================================
        private long Field(
            ref long lPos,
            int nBytes,
            long lEnd
            )
        {
            long lStart = lPos;

            // Check that the entire field fits before advancing to the next variable-width value.
            lPos = End(lStart, nBytes, lEnd);
            long lValue = Number(lStart, nBytes);

            if (lValue < 0)
                throw new InvalidDataException();

            return lValue;
        }

        //===================================================================================================
        /// <summary>
        /// Resolves contiguous HEIF EXIF items in the same file or in an idat box.
        /// </summary>
        /// <param name="oLocation">Item location box describing offsets and lengths.</param>
        /// <param name="oData">Item data box for extents relative to its payload.</param>
        /// <param name="lExif">Identifier of the EXIF item to locate.</param>
        //===================================================================================================
        private DateTime? LocatedExif(
            Box oLocation,
            Box oData,
            long lExif
            )
        {
            long lVersion = Number(oLocation.Start, 1);

            if (lVersion > 2)
                return null;

            // Each nibble in the layout word specifies a field width in bytes.
            int nWidths = (int)Number(oLocation.Start + 4, 2);
            int nOffset = nWidths >> 12;
            int nLength = (nWidths >> 8) & 15;
            int nBase = (nWidths >> 4) & 15;
            int nIndex = lVersion == 0 ? 0 : nWidths & 15;

            // Version two widens both the item count and the item identifiers to four bytes.
            int nId = lVersion == 2 ? 4 : 2;
            long lPos = oLocation.Start + 6;
            long lEnd = oLocation.Limit;
            long lItems = Field(ref lPos, nId, lEnd);

            for (long i = 0; i < lItems; ++i)
            {
                long lId = Field(ref lPos, nId, lEnd);
                long lMethod = lVersion == 0 ? 0 : Field(ref lPos, 2, lEnd) & 15;
                long lReference = Field(ref lPos, 2, lEnd);
                long lBase = Field(ref lPos, nBase, lEnd);
                int nCount = (int)Field(ref lPos, 2, lEnd);

                // Skip all extents of unrelated items to reach the next item header.
                if (lId != lExif)
                {
                    lPos = End(lPos, nCount * (nIndex + nOffset + nLength), lEnd);
                    continue;
                }

                if (lReference != 0 || lMethod > 1 || nCount != 1)
                    return null;

                Field(ref lPos, nIndex, lEnd);

                long lOffset = Field(ref lPos, nOffset, lEnd);
                long lSize = Field(ref lPos, nLength, lEnd);

                // Resolve the offset against either the file or the embedded item data payload.
                long lStart = checked((lMethod == 0 ? 0 : oData.Start) + lBase + lOffset);
                long lLimit = End(lStart, lSize, lMethod == 0 ? m_oStream.Length : oData.Limit);

                if (lSize < 12)
                    return null;

                // The four-byte TIFF displacement is relative to the byte after that field.
                long lTiff = End(lStart + 4, Number(lStart, 4), lLimit);
                return Tiff(lTiff, lLimit);
            }
            return null;
        }
    }
}

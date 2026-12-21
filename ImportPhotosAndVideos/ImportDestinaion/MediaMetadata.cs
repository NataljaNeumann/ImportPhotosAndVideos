using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Reads only the metadata needed to name a group. One instance owns the read budget
    /// for the entire file, including directories nested inside other containers.
    /// </summary>
    //*******************************************************************************************************
    internal sealed partial class MediaMetadata
    {
        //===================================================================================================
        /// <summary>
        /// Specifies a supported media file format.
        /// </summary>
        /// <remarks>Identifies image, raw camera, and media container formats.</remarks>
        private enum Format { Unknown, Jpeg, Tiff, Raf, Png, Riff, Iso, Transport, Matroska }

        //===================================================================================================
        /// <summary>
        /// Possible formats of meta data
        /// </summary>
        private static readonly string[] s_astrDateFormats = {
            "yyyy:MM:dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss", "yyyy/MM/dd HH:mm:ss",
            "ddd MMM d HH:mm:ss yyyy", "yyyy-MM-dd", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFK",
            "yyyy-MM-dd'T'HH:mm:ssK"
        };

        private readonly Stream m_oStream;
        private readonly long m_lLength;
        private readonly byte[] m_aNumber = new byte[8];
        private int m_nReads = 32768;
        private int m_nBytes = 4 * 1024 * 1024;


        //===================================================================================================
        /// <summary>
        /// Starts a bounded metadata scan using the length of the supplied stream.
        /// </summary>
        /// <param name="oStream">Readable, seekable stream owned by the caller.</param>
        //===================================================================================================
        private MediaMetadata(Stream oStream)
        {
            m_oStream = oStream;
            m_lLength = oStream.Length;
        }

        //===================================================================================================
        /// <summary>
        /// Always dispatch by the original extension, even for an anonymous staging file.
        /// </summary>
        /// <param name="strName">The name of path of a file</param>
        //===================================================================================================
        private static Format Identify(string strName)
        {
            switch (Path.GetExtension(strName).ToLowerInvariant())
            {
                case ".jpg": 
                case ".jpeg": 
                    return Format.Jpeg;

                // Several RAW formats expose their capture date through the same TIFF directory layout.
                case ".tif": 
                case ".tiff": 
                case ".cr2": 
                case ".nef":
                case ".arw": 
                case ".dng": 
                    return Format.Tiff;
                case ".raf": 
                    return Format.Raf;
                case ".png": 
                    return Format.Png;

                // WebP images and AVI movies both use RIFF chunks.
                case ".webp": 
                case ".avi": 
                    return Format.Riff;

                // Still images and movies share the ISO box reader even though their date fields differ.
                case ".heic": 
                case ".heif": 
                case ".cr3":
                case ".mov": 
                case ".mp4": 
                case ".m4v": 
                case ".3gp": 
                    return Format.Iso;

                // The transport reader detects the packet prefix from the bytes, independently of the extension.
                case ".m2ts": 
                case ".mts": 
                    return Format.Transport;
                case ".mkv": 
                case ".webm": 
                    return Format.Matroska;
                default: 
                    return Format.Unknown;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Determines whether staging this portable file can supply a date.
        /// </summary>
        /// <param name="strName">Original file name whose extension selects the parser.</param>
        //===================================================================================================
        internal static bool Supports(string strName) => Identify(strName) != Format.Unknown;

        //===================================================================================================
        /// <summary>
        /// Returns null on missing, inaccessible, malformed or unsupported metadata.
        /// </summary>
        /// <param name="strPath">Local file path, never a portable device object ID.</param>
        /// <param name="strName">Original name used to select the reader.</param>
        //===================================================================================================
        internal static DateTime? Read(
            string strPath,
            string strName)
        {
            Format eFormat = Identify(strName);

            // Skip opening the file when its original extension has no metadata reader.
            if (eFormat == Format.Unknown || string.IsNullOrEmpty(strPath))
                return null;

            try
            {
                using (FileStream oFile = File.OpenRead(strPath))
                {
                    MediaMetadata oReader = new MediaMetadata(oFile);
                    long lEnd = oReader.m_lLength;

                    // Give each parser the actual stream length as its outermost boundary.
                    switch (eFormat)
                    {
                        case Format.Jpeg: return oReader.Jpeg(0, lEnd);
                        case Format.Tiff: return oReader.Tiff(0, lEnd);
                        case Format.Raf: return oReader.Raf(lEnd);
                        case Format.Png: return oReader.Png(lEnd);
                        case Format.Riff: return oReader.Riff(lEnd);
                        case Format.Iso: return oReader.Iso(lEnd);
                        case Format.Transport: return oReader.Transport(lEnd);
                        case Format.Matroska: return oReader.Matroska(lEnd);
                    }
                }
            }
            catch (InvalidDataException) { }
            // Treat unreadable or malformed metadata as a missing date so the caller can try its next source.
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            catch (ArgumentException) { }
            catch (OverflowException) { }
            return null;
        }

        //===================================================================================================
        /// <summary>
        /// Checks an untrusted offset without overflowing the sum of offset and length.
        /// </summary>
        /// <param name="lStart">First byte of the range.</param>
        /// <param name="lSize">Length of the range in bytes.</param>
        /// <param name="lLimit">Exclusive upper bound of the enclosing range.</param>
        //===================================================================================================
        private static long End(
            long lStart,
            long lSize,
            long lLimit
            )
        {
            if (lStart < 0 || lSize < 0 || lStart > lLimit - lSize)
                throw new InvalidDataException();

            return lStart + lSize;
        }

        //===================================================================================================
        /// <summary>
        /// Bounds both fragmented metadata and total I/O. Short reads are legal.
        /// </summary>
        /// <param name="lPos">Absolute byte offset to read from.</param>
        /// <param name="aBuffer">Buffer to fill starting at index zero.</param>
        /// <param name="nCount">Number of bytes required for the field.</param>
        //===================================================================================================
        private void Fetch(
            long lPos,
            byte[] aBuffer,
            int nCount)
        {
            End(lPos, nCount, m_lLength);

            // Limit both tiny scattered reads and the total amount of data consumed by this scan.
            if (--m_nReads < 0 || (m_nBytes -= nCount) < 0)
                throw new InvalidDataException();

            if (m_oStream.Position != lPos)
                m_oStream.Position = lPos;

            int nDone = 0;

            // A stream may return a partial field before reaching the end of the file.
            while (nDone < nCount)
            {
                int nRead = m_oStream.Read(
                    aBuffer,
                    nDone,
                    nCount - nDone);

                if (nRead == 0)
                    throw new EndOfStreamException();

                nDone += nRead;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Decodes up to eight bytes with the byte order declared by the format.
        /// </summary>
        /// <param name="lPos">Absolute byte offset of the integer.</param>
        /// <param name="nWidth">Number of bytes in the encoded value.</param>
        /// <param name="bLittle">True for little-endian fields, false for big-endian fields.</param>
        //===================================================================================================        
        private long Number(
            long lPos,
            int nWidth,
            bool bLittle = false
            )
        {
            if (nWidth < 0 || nWidth > 8)
                throw new InvalidDataException();

            if (nWidth == 0)
                return 0;

            Fetch(
                lPos,
                m_aNumber,
                nWidth);

            // Assemble bytes explicitly so the file's byte order is independent of the host.
            long lValue = 0;

            for (int i = 0; i < nWidth; ++i)
                lValue = (lValue << 8) | m_aNumber[bLittle ? nWidth - 1 - i : i];

            return lValue;
        }

        //===================================================================================================
        /// <summary>
        /// Only small identifiers and date strings are read as text.
        /// </summary>
        /// <param name="lPos">Absolute byte offset of the text.</param>
        /// <param name="nSize">Encoded field length in bytes.</param>
        //===================================================================================================
        private string Text(
            long lPos,
            int nSize
            )
        {
            if (nSize < 0 || nSize > 128)
                throw new InvalidDataException();

            byte[] aBytes = new byte[nSize];

            Fetch(lPos, aBytes, nSize);

            return Encoding.ASCII.GetString(aBytes);
        }

        //===================================================================================================
        /// <summary>
        /// Preserves the camera's calendar day for timestamps with a recorded offset.
        /// </summary>
        /// <param name="strText">Timestamp text extracted from the media metadata.</param>
        //===================================================================================================
        private static DateTime? CameraDate(string strText)
        {
            DateTimeOffset dtmResult;

            if (DateTimeOffset.TryParseExact(
                strText.Trim('\0', ' ', '\r', '\n'),
                s_astrDateFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal,
                out dtmResult) && dtmResult.Year > 1601)
            {
                return dtmResult.DateTime;
            }

            return null;
        }
    }
}

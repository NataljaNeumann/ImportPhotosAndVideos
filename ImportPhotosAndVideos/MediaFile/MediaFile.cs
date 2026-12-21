using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Objects of this class represent information about media files
    /// </summary>
    //*******************************************************************************************************
    public class MediaFile :
        IMediaFile, 
        IComparable<MediaFile>, 
        IEquatable<MediaFile>
    {
        //===================================================================================================
        /// <summary>
        /// The name of the file
        /// </summary>
        public string FileName { get; private set; }

        //===================================================================================================
        /// <summary>
        /// The size of the file
        /// </summary>
        public long Size { get; private set; }

        //===================================================================================================
        /// <summary>
        /// The last write time
        /// </summary>
        public DateTime LastWriteTime { get; private set; }

        //===================================================================================================
        /// <summary>
        /// Optional content date for naming. It is not part of the source identity.
        /// </summary>
        internal DateTime? ContentDate { get; set; }

        //===================================================================================================
        /// <summary>
        /// The location of the file
        /// </summary>
        public string Location { get; private set; }

        //===================================================================================================
        /// <summary>
        /// DeviceId of the source device
        /// </summary>
        public string SourceDeviceId { get; private set; }

        //===================================================================================================
        /// <summary>
        /// The source directory of the file
        /// </summary>
        public string SourceDirectory { get; private set; }

        //===================================================================================================
        /// <summary>
        /// Captures the original file metadata and source location used for import planning.
        /// </summary>
        /// <param name="strFileName">Name of the file</param>
        /// <param name="lSize">Source length in bytes, or a negative value when unknown.</param>
        /// <param name="dtmLastWriteTime">Last write time, or DateTime.MinValue when unknown.</param>
        /// <param name="strSourceDeviceId">DeviceId of the source device</param>
        /// <param name="strLocation">Location of the file, if known</param>
        /// <param name="strSourceDirectory">Source-relative parent path, 
        /// empty at the root.</param>
        /// <param name="dtmContentDate">Authored, created or embedded date for naming.</param>
        //===================================================================================================
        public MediaFile(
            string strFileName, 
            long lSize, 
            DateTime dtmLastWriteTime, 
            string strSourceDeviceId, 
            string strLocation,
            string strSourceDirectory = "",
            DateTime? dtmContentDate = null
            )
        {
            FileName = strFileName;
            Size = lSize;
            LastWriteTime = dtmLastWriteTime;

            // Keep the capture date separate from the modification time used for history matching.
            ContentDate = dtmContentDate;
            SourceDeviceId = strSourceDeviceId;
            Location = strLocation;

            // Use one representation for the source root so history keys survive an XML round trip.
            SourceDirectory = strSourceDirectory ?? String.Empty;
        }

        #region IComparable<MediaFile> Member

        //===================================================================================================
        /// <summary>
        /// Orders source files by name, size, source identity, directory and modification time.
        /// </summary>
        /// <param name="oOther">The other media file</param>
        /// <returns>-1 if this is smaller, 0 if equal, 1 if bigger than other</returns>
        //===================================================================================================
        public int CompareTo(MediaFile oOther)
        {
            int nResult = FileName.CompareTo(oOther.FileName);
            if (nResult != 0)
                return nResult;

            nResult = Size.CompareTo(oOther.Size);
            if (nResult != 0)
                return nResult;

            // Identical file names and lengths can occur on different cameras or in different source folders.
            nResult = SourceDeviceId.CompareTo(oOther.SourceDeviceId);
            if (nResult != 0)
                return nResult;

            nResult = String.CompareOrdinal(SourceDirectory, oOther.SourceDirectory);
            if (nResult != 0) 
                return nResult;

            return LastWriteTime.CompareTo(oOther.LastWriteTime);
        }

        #endregion

        #region IEquatable<MediaFile> Member

        //===================================================================================================
        /// <summary>
        /// Checks whether the source identity, original path, size and modification time match.
        /// </summary>
        /// <param name="oOther">Other media file</param>
        /// <returns>true iff the media files are considered equal</returns>
        //===================================================================================================
        public bool Equals(
            MediaFile oOther
            )
        {
            // Location can change across sessions.
            // Equality uses the source identity recorded in the XML.
            return
                Size.Equals(oOther.Size) &&
                LastWriteTime.Equals(oOther.LastWriteTime) &&
                FileName.Equals(oOther.FileName) &&
                SourceDeviceId.Equals(oOther.SourceDeviceId) &&
                SourceDirectory.Equals(oOther.SourceDirectory);
        }

        #endregion

        //===================================================================================================
        /// <summary>
        /// Combines the source metadata used for equality into a dictionary hash code.
        /// </summary>
        /// <returns>Hash code</returns>
        //===================================================================================================
        public override int GetHashCode()
        {
            return
                Size.GetHashCode() ^
                LastWriteTime.GetHashCode() ^
                FileName.GetHashCode() ^
                SourceDeviceId.GetHashCode() ^
                SourceDirectory.GetHashCode();
        }
    }
}

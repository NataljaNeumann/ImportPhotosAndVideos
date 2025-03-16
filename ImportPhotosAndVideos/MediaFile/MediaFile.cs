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
        /// Constructs a new media file object
        /// </summary>
        /// <param name="strFileName">Name of the file</param>
        /// <param name="lSize">Size of the file</param>
        /// <param name="dtmLastWriteTime">Last write time of the file</param>
        /// <param name="strSourceDeviceId">DeviceId of the source device</param>
        /// <param name="strLocation">Location of the file, if known</param>
        //===================================================================================================
        public MediaFile(
            string strFileName, 
            long lSize, 
            DateTime dtmLastWriteTime, 
            string strSourceDeviceId, 
            string strLocation
            )
        {
            FileName = strFileName;
            Size = lSize;
            LastWriteTime = dtmLastWriteTime;
            SourceDeviceId = strSourceDeviceId;
            Location = strLocation;
        }

        #region IComparable<MediaFile> Member

        //===================================================================================================
        /// <summary>
        /// Compares this media file to another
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
            nResult = SourceDeviceId.CompareTo(oOther.SourceDeviceId);
            if (nResult != 0)
                return nResult;
            return LastWriteTime.CompareTo(oOther.LastWriteTime);
        }

        #endregion

        #region IEquatable<MediaFile> Member

        //===================================================================================================
        /// <summary>
        /// Compares this element with the other
        /// </summary>
        /// <param name="oOther">Other media file</param>
        /// <returns>true iff the media files are considered equal</returns>
        //===================================================================================================
        public bool Equals(
            MediaFile oOther
            )
        {
            return
                Size.Equals(oOther.Size) &&
                LastWriteTime.Equals(oOther.LastWriteTime) &&
                FileName.Equals(oOther.FileName) &&
                SourceDeviceId.Equals(oOther.SourceDeviceId);
        }

        #endregion

        //===================================================================================================
        /// <summary>
        /// Returns hash code for this MediaFile
        /// </summary>
        /// <returns>Hash code</returns>
        //===================================================================================================
        public override int GetHashCode()
        {
            return
                Size.GetHashCode() ^
                LastWriteTime.GetHashCode() ^
                FileName.GetHashCode() ^
                SourceDeviceId.GetHashCode();
        }
    }
}

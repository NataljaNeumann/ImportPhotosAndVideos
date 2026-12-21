using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Objects that implement this interface represent media files
    /// </summary>
    //*******************************************************************************************************
    public interface IMediaFile
    {
        //===================================================================================================
        /// <summary>
        /// The name of the file, without directories
        /// </summary>
        string FileName { get; }

        //===================================================================================================
        /// <summary>
        /// Gets the size of the media file in bytes
        /// A negative size indicates that the device did not supply a length.
        /// </summary>
        long Size { get; }

        //===================================================================================================
        /// <summary>
        /// Gets last write time
        /// </summary>
        DateTime LastWriteTime { get; }

        //===================================================================================================
        /// <summary>
        /// Gets device if of the source device
        /// </summary>
        string SourceDeviceId { get; }

        //===================================================================================================
        /// <summary>
        /// Device-relative folder, empty for the root.
        /// </summary>
        string SourceDirectory { get; }

        //===================================================================================================
        /// <summary>
        /// The location of the file
        /// A live source uses a file path or a WPD object ID. History records omit this transient value.
        /// </summary>
        string Location { get;  }
    }
}

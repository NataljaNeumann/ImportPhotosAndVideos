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
        /// The location of the file
        /// </summary>
        string Location { get;  }
    }
}

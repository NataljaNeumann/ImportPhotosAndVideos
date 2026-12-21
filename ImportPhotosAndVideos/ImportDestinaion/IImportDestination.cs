using System;
using System.IO;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Objects that implement this interface are destinnations for import operations
    /// </summary>
    //*******************************************************************************************************
    public interface IImportDestination
    {
        //===================================================================================================
        /// <summary>
        /// Provides indication, if cancellation is pending
        /// </summary>
        bool CancellationPending 
        { 
            get; 
        }
        //===================================================================================================
        /// <summary>
        /// The folder path of destination
        /// </summary>
        string FolderPath
        {
            get;
        }

        //===================================================================================================
        /// <summary>
        /// The destination chooses which members to copy and owns each output stream.
        /// Drive workers may call this concurrently. Open the source only if accepted.
        /// </summary>
        /// <param name="oGroup">The group to import</param>
        /// <param name="dCopy">The copy function</param>
        /// <remarks>A group can be skipped entirely. The source stream is opened inside the copy callback.
        /// </remarks>
        //===================================================================================================
        void ImportGroup(
            MediaGroup oGroup,
            Action<MediaFile, Stream> dCopy
            );
    }
}

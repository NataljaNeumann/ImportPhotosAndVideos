using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Objects that implement this interface implement transfer from devices
    /// </summary>
    //*******************************************************************************************************
    public interface IDeviceFileTransfer
    {
        //===================================================================================================
        /// <summary>
        /// Connect the device
        /// Keep the session open until all reads for this import have finished.
        /// </summary>
        /// <returns>true iff the operation succeeded</returns>
        //===================================================================================================
        bool Connect();

        //===================================================================================================
        /// <summary>
        /// Indicates, if the files shall be deleted in the source device
        /// </summary>
        bool AllowDeletion 
        { 
            get; 
            set; 
        }

        //===================================================================================================
        /// <summary>
        /// Reads original file and puts it to the destination
        /// </summary>
        /// <param name="oFile">The file to process</param>
        /// <param name="oOutput">Stream that receives the original bytes.</param>
        /// <param name="oDestination">Import session that signals cancellation.</param>
        //===================================================================================================
        void ReadOriginal(
            MediaFile oFile, 
            System.IO.Stream oOutput, 
            IImportDestination oDestination
            );

        //===================================================================================================
        /// <summary>
        /// Requests deletion of a verified original when source deletion is enabled.
        /// </summary>
        /// <param name="oFile">The file to delete</param>
        //===================================================================================================
        void DeleteOriginal(
            MediaFile oFile
            );

        //===================================================================================================
        /// <summary>
        /// Releases the current connection and its associated resources.
        /// </summary>
        //===================================================================================================
        void Disconnect();

        //===================================================================================================
        /// <summary>
        /// Starts import of files from the device
        /// The destination selects files and supplies an output stream for each accepted transfer.
        /// </summary>
        /// <param name="iDest">Import destination</param>
        //===================================================================================================
        void StartImport(
            IImportDestination iDest
            );
    }
}

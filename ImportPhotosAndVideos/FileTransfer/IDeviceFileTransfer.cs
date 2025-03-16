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
        /// </summary>
        /// <returns>true iff the operation succeeded</returns>
        //===================================================================================================
        bool Connect();

        //===================================================================================================
        /// <summary>
        /// Disconnect the device
        /// </summary>
        //===================================================================================================
        void Disconnect();

        //===================================================================================================
        /// <summary>
        /// Starts import of files from the device
        /// </summary>
        /// <param name="iDest">Import destination</param>
        //===================================================================================================
        void StartImport(
            IImportDestination iDest
            );
    }
}

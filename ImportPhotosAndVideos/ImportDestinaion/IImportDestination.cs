using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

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
        /// Provides information about all files that are present in the source device for later analysis,
        /// which of them may be interesting
        /// </summary>
        /// <param name="strFileName">The name of the file</param>
        /// <param name="dtmLastWriteTime">Last write time</param>
        /// <param name="lLength">Length of the file</param>
        /// <param name="strDeviceId">Device, from which the import has been done</param>
        /// <returns>true iff the destination would like to import the file</returns>
        //===================================================================================================
        void DeviceFilePresent(
            string strFileName,
            DateTime dtmLastWriteTime,
            long lLength,
            string strDeviceId
            );


        //===================================================================================================
        /// <summary>
        /// Provides indication, if destination folder finds it interesting, to import a particular file
        /// </summary>
        /// <param name="strFileName">The name of the file</param>
        /// <param name="dtmLastWriteTime">Last write time</param>
        /// <param name="lLength">Length of the file</param>
        /// <param name="strDeviceId">Device, from which the import has been done</param>
        /// <returns>true iff the destination would like to import the file</returns>
        //===================================================================================================
        bool IsFileInteresting(
            string strFileName, 
            DateTime dtmLastWriteTime, 
            long lLength, 
            string strDeviceId
            );


        //===================================================================================================
        /// <summary>
        /// Starts import of a file
        /// </summary>
        /// <param name="strFileName">The name of the file</param>
        /// <param name="dtmLastWriteTime">Last write time</param>
        /// <param name="lLength">Length of the file</param>
        /// <param name="strDeviceId">Device, from which the import has been done</param>
        /// <returns>true iff the import shall continue. false iff the import shall be aborted</returns>
        //===================================================================================================
        bool StartImport(
            string strFileName, 
            DateTime dtmLastWriteTime, 
            long lLength, 
            string strDeviceId);


        //===================================================================================================
        /// <summary>
        /// Write bytes that were read from source
        /// </summary>
        /// <param name="aBuffer">Buffer with data from sourc</param>
        /// <param name="nPosInBuffer">From which postition in the buffer to write</param>
        /// <param name="nBytesToWrite">Number of bytes to write</param>
        //===================================================================================================
        void Write(
            byte[] aBuffer, 
            int nPosInBuffer, 
            int nBytesToWrite
            );

        //===================================================================================================
        /// <summary>
        /// The import ended
        /// </summary>
        /// <param name="bSuccess">Indicates if the souce has been read to end, 
        /// or if there was an error</param>
        //===================================================================================================
        void EndImport(
            bool bSuccess
            );
    }
}

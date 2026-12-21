using System;
using System.IO;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// One instance per file. Calls are synchronous and ordered, starting at block index zero.
    /// </summary>
    //*******************************************************************************************************
    internal interface IFileBlockAnalyzer
    {
        //===================================================================================================
        /// <summary>
        /// Blocks arrive in file order with a zero-based index that restarts for each file.
        /// The 4096-byte buffer is reused after this call. Copy it if it must be retained.
        /// </summary>
        /// <param name="nBlockIndex">The index of current block</param>
        /// <param name="oBlock">Block of 4096 bytes with zero padding if needed.</param>
        /// <param name="nBytes">1..4096. Only the last block may have a zero-filled suffix.</param>
        //===================================================================================================
        void AnalyzeBlock(
            long nBlockIndex, 
            SyncFoldersApi.Block oBlock, 
            int nBytes
            );

        //===================================================================================================
        /// <summary>
        /// Called after a complete transfer, including for an empty file.
        /// An empty transfer reaches this point without any calls to AnalyzeBlock.
        /// </summary>
        /// <param name="lLength">Total file length in bytes, excluding padding of the final block.</param>
        //===================================================================================================
        void Complete(
            long lLength
            );
    }

}

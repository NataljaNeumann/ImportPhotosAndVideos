using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// One instance per file. Calls are synchronous and ordered, starting at block index zero.
    /// </summary>
    //*******************************************************************************************************
    internal sealed class FileBlockAnalyzer : IFileBlockAnalyzer
    {
        //===================================================================================================
        /// <summary>
        /// The number of bytes analyzed so far
        /// </summary>
        private long m_nAnalyzedBytes;

        //===================================================================================================
        /// <summary>
        /// The SyncFoldersAPi info that contains the analysis
        /// </summary>
        internal SyncFoldersApi.SavedInfo Info 
        {
            get;
        }

        //===================================================================================================
        /// <summary>
        /// Initializes recovery information for the expected file length and modification time.
        /// </summary>
        /// <param name="lLength">The length of original file</param>
        /// <param name="dtmLastWriteTimeUtc">The last write time of original file in UTC</param>
        //===================================================================================================
        internal FileBlockAnalyzer(
            long lLength,
            DateTime dtmLastWriteTimeUtc
            )
        {
            // The recovery layout depends on the full file length,
            // including any partial final block.
            Info = new SyncFoldersApi.SavedInfo(lLength, dtmLastWriteTimeUtc.ToUniversalTime(), false);
        }

        //===================================================================================================
        /// <summary>
        /// Adds the next block to the recovery data for this file.
        /// </summary>
        /// <param name="lBlockIndex">The index of analyzed block</param>
        /// <param name="oBlock">Block of 4096 bytes with zero padding if needed.</param>
        /// <param name="nBytes">Number of source bytes in the block before padding.</param>
        //===================================================================================================
        public void AnalyzeBlock(
            long lBlockIndex, 
            SyncFoldersApi.Block oBlock, 
            int nBytes
            )
        {
            // SavedInfo consumes the padded block. Only bytes from the source count toward the file length.
            Info.AnalyzeForInfoCollection(oBlock, lBlockIndex);
            m_nAnalyzedBytes += nBytes;
        }

        //===================================================================================================
        /// <summary>
        /// Completes analysis. This is only used for recognition of errors
        /// </summary>
        /// <param name="lLength">The expected length of the file</param>
        /// <exception cref="InvalidDataException">In case of mismatch</exception>
        //===================================================================================================
        public void Complete(
            long lLength
            )
        {
            // Compare the transfer length with both the byte count and the length used to allocate recovery data.
            if (m_nAnalyzedBytes != lLength || Info.Length != lLength)
                throw new InvalidDataException(Properties.Resources.IncompleteBlockAnalysis);
        }
    }
}

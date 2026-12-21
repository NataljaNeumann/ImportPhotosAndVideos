using System;
using System.IO;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// The caller owns the destination stream. Padding is confined to the analysis buffer.
    /// </summary>
    //*******************************************************************************************************
    internal sealed class BlockAnalysisStream : Stream
    {
        //===================================================================================================
        /// <summary>
        /// The size of block for analysis
        /// </summary>
        internal const int c_nBlockSize = 4096;
        //===================================================================================================
        /// <summary>
        /// The output stream, encapsulated in this object
        /// </summary>
        private readonly Stream m_oOutputStream;
        //===================================================================================================
        /// <summary>
        /// The analysi algorithm
        /// </summary>
        private readonly IFileBlockAnalyzer m_iAalyzer;
        //===================================================================================================
        /// <summary>
        /// The block
        /// </summary>
        private readonly SyncFoldersApi.Block m_oBlock = new SyncFoldersApi.Block();
        //===================================================================================================
        /// <summary>
        /// The current filled amount
        /// </summary>
        private int m_nFilledBytesInBlock;
        //===================================================================================================
        /// <summary>
        /// The index of current block
        /// </summary>
        private long m_nIndex;

        //===================================================================================================
        /// <summary>
        /// Constructs a new BlockAnalysisStream from an output stream
        /// </summary>
        /// <param name="oOutput">The output stream to use</param>
        /// <param name="iAnalyzer">The analyzer for saving additional information</param>
        //===================================================================================================
        internal BlockAnalysisStream(
            Stream oOutput,
            IFileBlockAnalyzer iAnalyzer
            )
        {
            this.m_oOutputStream = oOutput;
            this.m_iAalyzer = iAnalyzer;
        }


        //===================================================================================================
        /// <summary>
        /// Writes some bytes to the output stream, while analyzing them for creating additional information
        /// </summary>
        /// <param name="aBuffer">The buffer to write from</param>
        /// <param name="nOffset">The offset inside the buffer</param>
        /// <param name="nCount">The number of bytes to write</param>
        //===================================================================================================
        public override void Write(
            byte[] aBuffer,
            int nOffset,
            int nCount
            )
        {
            // Forward only the original bytes. Padding belongs exclusively to the reusable analysis block.
            m_oOutputStream.Write(aBuffer, nOffset, nCount);

            while (nCount > 0)
            {

                // One write may finish a previous block and supply the beginning of several more.
                int nBytesInThisRun = Math.Min(c_nBlockSize - m_nFilledBytesInBlock, nCount);

                Buffer.BlockCopy(aBuffer, nOffset, m_oBlock.m_aData, m_nFilledBytesInBlock, nBytesInThisRun);

                m_nFilledBytesInBlock += nBytesInThisRun;

                nOffset += nBytesInThisRun;
                nCount -= nBytesInThisRun;

                // Dispatch each full block immediately. Complete handles only a nonempty remainder.
                if (c_nBlockSize == m_nFilledBytesInBlock)
                {
                    m_iAalyzer.AnalyzeBlock(m_nIndex++, m_oBlock, c_nBlockSize);
                    m_nFilledBytesInBlock = 0;
                }
            }
        }

        //===================================================================================================
        /// <summary>
        /// Flush and Dispose can also occur during a failed or cancelled copy.
        /// Only a successful transfer may finalize a partial block.
        /// </summary>
        //===================================================================================================
        internal void Complete()
        {
            // If there are still some bytes in the block
            if (m_nFilledBytesInBlock > 0)
            {
                // clear the remaining part of the block
                m_oBlock.EraseFrom(m_nFilledBytesInBlock);

                // and push it to the analyzer
                m_iAalyzer.AnalyzeBlock(m_nIndex, m_oBlock, m_nFilledBytesInBlock);
            }

            // Signal the analyzer to finish, as well
            // The index counts full blocks.
            // The last partial block contributes only its valid prefix.
            m_iAalyzer.Complete(m_nIndex * c_nBlockSize + m_nFilledBytesInBlock);
        }

        //===================================================================================================
        /// <summary>
        /// Provides information about the capabilities of the stream
        /// </summary>
        public override bool CanRead
        {
            get
            {
                return false;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Provides information about the capabilities of the stream
        /// </summary>
        public override bool CanSeek 
        {
            get
            {
                return false;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Provides information about the capabilities of the stream
        /// </summary>
        public override bool CanWrite
        {
            get
            {
                return m_oOutputStream.CanWrite;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Provides information about the length of the stream
        /// </summary>
        public override long Length 
        {
            get 
            {
                return m_oOutputStream.Length;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Provides information about the position of the stream
        /// </summary>
        public override long Position
        {
            get 
            {
                return m_oOutputStream.Position;
            }
            set 
            {
                throw new NotSupportedException();
            }
        }

        //===================================================================================================
        /// <summary>
        /// Flushes temporarily buffered contents of the stream
        /// </summary>
        public override void Flush()
        {
            m_oOutputStream.Flush();
        }
        //===================================================================================================
        /// <summary>
        /// Rejects reads from the write-only analysis stream.
        /// </summary>
        /// <param name="buffer">Unused destination buffer.</param>
        /// <param name="offset">Unused starting byte index.</param>
        /// <param name="count">Unused requested byte count.</param>
        //===================================================================================================
        public override int Read(byte[] buffer, int offset, int count) 
        { 
            throw new NotSupportedException(); 
        }
        //===================================================================================================
        /// <summary>
        /// Rejects repositioning because blocks must be analyzed in write order.
        /// </summary>
        /// <param name="offset">Unused byte displacement.</param>
        /// <param name="origin">Unused reference position.</param>
        public override long Seek(long offset, SeekOrigin origin) 
        { 
            throw new NotSupportedException(); 
        }

        //===================================================================================================
        /// <summary>
        /// Provides information about the capabilities of the stream
        /// </summary>
        /// <summary>
        /// Setting the length is not supported
        /// </summary>
        /// <param name="value">ignored</param>
        /// <exception cref="NotSupportedException"></exception>
        public override void SetLength(long value) 
        { 
            throw new NotSupportedException();
        }
    }
}

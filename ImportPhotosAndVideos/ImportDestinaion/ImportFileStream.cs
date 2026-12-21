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
    /// Reports bytes written to a staging file as progress for its source folder.
    /// </summary>
    //*******************************************************************************************************
    internal sealed class ImportFileStream : FileStream
    {
        //===================================================================================================
        /// <summary>
        /// The object for reporting progress
        /// </summary>
        private readonly FolderProgress m_oProgress;

        //===================================================================================================
        /// <summary>
        /// The remaining part of the file
        /// </summary>
        private long m_lRemainingBytes;

        //===================================================================================================
        /// <summary>
        /// Creates a staging file and tracks the remaining bytes for progress reporting.
        /// </summary>
        /// <param name="strPath">New temporary file path reserved for this copy.</param>
        /// <param name="eFileAccess">Access mode required for copying and optional analysis.</param>
        /// <param name="oProgress">The object for reporting progress</param>
        /// <param name="lLength">Expected source length in bytes, or a negative value if unknown.</param>
        //===================================================================================================
        internal ImportFileStream(
            string strPath, 
            FileAccess eFileAccess,
            FolderProgress oProgress,
            long lLength
            )
            : base(strPath, FileMode.CreateNew, eFileAccess, FileShare.None)
        {
            this.m_oProgress = oProgress;

            // An unknown length contributes only the completion unit reserved by FolderProgress.
            m_lRemainingBytes = Math.Max(0, lLength);
        }

        //===================================================================================================
        /// <summary>
        /// Writes some bytes to the stream, updates progress
        /// </summary>
        /// <param name="buffer">The buffer to write from</param>
        /// <param name="offset">The offset position inside the buffer</param>
        /// <param name="count">The number of bytes to write</param>
        //===================================================================================================
        public override void Write(
            byte[] buffer, 
            int offset, 
            int count
            )
        {
            // Report only successful writes and cap the contribution at the declared source size.
            base.Write(buffer, offset, count);
            long copied = Math.Min(m_lRemainingBytes, count);
            m_lRemainingBytes -= copied;
            m_oProgress?.Advance(copied);
        }
    }
}

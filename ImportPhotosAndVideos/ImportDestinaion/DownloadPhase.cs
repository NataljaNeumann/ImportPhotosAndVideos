using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Samples cumulative copy time per source folder. The same folder can have several
    /// parallel workers and many short transfers separated by local processing.
    /// </summary>
    //*******************************************************************************************************
    internal sealed class DownloadPhase
    {
        private const int c_nDelaySeconds = 10;
        private readonly Func<long> m_dTimestamp;
        private readonly List<FolderProgress> m_oActive = new List<FolderProgress>();
        private string m_strScanningFolder;
        private FolderProgress m_oLastFolder;

        //===================================================================================================
        /// <summary>
        /// Uses the monotonic stopwatch clock, independent of system time changes.
        /// </summary>
        /// <param name="dTimestamp">Optional test clock in Stopwatch ticks.</param>
        //===================================================================================================
        internal DownloadPhase(Func<long> dTimestamp = null)
        {
            m_dTimestamp = dTimestamp ?? Stopwatch.GetTimestamp;
        }

        //===================================================================================================
        /// <summary>
        /// A scan takes precedence over the progress of a concurrent transfer.
        /// </summary>
        //===================================================================================================
        internal string ScanningFolder
        {
            get
            {
                lock (m_oActive)
                    return m_strScanningFolder;
            }
            set
            {
                lock (m_oActive)
                {
                    if (value != null)
                        m_oLastFolder = null;

                    m_strScanningFolder = value;
                }
            }
        }

        //===================================================================================================
        /// <summary>
        /// Count only source transfers, excluding planning, skipped files and local analysis replay.
        /// </summary>
        /// <param name="oProgress">Folder shared by workers copying different members.</param>
        /// <param name="dCopy">Source transfer callback.</param>
        /// <param name="oFile">File to copy.</param>
        /// <param name="oOutput">Destination stream.</param>
        //===================================================================================================
        internal void Copy(
            FolderProgress oProgress,
            Action<MediaFile, Stream> dCopy,
            MediaFile oFile,
            Stream oOutput
            )
        {
            if (oProgress == null)
            {
                dCopy(oFile, oOutput);
                return;
            }

            lock (m_oActive)
            {
                // Start one interval per folder, even when several workers copy at once.
                if (!m_oActive.Contains(oProgress))
                    oProgress.BeginTransfer(m_dTimestamp());

                m_oActive.Add(oProgress);
                m_oLastFolder = null;
            }

            bool bCopied = false;

            try
            {
                // Never hold the display lock during device I/O.
                dCopy(oFile, oOutput);
                bCopied = true;
            }
            finally
            {
                lock (m_oActive)
                {
                    m_oActive.Remove(oProgress);

                    // Parallel workers can share a folder. End its interval only when the last copy leaves.
                    if (!m_oActive.Contains(oProgress))
                        oProgress.EndTransfer(m_dTimestamp());

                    // Retain the bar between files, but do not count time spent planning the next one.
                    if (bCopied && m_oActive.Count == 0 && m_strScanningFolder == null)
                        m_oLastFolder = oProgress;
                }
            }
        }

        //===================================================================================================
        /// <summary>
        /// Samples the header and bar mode together.
        /// </summary>
        /// <param name="strFolder">Current scan path, empty for the device root, null outside a scan.</param>
        /// <param name="oProgress">Folder displayed during or between transfers.</param>
        /// <returns>True only after more than ten seconds of transfer activity in one folder.</returns>
        //===================================================================================================
        internal bool ShowPercentage(
            out string strFolder,
            out FolderProgress oProgress)
        {
            lock (m_oActive)
            {
                strFolder = m_strScanningFolder;
                oProgress = null;

                // Scanning takes precedence over concurrent transfers when choosing the header and bar style.
                if (strFolder != null)
                    return false;

                long lNow = m_dTimestamp();
                long lDelay = c_nDelaySeconds * Stopwatch.Frequency;

                // Keep showing a long-running folder when another worker starts a short one.
                foreach (FolderProgress oFolder in m_oActive)
                {
                    oProgress = oFolder;
                    if (oFolder.TransferTicks(lNow) > lDelay)
                        return true;
                }

                if (oProgress == null)
                    oProgress = m_oLastFolder;

                return oProgress != null && 
                       oProgress.TransferTicks(lNow) > lDelay;
            }
        }
    }
}

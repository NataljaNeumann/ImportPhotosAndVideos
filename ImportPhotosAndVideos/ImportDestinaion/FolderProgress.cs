using System;
using System.IO;
using System.Threading;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// One instance per source folder. The drive workers can update it concurrently.
    /// </summary>
    //*******************************************************************************************************
    internal sealed class FolderProgress
    {
        //===================================================================================================
        /// <summary>
        /// The total count.
        /// </summary>
        private readonly long c_lTotal;
        //===================================================================================================
        /// <summary>
        /// The total amount of processed bytes
        /// </summary>
        private long c_lProcessed;
        //===================================================================================================
        /// <summary>
        /// The name of the folder
        /// </summary>
        internal readonly string c_strName;

        //===================================================================================================
        /// <summary>
        /// DownloadPhase serializes the following operations across the UI and all copy workers.
        /// </summary>
        private long m_lCompletedTicks;
        private long? m_lStartTicks;

        //===================================================================================================
        /// <summary>
        /// Starts timing when the first worker begins copying in this folder.
        /// </summary>
        /// <param name="lNow">Monotonic stopwatch ticks.</param>
        //===================================================================================================
        internal void BeginTransfer(long lNow)
        {
            m_lStartTicks = lNow;
        }

        //===================================================================================================
        /// <summary>
        /// Accumulates the interval once when the last parallel copy finishes.
        /// </summary>
        /// <param name="lNow">Monotonic stopwatch ticks.</param>
        //===================================================================================================
        internal void EndTransfer(long lNow)
        {
            m_lCompletedTicks = TransferTicks(lNow);
            m_lStartTicks = null;
        }

        //===================================================================================================
        /// <summary>
        /// Includes the current interval so the bar can switch while a file is still copying.
        /// </summary>
        /// <param name="lNow">Monotonic stopwatch ticks.</param>
        //===================================================================================================
        internal long TransferTicks(long lNow)
        {
            return m_lCompletedTicks + (m_lStartTicks.HasValue ? lNow - m_lStartTicks.Value : 0);
        }

        //===================================================================================================
        /// <summary>
        /// Initializes progress tracking for a single source folder.
        /// </summary>
        /// <param name="strName">The name of the folder</param>
        /// <param name="lTotal">Total work units assigned to the files in this folder.</param>
        //===================================================================================================
        internal FolderProgress(
            string strName,
            long lTotal
            )
        {
            c_strName = strName;
            this.c_lTotal = lTotal;
        }

        //===================================================================================================
        /// <summary>
        /// Weigh the files, reserve one unit per file for completion, including empty and unknown-size files.
        /// </summary>
        /// <param name="oFile">The information about the file</param>
        /// <returns>The weight of the file</returns>
        internal static long Weight(MediaFile oFile) => Math.Max(0, oFile.Size) + 1;

        //===================================================================================================
        /// <summary>
        /// Adds completed work to the progress of the current source folder.
        /// </summary>
        /// <param name="lUnits">Number of additional work units completed.</param>
        //===================================================================================================
        internal void Advance(long lUnits)
        {
            // Drive workers share the counter while the UI samples it on a separate thread.
            Interlocked.Add(ref c_lProcessed, lUnits);
        }

        //===================================================================================================
        /// <summary>
        /// Get the percentage for displaying
        /// </summary>
        internal int Percent
        {
            get
            {
                // Use a single atomic snapshot of the 64-bit counter, including on 32-bit runtimes.
                return (int)Math.Min(100, 100.0 * Interlocked.Read(ref c_lProcessed) / c_lTotal);
            }
        }
    }
}

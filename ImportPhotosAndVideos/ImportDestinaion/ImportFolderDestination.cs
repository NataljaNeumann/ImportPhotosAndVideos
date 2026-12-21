using System;
using System.Collections.Generic;
using System.Threading;
using System.IO;

namespace ImportPhotosAndVideos
{

    //*******************************************************************************************************
    /// <summary>
    /// Determines how imported media are placed in destination subfolders.
    /// </summary>
    //*******************************************************************************************************
    enum SubfolderDistributionType
    {
        //===================================================================================================
        /// <summary>
        /// Subfolders will not be created
        /// </summary>
        NoSubfolders,

        //===================================================================================================
        /// <summary>
        /// Subfolder, based on import date
        /// </summary>
        ImportDateFolder,

        //===================================================================================================
        /// <summary>
        /// Subfolder, based on date of the files
        /// </summary>
        FileDateFolder,
        //===================================================================================================
        /// <summary>
        /// Subfolder, based on year an month only
        /// </summary>
        FileYearMonthFolder,
        //===================================================================================================
        /// <summary>
        /// Subfolder, based on the year only
        /// </summary>
        FileYearFolder,
        //===================================================================================================
        /// <summary>
        /// Subfolder, like the original
        /// </summary>
        OriginalSubfolder
    };


    //*******************************************************************************************************
    /// <summary>
    /// Stores completed imports and their history in the selected folder.
    /// </summary>
    //*******************************************************************************************************
    class ImportFolderDestination : IImportDestination, IFolderScanProgress
    {
        //===================================================================================================
        /// <summary>
        /// The import planner
        /// </summary>
        private readonly ImportPlanner m_oPlanner;
        //===================================================================================================
        /// <summary>
        /// The temporary files
        /// </summary>
        private readonly TemporaryFilesCleanup m_oTemporaryFiles = new TemporaryFilesCleanup();
        //===================================================================================================
        /// <summary>
        /// Tracks the active downloads and scans sampled by the UI timer.
        /// </summary>
        internal readonly DownloadPhase m_oDownloadPhase = new DownloadPhase();

        //===================================================================================================
        /// <summary>
        /// Reports folder enumeration independently of file selection.
        /// </summary>
        public string ScanningFolder
        {
            get => m_oDownloadPhase.ScanningFolder;
            set => m_oDownloadPhase.ScanningFolder = value;
        }

        //===================================================================================================
        /// <summary>
        /// Removes leftover import files from the destination folders used during this run.
        /// </summary>
        //===================================================================================================
        internal void CleanupTemporaryFiles()
        {
            m_oTemporaryFiles.Cleanup(dCancelled);
        }

        //===================================================================================================
        /// <summary>
        /// The history of imports
        /// </summary>
        private readonly ImportHistory m_oHistoryRecords;
        //===================================================================================================
        /// <summary>
        /// The delegate to use for getting information, if the process was canceled
        /// </summary>
        private readonly Func<bool> dCancelled;
        //===================================================================================================
        /// <summary>
        /// The information, if saved info needs to be created
        /// </summary>
        private readonly bool m_bCreateSavedInfo;
        //===================================================================================================
        /// <summary>
        /// The delegate to use for creation of analyzer
        /// </summary>
        private readonly Func<MediaFile, IFileBlockAnalyzer> dCreateAnalyzer;
        //===================================================================================================
        /// <summary>
        /// 
        /// </summary>
        private readonly HashSet<string> oActive = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        //===================================================================================================
        /// <summary>
        /// The path of the folder
        /// </summary>
        public string FolderPath { get; private set; }

        //===================================================================================================
        /// <summary>
        /// Provides indication, if cancellation is pending
        /// </summary>
        public bool CancellationPending { get { return dCancelled(); } }
        //===================================================================================================
        /// <summary>
        /// Gets the count of imported files
        /// </summary>
        public int Imported { get; private set; }

        //===================================================================================================
        /// <summary>
        /// Subscribers may receive results concurrently for different files.
        /// </summary>
        internal event Action<string, SyncFoldersApi.SavedInfo> FileAnalyzed;

        //===================================================================================================
        /// <summary>
        /// Prepares a single import and its shared record of destination paths.
        /// </summary>
        /// <param name="strFolder">Root selected for the imported files.</param>
        /// <param name="bPresent">Skip known files still present at the calculated destination.</param>
        /// <param name="bDeleted">Skip known files missing from that destination.</param>
        /// <param name="eDistribution">Rule used to choose the subfolder for each group.</param>
        /// <param name="bDuplicates">Check for matching files even without a history entry.</param>
        /// <param name="dCancellation">Polls the cancellation request from the import worker.</param>
        /// <param name="oLaded">History preloaded by the form, reused only while current.</param>
        /// <param name="bCreateSavedInfo">Enable block analysis during the copy.</param>
        /// <param name="dAnalyzerFactory">Optional per-file analyzer supplied by the caller.</param>
        /// <exception cref="IOException">The destination cannot be created or its history cannot be read.
        /// </exception>
        //===================================================================================================
        public ImportFolderDestination(
            string strFolder, 
            bool bPresent,
            bool bDeleted,
            SubfolderDistributionType eDistribution, 
            bool bDuplicates, 
            Func<bool> dCancellation, 
            ImportHistory oLaded = null,
            bool bCreateSavedInfo = false, 
            Func<MediaFile, IFileBlockAnalyzer> dAnalyzerFactory = null)
        {
            // Resolve the root once so planning, cleanup and history all refer to the same directory.
            FolderPath = Path.GetFullPath(strFolder);
            Directory.CreateDirectory(FolderPath);

            m_oTemporaryFiles.Track(FolderPath);
            dCancelled = dCancellation;

            m_bCreateSavedInfo = bCreateSavedInfo;
            dCreateAnalyzer = dAnalyzerFactory;

            // A scan can finish before Start is pressed. Recheck the file timestamp before trusting that snapshot.
            m_oHistoryRecords = 
                    oLaded != null && 
                    oLaded.IsCurrent(FolderPath) 
                ? oLaded : ImportHistory.Load(FolderPath);

            // Reconstruct the target map using the current layout even when the history was cached.
            m_oPlanner = new ImportPlanner(
                FolderPath, 
                eDistribution, 
                bPresent, 
                bDeleted, 
                bDuplicates, 
                m_oHistoryRecords.Files);
        }

        /* TODO: Keep this queue separate from the history. Only completed copies from this run qualify.
        internal bool TrackOriginals { get; set; }
        private readonly List<KeyValuePair<MediaFile, string>> originals =
            new List<KeyValuePair<MediaFile, string>>();

        internal void DeleteVerifiedOriginals(IDeviceFileTransfer transfer)
        {
            if (!TrackOriginals || !transfer.AllowDeletion) return;
            foreach (var pair in originals)
            {
                if (CancellationPending) return;
                MediaFile source = pair.Key;
                using (var copy = File.OpenRead(pair.Value))
                using (var hash = System.Security.Cryptography.SHA256.Create())
                {
                    if (source.Size <= 0 || copy.Length != source.Size)
                        throw new IOException(string.Format(Properties.Resources.SourceSizeUnknown, source.FileName));
                    byte[] expected = hash.ComputeHash(copy);
                    hash.Initialize();
                    using (var sink = new System.Security.Cryptography.CryptoStream(
                        Stream.Null, hash, System.Security.Cryptography.CryptoStreamMode.Write))
                    {
                        transfer.ReadOriginal(source, sink, this);
                        sink.FlushFinalBlock();
                        if (CancellationPending) return;
                        if (!System.Linq.Enumerable.SequenceEqual(expected, hash.Hash))
                            throw new IOException(string.Format(Properties.Resources.SourceMismatch, source.FileName));
                    }
                    if (CancellationPending) return;
                    transfer.DeleteOriginal(source);
                }
            }
        }
        */

        //===================================================================================================
        /// <summary>
        /// Plans and transfers a single file as a one-member media group.
        /// </summary>
        /// <param name="oFile">File to import</param>
        /// <param name="dCopy">Callback that writes the source bytes into the destination stream.</param>
        public void Import(
            MediaFile oFile, 
            Action<Stream> dCopy
            )
        {
            foreach (var group in MediaGroup.GroupFiles(new[] { oFile }))
                ImportGroup(group, (source, output) => dCopy(output));
        }

        //===================================================================================================
        /// <summary>
        /// Plans a shared target stem and transfers the eligible group members.
        /// </summary>
        /// <param name="oGroup">The group to import</param>
        /// <param name="dCopy">Callback that writes the requested group member to the supplied stream.</param>
        //===================================================================================================
        public void ImportGroup(
            MediaGroup oGroup, 
            Action<MediaFile, Stream> dCopy
            )
        {
            if (CancellationPending)
                return;

            bool bStageMain;
            lock (oActive)
            {
                bStageMain = m_oPlanner.NeedsLocalFile(oGroup);
            }

            // Inspect the main file once before choosing a common target for all group members.
            string strStagedPath = null;
            try
            {
                FileBlockAnalyzer oAnalyzer = null;
                if (bStageMain)
                {
                    strStagedPath = TemporaryFilesCleanup.NewPath(FolderPath);

                    oAnalyzer = WriteTemporary(
                        oGroup.MainFile,
                        strStagedPath,
                        dCopy,
                        oGroup.ProgressTracker);

                    if (CancellationPending)
                        return;

                    // Read the main file's metadata before planning names for any of its companions.
                    MediaFile oMain = oGroup.MainFile;
                    oMain.ContentDate = MediaMetadata.Read(strStagedPath, oMain.FileName) ?? oMain.ContentDate;
                }

                ImportPlannedGroup(oGroup, dCopy, strStagedPath, oAnalyzer);
            }
            finally
            {
                // A skipped or cancelled main file never reaches the final rename.
                if (strStagedPath != null)
                    File.Delete(strStagedPath);
            }
        }

        //===================================================================================================
        /// <summary>
        /// Reserves one stem for the main file and all its companions.
        /// </summary>
        /// <param name="oGroup">Files sharing the main file's date.</param>
        /// <param name="dCopy">Source transfer callback.</param>
        /// <param name="strStagedPath">Optional completed download awaiting its final name.</param>
        /// <param name="oAnalyzer">Recovery data already collected for that download.</param>
        //===================================================================================================
        private void ImportPlannedGroup(
            MediaGroup oGroup,
            Action<MediaFile, Stream> dCopy,
            string strStagedPath,
            FileBlockAnalyzer oAnalyzer
            )
        {
            string strStem = m_oPlanner.TargetStem(oGroup);

            // Serialize competing names, while unrelated groups can copy in parallel.
            lock (oActive)
            {
                string strFolder = Path.GetDirectoryName(strStem);

                m_oTemporaryFiles.Track(strFolder);

                // Recovery files live one level below the media, and cleanup visits only explicitly tracked folders.
                if (m_bCreateSavedInfo) 
                    m_oTemporaryFiles.Track(Path.Combine(strFolder, "RestoreInfo"));

                // A waiting group must plan again after its predecessor has claimed the available filenames.
                while (!oActive.Add(strStem)) 
                    Monitor.Wait(oActive);
            }

            try
            {
                List<KeyValuePair<MediaFile, string>> aPlan;

                lock (oActive)
                {
                    aPlan = m_oPlanner.Plan(oGroup, strStem);
                }

                // Skipped members will never write to an output stream. Credit their weight here.
                if (oGroup.ProgressTracker != null)
                {
                    long lSkipped = 0;

                    // A staged file has already reported its bytes. Only its completion unit remains.
                    foreach (MediaFile oFile in oGroup.Files)
                        lSkipped += strStagedPath != null && oFile == oGroup.MainFile ? 1 : FolderProgress.Weight(oFile);

                    foreach (KeyValuePair<MediaFile, string> oEntry in aPlan)
                        lSkipped -= strStagedPath != null && oEntry.Key == oGroup.MainFile ? 1 : FolderProgress.Weight(oEntry.Key);

                    oGroup.ProgressTracker.Advance(lSkipped);
                }

                // The stem stays reserved while unrelated groups can copy outside the planning lock.
                foreach (KeyValuePair<MediaFile, string> oEntry in aPlan)
                {
                    if (CancellationPending) 
                        return;

                    string strFolder = Path.GetDirectoryName(oEntry.Value);
                    Directory.CreateDirectory(strFolder);

                    bool bStaged = 
                        strStagedPath != null &&
                        oEntry.Key == oGroup.MainFile;

                    // The main file may already be on disk from the date lookup. Each companion needs its own staging path.
                    string strTempPath = bStaged ? strStagedPath : TemporaryFilesCleanup.NewPath(strFolder);

                    try
                    {
                        FileBlockAnalyzer oCompleted = bStaged ? oAnalyzer : 
                            WriteTemporary(oEntry.Key, strTempPath, dCopy, oGroup.ProgressTracker);

                        if (!CancellationPending)
                        {
                            Publish(
                                oEntry.Key,
                                oEntry.Value,
                                strTempPath,
                                oCompleted,
                                oGroup.ProgressTracker);
                        }
                    }
                    finally
                    {
                        // The outer group owns the staged main file and cleans it up even when planning skips it.
                        if (!bStaged)
                            File.Delete(strTempPath);
                    }
                }
            }
            finally
            {
                lock (oActive)
                {
                    // Release the reservation on cancellation and exceptions too, otherwise a waiting worker could stall.
                    oActive.Remove(strStem);

                    // Wake all waiters because each one must retry its own stem after a reservation is released.
                    Monitor.PulseAll(oActive);
                }
            }
        }

        //===================================================================================================
        /// <summary>
        /// Copies and analyzes a source once, even if its final destination is still unknown.
        /// </summary>
        /// <param name="oFile">Source file.</param>
        /// <param name="strTempPath">Local staging path.</param>
        /// <param name="dCopy">Source transfer callback.</param>
        /// <param name="oProgress">Folder progress.</param>
        private FileBlockAnalyzer WriteTemporary(
            MediaFile oFile,
            string strTempPath,
            Action<MediaFile, Stream> dCopy,
            FolderProgress oProgress
            )
        {
            // A file with no source timestamp still needs a filesystem time matching its recovery data.
            // This local write time is never used for naming or the source history key.
            DateTime dtmWrite = oFile.LastWriteTime == DateTime.MinValue ? DateTime.UtcNow : oFile.LastWriteTime;

            // Only the built-in analyzer needs a readable temporary stream when the device omits the length.
            bool bUnknownLength = 
                m_bCreateSavedInfo && 
                dCreateAnalyzer == null &&
                oFile.Size < 0;

            IFileBlockAnalyzer oAnalyzer = null;
            using (ImportFileStream oOutputStream = new ImportFileStream(
                strTempPath,
                bUnknownLength ? FileAccess.ReadWrite : FileAccess.Write,
                oProgress,
                oFile.Size))
            {
                // SavedInfo sizes its recovery rows from the exact length.
                // When WPD omits it, replay only the local temporary file.
                if (bUnknownLength)
                {
                    m_oDownloadPhase.Copy(
                        oProgress,
                        dCopy,
                        oFile,
                        oOutputStream);

                    if (CancellationPending)
                        return null;

                    oOutputStream.Position = 0;
                }

                if (m_bCreateSavedInfo)
                    oAnalyzer = dCreateAnalyzer != null ? dCreateAnalyzer(oFile) :
                        new FileBlockAnalyzer(bUnknownLength ? oOutputStream.Length : oFile.Size, dtmWrite);

                // During replay the bytes already exist on disk. Discard the forwarded copy after analysis.
                using (BlockAnalysisStream oAnalysis = oAnalyzer == null ? null :
                    new BlockAnalysisStream(bUnknownLength ? Stream.Null : oOutputStream, oAnalyzer))
                {
                    // Replay the local copy when the analyzer needed the final length before it could start.
                    if (bUnknownLength)
                    {
                        byte[] aBuffer = new byte[65536];
                        int nReadCount;

                        while (!CancellationPending &&
                               (nReadCount = oOutputStream.Read(aBuffer, 0, aBuffer.Length)) > 0)
                        {
                            oAnalysis.Write(aBuffer, 0, nReadCount);
                        }
                    }
                    else
                    {
                        m_oDownloadPhase.Copy(
                            oProgress,
                            dCopy,
                            oFile,
                            (Stream)oAnalysis ?? oOutputStream);
                    }

                    // A cancelled read may look like end of file. Check cancellation before treating it as a short transfer.
                    if (CancellationPending)
                        return null;

                    // A short read can look like a normal end of stream after a device is unplugged.
                    if (oFile.Size >= 0 &&
                        oOutputStream.Length != oFile.Size)
                    {
                        throw new IOException(string.Format(Properties.Resources.IncompleteTransfer, oFile.FileName));
                    }

                    oAnalysis?.Complete();
                }
            }

            File.SetLastWriteTimeUtc(strTempPath, dtmWrite.ToUniversalTime());

            return oAnalyzer as FileBlockAnalyzer;
        }

        //===================================================================================================
        /// <summary>
        /// Publishes the staged file and its recovery data under the reserved target name.
        /// </summary>
        /// <param name="oFile">Source identity for the history.</param>
        /// <param name="strFinal">Planned destination.</param>
        /// <param name="strTempPath">Completed temporary file.</param>
        /// <param name="oCompletedAnalyzer">Optional recovery analysis.</param>
        /// <param name="oProgress">Folder progress.</param>
        //===================================================================================================
        private void Publish(
            MediaFile oFile,
            string strFinal,
            string strTempPath,
            FileBlockAnalyzer oCompletedAnalyzer,
            FolderProgress oProgress
            )
        {
            // Prepare the recovery data outside the lock so other workers can finish their copies.
            using (PendingSaveOfRestoreInfo oRestore =
                 oCompletedAnalyzer == null ? null : new PendingSaveOfRestoreInfo(strFinal, oCompletedAnalyzer.Info))
            {
                // Serialize the final rename, recovery metadata and history update for competing workers.
                lock (oActive)
                {
                    if (CancellationPending)
                        return;

                    File.Move(strTempPath, strFinal);
                    try
                    {
                        oRestore?.Commit();
                    }
                    catch
                    {
                        // Leave the import retryable if publishing the .chk failed.
                        File.Move(strFinal, strTempPath);
                        throw;
                    }

                    ++Imported;

                    // Reserve the last progress unit until both the media and any recovery files have been published.
                    oProgress?.Advance(1);

                    // A reimport may have a new target path but still share the original history key.
                    if (m_oPlanner.Remember(oFile, strFinal))
                    {
                        m_oHistoryRecords.Add(ImportPlanner.HistoryKey(oFile));
                        m_oHistoryRecords.Save();
                    }

                    /* TODO: Under the same lock as the successful move, retain the original path or WPD ID.
                    if (TrackOriginals) originals.Add(new KeyValuePair<MediaFile, string>(file, final));
                    */
                }
            }

            // Notify subscribers after releasing the planning lock so their work cannot block other commits.
            if (oCompletedAnalyzer != null)
                FileAnalyzed?.Invoke(strFinal, oCompletedAnalyzer.Info);
        }
    }
}

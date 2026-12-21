// After a Debug build, run from the ImportPhotosAndVideos project directory in a Developer Command Prompt.
// csc /codepage:65001 /define:DEBUG /langversion:latest /nullable:annotations /unsafe /out:bin\Debug\TransferTests.exe ..\TransferTests.cs SavedInfo\*.cs Properties\Settings.Designer.cs Properties\Resources.Designer.cs /resource:obj\Debug\ImportPhotosAndVideos.Properties.Resources.resources SavedDestination.cs ComboBoxItem.cs DeviceItemRenderer.cs /r:System.Drawing.dll /r:System.Windows.Forms.dll FileTransfer\*.cs MediaFile\*.cs ImportDestinaion\*.cs PortableDevice\*.cs
// bin\Debug\TransferTests.exe
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Threading;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using ImportPhotosAndVideos;
using Wpd = ImportPhotosAndVideos.PortableDevice;

/// <summary>Runs isolated integration tests for media transfers, import history and device interop.</summary>
class TransferTests : IImportDestination, IFolderScanProgress
{
    /// <summary>Creates a seekable COM stream for exercising portable transfers without a connected device.</summary>
    /// <param name="memory">Global memory handle, or zero to allocate storage.</param>
    /// <param name="release">Whether releasing the stream also frees its memory.</param>
    /// <param name="stream">Receives the stream backed by the supplied memory.</param>
    [DllImport("ole32.dll", PreserveSig = false)]
    static extern void CreateStreamOnHGlobal(IntPtr memory, bool release, out IStream stream);

    public string FolderPath { get; set; }
    public bool CancellationPending { get; set; }
    private readonly List<string> scanned = new List<string>();
    private string scanning;
    public string ScanningFolder
    {
        // Record each scan transition so repeated visits can be detected after the workers finish.
        set
        {
            if (value != null)
            {
                Check(scanning == null, "Previous folder scan ended");
                scanned.Add(value);
            }
            scanning = value;
        }
    }

    private int active;
    private readonly ManualResetEvent overlap = new ManualResetEvent(false);

    /// <summary>Routes each group member through the parallel transfer check.</summary>
    /// <param name="group">Files sharing a destination stem.</param>
    /// <param name="copy">Writes the selected member to the test stream.</param>
    public void ImportGroup(MediaGroup group, Action<MediaFile, Stream> copy)
    {
        foreach (var file in group.Files) Import(file, output => copy(file, output));
    }

    /// <summary>Checks that drive transfers overlap and reproduce the original bytes.</summary>
    /// <param name="file">Source file whose contents are expected.</param>
    /// <param name="copy">Writes the transferred bytes into a memory stream.</param>
    public void Import(MediaFile file, Action<Stream> copy)
    {
        // Hold the first copy until another worker enters. A serial implementation would time out here.
        if (Interlocked.Increment(ref active) > 1) overlap.Set();
        Check(overlap.WaitOne(5000), "No parallel drive copies");
        using (var output = new MemoryStream())
        {
            copy(output);
            Check(output.ToArray().SequenceEqual(File.ReadAllBytes(file.Location)), "Drive bytes");
        }
        Interlocked.Decrement(ref active);
    }

    /// <summary>Fails the current scenario when an assertion is false.</summary>
    /// <param name="success">Condition the scenario must satisfy.</param>
    /// <param name="message">Explanation reported on failure.</param>
    static void Check(bool success, string message)
    {
        if (!success) throw new Exception(message);
    }

    /// <summary>Runs each import scenario in a disposable directory isolated from the user's media.</summary>
    static int Main()
    {
        string root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            // Run each scenario below the temporary root so failures cannot affect a real media library.
            // Report all failing scenarios in one run. Each owns a separate fixture directory.
            Action[] aScenarios =
            {
                () => TestStorageInterfaces(),
                () => TestDeviceItems(),
                () => TestSavedDestination(root),
                () => TestFolderSettings(root),
                () => TestImportHistory(root),
                () => TestAppend(root),
                () => TestImportOptions(root),
                () => TestReimport(root),
                // Exercise history matching separately from optional duplicate detection.
                () => TestDuplicateOrigins(root),
                () => TestSourceFolders(root),
                () => TestSourceFolderFilter(root),
                () => TestPortableCom(),
                () => TestPortableImportOutcome(root),
                () => TestPortableFolderTraversal(),
                () => TestSourceIdentifiers(root),
                () => TestPortableIdentity(root),
                () => TestOriginalFolders(root),
                () => TestMediaPriorities(),
                // Test the parsers separately from the end-to-end decisions about naming and placement.
                () => TestMediaGroups(root),
                () => TestNaming(root),
                () => TestImageDates(root),
                () => TestIsoImages(root),
                () => TestMovieDates(root),
                () => TestVideoDates(root),
                () => TestMetadataFallback(root),
                () => TestPortableDates(root),
                () => TestBlockAnalysis(root),
                () => TestSavedInfo(root),
                () => TestWithoutSavedInfo(root),
                () => TestDownloadPhase(),
                () => TestProgressAndCleanup(root),
                () =>
                {
                    TransferTests oTransfer = new TransferTests();
                    // Keep the synchronization handle alive until all parallel test workers have finished.
                    using (oTransfer.overlap)
                        oTransfer.Run(Directory.CreateDirectory(Path.Combine(root, "drive")).FullName);
                },
            };
            int nFailures = 0;
            foreach (Action dScenario in aScenarios)
            {
                try { dScenario(); }
                catch (Exception oError)
                {
                    ++nFailures;
                    Console.Error.WriteLine(oError);
                }
            }
            if (nFailures > 0) return 1;
            Console.WriteLine("Passed {0} transfer scenarios.", aScenarios.Length);
            return 0;
        }
        catch (Exception ex) { Console.WriteLine(ex); return 1; }
        finally { Directory.Delete(root, true); }
    }

    /// <summary>Checks each block synchronously before the transfer reuses its buffer.</summary>
    private sealed class BlockProbe : IFileBlockAnalyzer
    {
        private readonly byte[] expected;
        public int Blocks;
        public bool Completed;

        /// <summary>Captures the expected contents before analysis begins.</summary>
        /// <param name="data">Unpadded source bytes.</param>
        internal BlockProbe(byte[] data) { expected = data; }

        /// <summary>Checks the order, contents and final padding of a single analysis block.</summary>
        /// <param name="blockIndex">Zero-based position in the file.</param>
        /// <param name="oBlock">Block containing 4096 bytes including any padding.</param>
        /// <param name="validBytes">Number of bytes taken from the source.</param>
        public void AnalyzeBlock(
            long blockIndex,
            SyncFoldersApi.Block oBlock,
            int validBytes)
        {
            byte[] block = oBlock.m_aData;
            int offset = Blocks * 4096;
            Check(!Completed && blockIndex == Blocks && block.Length == 4096, "Block order or size");
            Check(validBytes > 0 && validBytes == Math.Min(4096, expected.Length - offset), "Valid byte count");
            // Compare the valid prefix with the fixture and require zero padding beyond the end of the file.
            for (int i = 0; i < block.Length; i++)
                Check(block[i] == (i < validBytes ? expected[offset + i] : 0), "Block data or padding");
            Blocks++;
        }

        /// <summary>Verifies that all expected blocks were delivered exactly once.</summary>
        /// <param name="fileLength">Total source length in bytes, excluding padding.</param>
        public void Complete(long fileLength)
        {
            Check(!Completed && fileLength == expected.Length && Blocks == (fileLength + 4095) / 4096,
                "File analysis completion");
            Completed = true;
        }
    }

    /// <summary>Advances a monotonic test clock without making the suite wait for actual downloads.</summary>
    private static void TestDownloadPhase()
    {
        long lTicks = 0;
        long lSecond = System.Diagnostics.Stopwatch.Frequency;
        DownloadPhase oPhase = new DownloadPhase(() => lTicks);
        FolderProgress oFirst = new FolderProgress("DCIM", 100);
        FolderProgress oSecond = new FolderProgress("Movies", 100);
        string strScan;
        FolderProgress oActive;
        Func<bool> dShow = () => oPhase.ShowPercentage(out _, out _);

        // The empty string marks a root scan, while null means that enumeration has ended.
        oPhase.ScanningFolder = "";
        lTicks += 20 * lSecond;
        Check(!oPhase.ShowPercentage(out strScan, out oActive) && strScan.Equals("") && oActive == null,
            "Device root scan stays in marquee");
        oPhase.ScanningFolder = null;
        Check(!dShow(), "Empty folder has no percentage");

        // Four separate files take 0.5 + 3 + 0.8 + 6 seconds of actual transfer time.
        foreach (int nMilliseconds in new[] { 500, 3000, 800 })
        {
            oPhase.Copy(
                oFirst,
                (oFile, oOutput) => lTicks += nMilliseconds * lSecond / 1000,
                null,
                Stream.Null);
            lTicks += 20 * lSecond;
            Check(!dShow(), "Idle time between short files does not count");
        }

        // Reach the exact threshold inside a copy before testing the transition to percentage mode.
        oPhase.Copy(
            oFirst,
            (oFile, oOutput) =>
            {
                lTicks += 57 * lSecond / 10;
                Check(!dShow(), "Exactly ten seconds still uses marquee");
                lTicks += 3 * lSecond / 10;
                Check(oPhase.ShowPercentage(out strScan, out oActive) && oActive == oFirst,
                    "Switch during the fourth file after 10.3 seconds in one folder");
            },
            null,
            Stream.Null);
        // The interval between two copies must not reset a folder that already passed the threshold.
        Check(dShow(), "Keep the percentage between files of the same folder");
        oPhase.Copy(
            oFirst,
            (oFile, oOutput) => Check(dShow(), "Another short file keeps the normal bar"),
            null,
            Stream.Null);

        oPhase.ScanningFolder = "Movies";
        Check(!dShow(), "A scan takes precedence over the previous folder");
        oPhase.ScanningFolder = null;
        // The next folder must start with its own timing state even if the previous one showed progress.
        Check(!dShow(), "Empty or skipped folders cannot revive previous progress");

        oPhase.Copy(
            oSecond,
            (oFile, oOutput) =>
            {
                lTicks += 2 * lSecond;
                Check(!dShow(), "New folder starts with its own time budget");
                // Nest a second copy to make overlapping work deterministic without relying on thread scheduling.
                oPhase.Copy(
                    oSecond,
                    (oOther, oStream) => lTicks += 6 * lSecond,
                    null,
                    Stream.Null);
                Check(!dShow(), "Parallel copies must not count the same six seconds twice");
                lTicks += 3 * lSecond;
                Check(dShow(), "Parallel transfers use elapsed folder time");
                oPhase.ScanningFolder = "Empty";
                Check(!dShow(), "Scanning temporarily hides parallel progress");
                // Ending a scan restores the elapsed transfer time of the still active folder.
                oPhase.ScanningFolder = null;
                Check(dShow(), "The active folder retains its accumulated transfer time");
            },
            null,
            Stream.Null);

        try
        {
            // A failed copy must release its timing state even when the callback never returns normally.
            oPhase.Copy(
                oFirst,
                (oFile, oOutput) => { throw new IOException(); },
                null,
                Stream.Null);
            throw new Exception("Expected a failed download");
        }
        catch (IOException) { }
        lTicks += 60 * lSecond;
        Check(!dShow(), "Download failure clears the active phase");
    }

    /// <summary>Exercises folder progress, skipped files and the scope of temporary file cleanup.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestProgressAndCleanup(string root)
    {
        string folder = Path.Combine(root, "cleanup");
        string year = Directory.CreateDirectory(Path.Combine(folder, "2024")).FullName;
        string restore = Directory.CreateDirectory(Path.Combine(year, "RestoreInfo")).FullName;
        string unused = Directory.CreateDirectory(Path.Combine(folder, "unused")).FullName;
        string historyTemp = Path.Combine(folder, ImportHistory.FileName + "." + Guid.NewGuid().ToString("N") + ".tmp");
        string old = TemporaryFilesCleanup.NewPath(year);
        string oldInfo = TemporaryFilesCleanup.NewPath(restore);
        string unusedTemp = TemporaryFilesCleanup.NewPath(unused);
        string unrelated = Path.Combine(year, "other.tmp");
        // Use the same age for import remnants and unrelated files to exercise the filename filter.
        foreach (string path in new[] { old, oldInfo, unusedTemp, unrelated, historyTemp })
        {
            File.WriteAllText(path, "old");
            File.SetCreationTimeUtc(path, DateTime.UtcNow.AddDays(-1));
        }
        var dest = new ImportFolderDestination(folder, true, false, SubfolderDistributionType.FileYearFolder,
            false, () => false, bCreateSavedInfo: true);
        string recent = TemporaryFilesCleanup.NewPath(year);
        // A future creation time must not protect an import remnant from cleanup.
        File.WriteAllText(recent, "current run");
        File.SetCreationTimeUtc(recent, DateTime.UtcNow.AddMinutes(1));
        // Split a known-length file into two writes so the intermediate percentage is observable.
        var file = new MediaFile("clip.mp4", 10000, new DateTime(2024, 5, 6), "device", "id", "DCIM");
        var group = MediaGroup.ForImport(new[] { file }).Single();
        dest.ImportGroup(group, (source, output) =>
        {
            var data = new byte[5000];
            Check(!dest.m_oDownloadPhase.ShowPercentage(out _, out FolderProgress oActive) &&
                oActive == group.ProgressTracker, "Copy starts in marquee with an active folder");
            Check(group.ProgressTracker.Percent == 0, "Initial folder progress");
            output.Write(data, 0, data.Length);
            Check(group.ProgressTracker.Percent >= 49 && group.ProgressTracker.Percent <= 50, "Progress during file copy");
            // Inspect staging locations before the second write can finish and publish the file.
            Check(Directory.GetFiles(folder, "*.tmp").Length == 2 &&
                Directory.GetFiles(year, "*.tmp").Length == 3, "Stage video in the root before choosing a year");
            output.Write(data, 0, data.Length);
        });
        Check(group.ProgressTracker.Percent == 100 && dest.Imported == 1, "Folder progress reaches completion");
        dest.CleanupTemporaryFiles();
        // Check both the staging root and the output folders used by the completed group.
        Check(!File.Exists(historyTemp) && !File.Exists(old) && !File.Exists(oldInfo), "Clean used folders");
        Check(!File.Exists(recent), "Remove import remnants regardless of creation time");
        Check(File.Exists(unrelated) && File.Exists(unusedTemp), "Preserve unrelated files and unused folders");
        group = MediaGroup.ForImport(new[] { file }).Single();
        dest.ImportGroup(group, (source, output) =>
            { throw new Exception("Repeated file should be skipped"); });
        Check(group.ProgressTracker.Percent == 100 && dest.Imported == 1, "Skipped files count toward folder completion");
    }

    /// <summary>Checks direct copying with recovery disabled for known and unknown lengths.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestWithoutSavedInfo(string root)
    {
        string folder = Path.Combine(root, "noSavedInfo");
        var dest = new ImportFolderDestination(folder, false, false, SubfolderDistributionType.NoSubfolders,
            false, () => false, bCreateSavedInfo: false,
            dAnalyzerFactory: file => throw new Exception("Unexpected analysis"));
        dest.FileAnalyzed += (path, info) => throw new Exception("Unexpected SavedInfo");
        var date = new DateTime(2024, 5, 6);
        // Neither known nor unknown lengths should trigger a read-back when recovery is disabled.
        foreach (int size in new[] { 1, -1 })
        {
            string name = "clip" + size + ".mp4";
            dest.Import(new MediaFile(name, size, date, "device", "id"), output =>
            {
                Check(output is FileStream && !output.CanRead, "Direct write without analysis or replay");
                output.WriteByte(42);
            });
            Check(File.ReadAllBytes(Path.Combine(folder, "2024-05-06 " + name)).Single() == 42,
                "Media copied without SavedInfo");
        }
        Check(dest.Imported == 2 && XElement.Load(Path.Combine(folder, ImportHistory.FileName)).Elements("f").Count() == 2,
            "Import history remains active without SavedInfo");
        Check(!Directory.Exists(Path.Combine(folder, "RestoreInfo")), "No RestoreInfo directory when disabled");
    }

    /// <summary>Reads a big-endian integer from the SyncFolders v2 header.</summary>
    /// <param name="aBytes">Serialized recovery data.</param>
    /// <param name="nOffset">Position of the first of eight bytes.</param>
    private static long ReadHeaderValue(
        byte[] aBytes,
        int nOffset)
    {
        long lValue = 0;
        for (int i = 0; i < 8; ++i)
            lValue = (lValue << 8) | aBytes[nOffset + i];
        return lValue;
    }

    /// <summary>Reconstructs the recovery rows and checksums from source bytes independently of SavedInfo.</summary>
    /// <param name="strPath">Published .chk file.</param>
    /// <param name="aSource">Original bytes without padding.</param>
    /// <param name="dtmUtc">Expected UTC modification time.</param>
    private static void VerifyRecoveryFile(
        string strPath,
        byte[] aSource,
        DateTime dtmUtc)
    {
        const int c_nBlockBytes = 4096;
        byte[] aFile = File.ReadAllBytes(strPath);
        int nBlocks = (aSource.Length + c_nBlockBytes - 1) / c_nBlockBytes;
        Check(Encoding.ASCII.GetString(aFile, 0, 28).Equals("SyncFolders Saved Info v2.0\u001a"), "Recovery signature");
        Check(ReadHeaderValue(aFile, 28) == dtmUtc.Ticks && ReadHeaderValue(aFile, 36) == aSource.Length &&
            ReadHeaderValue(aFile, 44) == nBlocks, "Recovery timestamp, length and checksum count");
        int nRows = checked((int)ReadHeaderValue(aFile, 52));
        Check(nRows == 1 || nRows == 2, "Recovery row count");
        // Derive the variable header size from the stored row count before inspecting recovery bytes.
        int nHeaderBytes = 60 + 8 * nRows;
        int nRecoveryBytes = 0;
        for (int nRow = 0; nRow < nRows; ++nRow)
        {
            int nWidth = checked((int)ReadHeaderValue(aFile, 60 + nRow * 8));
            Check(nBlocks == 0 ? nWidth == 0 : nWidth > 0 && nWidth <= nBlocks, "Recovery row width");
            nRecoveryBytes += nWidth * c_nBlockBytes;
        }

        // The header displaces the last part of the first block to the end of both rows.
        byte[] aRecovery = new byte[nRecoveryBytes];
        if (nRecoveryBytes > 0)
        {
            Buffer.BlockCopy(aFile, 0, aRecovery, 0, nRecoveryBytes);
            Buffer.BlockCopy(aFile, nHeaderBytes, aRecovery, 0, c_nBlockBytes - nHeaderBytes);
            Buffer.BlockCopy(aFile, nRecoveryBytes, aRecovery, c_nBlockBytes - nHeaderBytes, nHeaderBytes);
        }
        int nOffset = 0;
        // Reconstruct the expected recovery rows independently from the original source bytes.
        for (int nRow = 0; nRow < nRows; ++nRow)
        {
            int nWidth = (int)ReadHeaderValue(aFile, 60 + nRow * 8);
            byte[] aRow = new byte[nWidth * c_nBlockBytes];
            for (int i = 0; i < aSource.Length; ++i)
                aRow[i % aRow.Length] ^= aSource[i];
            foreach (byte byExpected in aRow)
                Check(aRecovery[nOffset++] == byExpected, "Recovery block mismatch");
        }

        // Skip the stored header before comparing the individual block checksums.
        nOffset += nHeaderBytes;
        for (int nBlock = 0; nBlock < nBlocks; ++nBlock)
        {
            byte[] aChecksum = new byte[3];
            int nStart = nBlock * c_nBlockBytes;
            for (int i = 0; i < c_nBlockBytes && nStart + i < aSource.Length; ++i)
                aChecksum[i % 3] ^= aSource[nStart + i];
            foreach (byte byExpected in aChecksum)
                Check(aFile[nOffset++] == byExpected, "Recovery block checksum");
        }
    }

    /// <summary>Checks recovery data against the original bytes and simulates failures during publication.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestSavedInfo(string root)
    {
        var date = new DateTime(2024, 5, 6, 12, 34, 56, DateTimeKind.Local);
        bool cancel = false;
        var dest = new ImportFolderDestination(Path.Combine(root, "savedInfo"), false, false,
            SubfolderDistributionType.NoSubfolders, false, () => cancel, bCreateSavedInfo: true);
        SyncFoldersApi.SavedInfo result = null;
        string path = null;
        // Capture the published result separately from the recovery file read back from disk.
        dest.FileAnalyzed += (name, info) =>
        {
            Check(result == null && File.Exists(name), "One analysis per committed file");
            result = info;
            path = name;
        };

        // Include empty files, partial blocks, exact block boundaries and an initially unknown size.
        foreach (long size in new long[] { 0, 1, 4095, 4096, 4097, 8192, 131075, -1 })
        {
            result = null;
            byte[] data = new byte[size < 0 ? 8193 : size];
            new Random(data.Length).NextBytes(data);
            DateTime started = DateTime.UtcNow;
            int transfers = 0;
            dest.Import(new MediaFile("test" + size + ".mp4", size, date, "device", "id"), output =>
            {
                transfers++;
                // Use a write size that crosses block boundaries at different offsets on each iteration.
                for (int i = 0; i < data.Length; i += 701)
                    output.Write(data, i, Math.Min(701, data.Length - i));
                Check(result == null, "No result before commit");
            });
            Check(transfers == 1 && result != null && result.Length == data.Length &&
                File.ReadAllBytes(path).SequenceEqual(data), "SavedInfo metadata and unchanged output");
            string restore = Path.Combine(Path.GetDirectoryName(path), "RestoreInfo");
            var flags = FileAttributes.Hidden | FileAttributes.System;
            Check((File.GetAttributes(restore) & flags) == flags, "RestoreInfo directory attributes");
            string chk = Path.Combine(restore, Path.GetFileName(path) + ".chk");
            Check(File.GetLastWriteTimeUtc(chk) == File.GetLastWriteTimeUtc(path), "New .chk timestamp");
            // Check the attributes on the published file after the temporary name has been replaced.
            Check((File.GetAttributes(chk) & flags) == flags, "New .chk is hidden and system");
            string marker = Path.Combine(restore, Path.GetFileName(path) + ".chked");
            Check(new FileInfo(marker).Length == 0 && (File.GetAttributes(marker) & flags) == flags &&
                File.GetLastWriteTimeUtc(marker) >= started && File.GetLastWriteTimeUtc(marker) <= DateTime.UtcNow,
                "Empty hidden system marker with current timestamp");
            VerifyRecoveryFile(
                chk,
                data,
                date.ToUniversalTime());
        }

        // Cancel after a complete block. A full buffer alone must never publish recovery metadata.
        result = null;
        dest.Import(new MediaFile("cancel.mp4", 4096, date, "device", "id"), output =>
        {
            output.Write(new byte[4096], 0, 4096);
            cancel = true;
        });
        Check(result == null && Directory.GetFiles(Path.Combine(dest.FolderPath, "RestoreInfo")).Length == 16,
            "No SavedInfo published on cancellation");

        string failure = Path.Combine(root, "blockedChk");
        var blocked = new ImportFolderDestination(failure, false, false,
            SubfolderDistributionType.NoSubfolders, false, () => false, bCreateSavedInfo: true);
        string name = "2024-05-06 blocked.mp4";
        string folder = Path.Combine(failure, "RestoreInfo");
        // Occupy the expected file path with a directory to provoke a deterministic publication error.
        Directory.CreateDirectory(Path.Combine(folder, name + ".chk"));
        try
        {
            blocked.Import(new MediaFile("blocked.mp4", 1, date, "device", "id"), output => output.WriteByte(1));
            throw new Exception("Expected blocked .chk to fail");
        }
        catch (IOException) { }
        Check(blocked.Imported == 0 && !File.Exists(Path.Combine(failure, name)) &&
            !File.Exists(Path.Combine(failure, ImportHistory.FileName)) && Directory.GetFiles(folder).Length == 0,
            "Failed .chk commit leaves no imported file, history or temporary data");

        string other = "2024-05-06 marker.mp4";
        string previous = Path.Combine(folder, other + ".chk");
        File.WriteAllText(previous, "previous");
        Directory.CreateDirectory(Path.Combine(folder, other + ".chked"));
        // Repeat the failure at the marker stage to exercise replacement of existing recovery data.
        try
        {
            blocked.Import(new MediaFile("marker.mp4", 1, date, "device", "id"), output => output.WriteByte(2));
            throw new Exception("Expected blocked .chked to fail");
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        Check(blocked.Imported == 0 && !File.Exists(Path.Combine(failure, other)) &&
            !File.Exists(Path.Combine(failure, ImportHistory.FileName)) && Directory.GetFiles(folder).Length == 0,
            "Marker failure leaves no new .chk or backup");
    }

    /// <summary>Checks exact block boundaries, short writes, cancellation and parallel analyzer isolation.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestBlockAnalysis(string root)
    {
        string folder = Path.Combine(root, "analysis");
        DateTime date = new DateTime(2024, 5, 6);
        bool cancel = false;
        BlockProbe probe = null;
        var dest = new ImportFolderDestination(folder, false, false, SubfolderDistributionType.NoSubfolders,
            false, () => cancel, bCreateSavedInfo: true, dAnalyzerFactory: file => probe);
        foreach (int length in new[] { 0, 1, 4095, 4096, 4097, 8192, 8193, 131075 })
        {
            var data = new byte[length];
            new Random(length).NextBytes(data);
            probe = new BlockProbe(data);
            string name = length + ".mp4";
            dest.Import(new MediaFile(name, length, date, "device", "id"), output =>
            {
                output.Write(data, 0, 0);
                // Split the input away from a block boundary and flush before delivering the remaining bytes.
                int split = Math.Min(7, length);
                output.Write(data, 0, split);
                output.Flush();
                Check(probe.Blocks == 0, "Flush must not end a block");
                output.Write(data, split, length - split);
                Check(probe.Blocks == length / 4096 && !probe.Completed, "Full blocks analyzed during copy");
            });
            Check(probe.Completed && File.ReadAllBytes(Path.Combine(folder, "2024-05-06 " + name))
                .SequenceEqual(data), "Padding must never reach the destination");
        }

        // A cancelled partial block must not be completed when the wrapper is disposed.
        probe = new BlockProbe(new byte[] { 1, 2 });
        var partial = new MediaFile("cancel.mp4", 2, date, "device", "id");
        dest.Import(partial, output => { output.WriteByte(1); cancel = true; });
        Check(!probe.Completed && probe.Blocks == 0, "Cancelled partial block");
        cancel = false;
        try { dest.Import(partial, output => output.WriteByte(1)); throw new Exception("Short copy accepted"); }
        catch (IOException) { }
        Check(!probe.Completed && probe.Blocks == 0, "Incomplete partial block");

        string source = Directory.CreateDirectory(Path.Combine(root, "analysisSource")).FullName;
        var probes = new System.Collections.Concurrent.ConcurrentBag<BlockProbe>();
        // Give every input a distinct byte pattern to expose accidental sharing between workers.
        for (int i = 1; i <= 6; i++)
            File.WriteAllBytes(Path.Combine(source, i + ".mp4"), Enumerable.Repeat((byte)i, 8192 + i).ToArray());
        var parallel = new ImportFolderDestination(Path.Combine(root, "analysisTarget"), true, true,
            SubfolderDistributionType.NoSubfolders, true, () => false, bCreateSavedInfo: true, dAnalyzerFactory: file =>
            {
                var check = new BlockProbe(File.ReadAllBytes(file.Location));
                probes.Add(check);
                return check;
            });
        new GeneralDriveFileTransfer(source).StartImport(parallel);
        Check(probes.Count == 6 && probes.All(p => p.Completed), "Each parallel copy has its own analyzer");
    }

    /// <summary>Verifies that adding history records preserves the existing UTF-8 prefix.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestAppend(string root)
    {
        string folder = Directory.CreateDirectory(Path.Combine(root, "append")).FullName;
        string path = Path.Combine(folder, ImportHistory.FileName);
        string prefix = "<i><!-- Grüße --><d>unused</d><p>old</p><p>Fotos</p><d>A&amp;B</d>" +
            "<f s='1' d='1' p='1' t='20240503121000000'>alt.jpg</f>\n";
        File.WriteAllText(path, prefix + "</i>\r\n", new UTF8Encoding(false));
        var history = ImportHistory.Load(folder);
        DateTime date = DateTime.UtcNow;
        history.Add(new MediaFile("neu.jpg", 2, date, "A&B", @"Fotos\neu.jpg", "Fotos"));
        history.Add(new MediaFile("ü.mp4", 3, date, "Kamera", @"Filme\ü.mp4", "Filme"));
        // Persist the batch before checking which bytes of the existing document changed.
        history.Save();
        byte[] bytes = File.ReadAllBytes(path);
        byte[] before = Encoding.UTF8.GetBytes(prefix);
        Check(bytes.Take(before.Length).SequenceEqual(before), "Unchanged XML prefix");
        var xml = XElement.Load(path);
        Check(xml.Elements("d").Count() == 3 && xml.Elements("p").Count() == 3 &&
            (int)xml.Elements("f").Last().Attribute("d") == 2 &&
            (int)xml.Elements("f").Last().Attribute("p") == 2, "Continue ordinal tables");
        // Saving with no pending records must leave every byte untouched.
        history.Save();
        Check(bytes.SequenceEqual(File.ReadAllBytes(path)), "No duplicate save");
        history.Add(new MediaFile("3.mp4", 1, date, "Kamera", @"Filme\3.mp4", "Filme"));
        history.Save();
        var all = ImportHistory.Load(folder).Files.ToArray();
        Check(all.Length == 4 && all[1].SourceDeviceId == "A&B" && all[1].SourceDirectory == "Fotos"
            && all[3].SourceDirectory == "Filme" && all[3].SourceDeviceId == "Kamera",
            "Repeated append and reference reuse");
        // Compare the entire original byte prefix before checking the new tail.
        Check(File.ReadAllBytes(path).Take(bytes.Length - 4).SequenceEqual(bytes.Take(bytes.Length - 4)),
            "Only replace the closing tag");
        // A separate handle locks every byte before the closing tag.
        using (var guard = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
        using (var output = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
        {
            guard.Lock(0, bytes.Length - 4);
            try { ImportHistory.ReplaceTail(output, Encoding.UTF8.GetBytes("<!-- tail --></i>")); }
            finally { guard.Unlock(0, bytes.Length - 4); }
        }
        Check(File.ReadAllText(path).EndsWith("<!-- tail --></i>"), "Write with locked prefix");
        history = ImportHistory.Load(folder);
        // Exercise XML escaping and multibyte UTF-8 data together so character offsets cannot pass as byte offsets.
        const string specialName = "Ä & <test> \"' 𐐷.jpg";
        const string specialDevice = "A&B<\"'>\r\n";
        const string specialPath = @"Fotos & Videos\Köln & Bonn.jpg";
        history.Add(new MediaFile(specialName, 8, date, specialDevice, specialPath));
        history.Save();
        var special = ImportHistory.Load(folder).Files.Last();
        Check(special.FileName == specialName && special.SourceDeviceId == specialDevice &&
            special.Location == null, "UTF-8 and XML escaping without target paths");
        string tail = File.ReadAllText(path);
        // Check the serialized suffix as well as the decoded values to catch incorrect XML escaping.
        Check(tail.Contains("Ä &amp; &lt;test&gt; &quot;&apos;") &&
            !tail.Contains(" l=\"") && !tail.Contains("Köln") && tail.EndsWith("</i>"), "Escaped tail");
        history.Add(new MediaFile("4.mp4", 1, date, "Kamera", @"Filme\4.mp4"));
        DateTime stamp = File.GetLastWriteTimeUtc(path);
        File.AppendAllText(path, "broken");
        File.SetLastWriteTimeUtc(path, stamp);
        bytes = File.ReadAllBytes(path);
        try { history.Save(); throw new Exception("Appended without closing tag"); }
        catch (InvalidDataException) { }
        Check(bytes.SequenceEqual(File.ReadAllBytes(path)), "Invalid tail remains intact");
    }

    /// <summary>Combines the three skip policies with different states of the destination file.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestImportOptions(string root)
    {
        DateTime date = new DateTime(2024, 5, 3, 10, 0, 0, DateTimeKind.Local);
        var source = new MediaFile("a.jpg", 1, date, "camera", "source");
        // Each bit selects one skip option. Exercise all eight combinations against the same source states.
        for (int mask = 0; mask < 8; mask++)
        {
            bool present = (mask & 1) != 0, deleted = (mask & 2) != 0, duplicate = (mask & 4) != 0;
            // Only the calculated path counts, regardless of earlier placement.
            foreach (string state in new[] { "new", "present", "deleted", "duplicate", "moved" })
            {
                string folder = Directory.CreateDirectory(Path.Combine(root, state + mask)).FullName;
                var history = ImportHistory.Load(folder);
                if (state == "present")
                {
                    File.WriteAllBytes(Path.Combine(folder, "2024-05-03 a.jpg"), new byte[] { 1 });
                    history.Add(new MediaFile("a.jpg", 1, date, "camera", @"old\a.jpg"));
                }
                // A copy in an old folder does not count as present at the currently calculated path.
                if (state == "moved")
                {
                    Directory.CreateDirectory(Path.Combine(folder, "old"));
                    File.WriteAllBytes(Path.Combine(folder, @"old\a.jpg"), new byte[] { 1 });
                    history.Add(new MediaFile("a.jpg", 1, date, "camera", @"old\a.jpg"));
                }
                if (state == "deleted")
                    history.Add(new MediaFile("a.jpg", 1, date, "camera", "missing.jpg"));
                if (state == "duplicate")
                {
                    string path = Path.Combine(folder, "2024-05-03 a.jpg");
                    File.WriteAllBytes(path, new byte[] { 1 });
                    File.SetLastWriteTime(path, date);
                }
                history.Save();
                // Reload the on-disk history for each case to avoid carrying decisions between combinations.
                var loaded = ImportHistory.Load(folder);
                int initial = loaded.Files.Count();
                var dest = new ImportFolderDestination(folder, present, deleted,
                    SubfolderDistributionType.NoSubfolders, duplicate, () => false, loaded);
                int copies = 0;
                dest.Import(source, output => { copies++; output.WriteByte(1); });
                bool skip = state == "present" && present ||
                    (state == "deleted" || state == "moved") && deleted || state == "duplicate" && duplicate;
                int expected = skip ? 0 : 1;
                Check(copies == expected && dest.Imported == expected &&
                    ImportHistory.Load(folder).Files.Count() == (initial == 0 ? expected : initial),
                    "Import options " + mask + " state " + state);
            }
        }
    }

    /// <summary>Checks that repeated imports reuse source references even after changing placement.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestReimport(string root)
    {
        string folder = Directory.CreateDirectory(Path.Combine(root, "repeat")).FullName;
        string path = Path.Combine(folder, ImportHistory.FileName);
        var date = new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Local).AddTicks(123);
        var photo = new MediaFile("a.jpg", 1, date, "camera", "source");
        Action<Stream> copy = output => output.WriteByte(1);
        var first = new ImportFolderDestination(folder, false, false,
            SubfolderDistributionType.NoSubfolders, false, () => false);
        first.Import(photo, copy);
        Check(String.Concat(XElement.Load(path).Elements().Select(e => e.Name.LocalName)) == "dpf",
            "First file and references persisted before the next import");
        // A second physical copy must reuse the existing source record.
        first.Import(photo, copy);
        Check(first.Imported == 2 && XElement.Load(path).Elements("f").Count() == 1,
            "Two copies during one import share a history entry");

        byte[] before = File.ReadAllBytes(path);
        // Changing the destination layout must not create another history entry for the same source.
        var next = new ImportFolderDestination(folder, false, false,
            SubfolderDistributionType.FileDateFolder, false, () => false);
        next.Import(photo, copy);
        Check(next.Imported == 1 && before.SequenceEqual(File.ReadAllBytes(path)),
            "Reimport into another folder leaves history unchanged");

        // Introduce a directory and then a device separately to check when each reference is emitted.
        next.Import(new MediaFile("b.jpg", 1, date, "camera", "source", "Second"), copy);
        Check(String.Concat(XElement.Load(path).Elements().Select(e => e.Name.LocalName)) == "dpfpf",
            "New folder persisted before its file immediately");
        next.Import(new MediaFile("a.jpg", 1, date, "phone", "source", "Second"), copy);
        Check(String.Concat(XElement.Load(path).Elements().Select(e => e.Name.LocalName)) == "dpfpfdf",
            "New device persisted before its file immediately");
        next.Import(new MediaFile("c.jpg", 1, date.AddDays(1), "tablet", "source", "Third"), copy);
        var xml = XElement.Load(path);
        Check(String.Concat(xml.Elements().Select(e => e.Name.LocalName)) == "dpfpfdfdpf",
            "New directories and devices precede the first reference");
        var files = ImportHistory.Load(folder).Files.ToArray();
        Check(files.Length == 4 && files[1].SourceDeviceId == "camera" &&
            files[2].SourceDeviceId == "phone" && files[3].SourceDeviceId == "tablet" &&
            files[3].SourceDirectory == "Third" && files.All(f => f.Location == null), "Reference round trip after reimport");
    }

    /// <summary>Check duplicate matching across sources and after camera prefix removal.</summary>
    /// <param name="strRoot">Isolated test directory.</param>
    private static void TestDuplicateOrigins(string strRoot)
    {
        string strFolder = Path.Combine(strRoot, "duplicateOrigins");
        DateTime dtmDate = new DateTime(
            2026,
            12,
            15,
            11,
            0,
            0,
            DateTimeKind.Local);
        // Creates a fresh destination with only duplicate filtering enabled.
        ImportFolderDestination Open() => new ImportFolderDestination(
            strFolder,
            false,
            false,
            SubfolderDistributionType.NoSubfolders,
            true,
            () => false);

        // Creates a one-byte photo with a fixed modification time.
        // strName: Original camera file name.
        // strDevice: Source device identifier.
        // strDirectory: Folder on the source device.
        MediaFile Photo(
            string strName,
            string strDevice,
            string strDirectory) => new MediaFile(
                strName,
                1,
                dtmDate.ToUniversalTime(),
                strDevice,
                "id",
                strDirectory);

        Open().Import(Photo("IMG_42.jpg", "camera", "A"), oStream => oStream.WriteByte(1));
        // Reload the history so the comparison uses the original name reconstructed from disk.
        ImportFolderDestination oReloaded = Open();
        oReloaded.Import(Photo("IMG_42.jpg", "camera", "B"), oStream => oStream.WriteByte(2));
        oReloaded.Import(Photo("IMG_42.JPG", "phone", "A"), oStream => oStream.WriteByte(3));
        Check(oReloaded.Imported == 0 && ImportHistory.Load(strFolder).Files.Count() == 1,
            "Same original name, size and time across folders and devices");

        oReloaded.Import(Photo("DSC42.jpg", "camera", "A"), oStream => oStream.WriteByte(4));
        string strNumbered = Path.Combine(strFolder, "2026-12-15 42 (2).jpg");
        Check(oReloaded.Imported == 1 && File.ReadAllBytes(strNumbered).Single() == 4,
            "Different original names sharing one target stem");
    }

    /// <summary>Distinguishes identical filenames from separate source folders and devices.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestSourceFolders(string root)
    {
        string folder = Directory.CreateDirectory(Path.Combine(root, "origins")).FullName;
        string path = Path.Combine(folder, ImportHistory.FileName);
        DateTime date = new DateTime(2026, 12, 15, 11, 0, 0, DateTimeKind.Local);
        var sources = new[] {
            new MediaFile("a.jpg", 1, date, "camera", "id1", @"DCIM\A"),
            new MediaFile("a.jpg", 1, date, "camera", "id2", @"DCIM\B"),
            new MediaFile("a.jpg", 1, date, "phone", "id3", @"DCIM\A")
        };
        // Disable duplicate filtering to exercise collision numbering for distinct source identities.
        for (int i = 0; i < sources.Length; i++)
        {
            var dest = new ImportFolderDestination(folder, true, true,
                SubfolderDistributionType.FileDateFolder, false, () => false);
            dest.Import(sources[i], output => output.WriteByte((byte)i));
            Check(dest.Imported == 1, "Different sources with identical metadata");
        }
        var entries = ImportHistory.Load(folder).Files.ToArray();
        Check(entries.Length == 3 && XElement.Load(path).Elements("p").Select(p => p.Value)
            .SequenceEqual(new[] { @"DCIM\A", @"DCIM\B" }), "p only contains original paths");
        // Reload after each collision so the test also checks the reconstructed ordinal assignments.
        for (int i = 0; i < entries.Length; i++)
        {
            string suffix = i == 0 ? "" : " (" + (i + 1) + ")";
            string relative = @"2026-12-15\2026-12-15 a" + suffix + ".jpg";
            Check(entries[i].Location == null && entries[i].SourceDirectory == sources[i].SourceDirectory &&
                File.ReadAllBytes(Path.Combine(folder, relative)).Single() == i, "Numbered file preserved");
            var reloaded = new ImportFolderDestination(folder, true, false,
                SubfolderDistributionType.FileDateFolder, false, () => false);
            reloaded.Import(sources[i], output => { throw new Exception("Repeated source not recognized"); });
        }

        // Reuse the same history under two layouts to distinguish source identity from placement.
        var current = ImportHistory.Load(folder);
        Check(!XElement.Load(path).Elements("f").Attributes("l").Any(), "No destination paths in history");
        var samePlacement = new ImportFolderDestination(folder, true, false,
            SubfolderDistributionType.FileDateFolder, false, () => false, current);
        samePlacement.Import(sources[0], output => { throw new Exception("Calculated path ignored"); });
        var changedPlacement = new ImportFolderDestination(folder, true, false,
            SubfolderDistributionType.NoSubfolders, false, () => false);
        changedPlacement.Import(sources[0], output => output.WriteByte(7));
        Check(changedPlacement.Imported == 1 && File.Exists(Path.Combine(folder, "2026-12-15 a.jpg")) &&
            ImportHistory.Load(folder).Files.Count() == 3, "Changed placement uses only current destination");
    }

    /// <summary>Uses the Windows WPD servers directly without opening or modifying any attached device.</summary>
    private static void TestPortableCom()
    {
        Check(Marshal.SizeOf(typeof(Wpd._tagpropertykey)) == 20 &&
            Marshal.SizeOf(typeof(Wpd.PROPVARIANT)) == (IntPtr.Size == 8 ? 24 : 16),
            "Native PROPERTYKEY and PROPVARIANT sizes");
        Check(typeof(Wpd.IPortableDeviceResources).GUID == new Guid("fd8878ac-d841-4d17-891c-e6829cdb6934"),
            "The resource reader has its own IID");

        Wpd.IPortableDeviceManager iManager =
            (Wpd.IPortableDeviceManager)new Wpd.PortableDeviceManagerClass();
        try
        {
            iManager.RefreshDeviceList();
            uint uCount = 0;
            iManager.GetDevices(null, ref uCount);
            // An empty device list is valid on machines without a connected phone.
            if (uCount > 0)
            {
                string[] astrIds = new string[uCount];
                iManager.GetDevices(astrIds, ref uCount);
                Check(astrIds.Take((int)uCount).All(strId => !String.IsNullOrEmpty(strId)),
                    "Device IDs returned by the COM manager");
            }
        }
        finally { Marshal.ReleaseComObject(iManager); }

        // Query the free-threaded implementation for the interface used by the background worker.
        Wpd.IPortableDevice iDevice = (Wpd.IPortableDevice)new Wpd.PortableDeviceFTMClass();
        Marshal.ReleaseComObject(iDevice);

        Wpd._tagpropertykey oKey = new Wpd._tagpropertykey(
            new Guid("EF6B490D-5CD8-437A-AFFC-DA8B60EE4A3C"), 7);
        Wpd.IPortableDeviceKeyCollection iKeys =
            (Wpd.IPortableDeviceKeyCollection)new Wpd.PortableDeviceKeyCollectionClass();
        try
        {
            iKeys.Add(ref oKey);
            Wpd._tagpropertykey oResult;
            iKeys.GetAt(0, out oResult);
            Check(oResult.fmtid == oKey.fmtid && oResult.pid == oKey.pid, "WPD property key round trip");
        }
        finally { Marshal.ReleaseComObject(iKeys); }

        // These methods occur after the scalar accessors in the native vtable.
        Wpd.IPortableDeviceValues iValues =
            (Wpd.IPortableDeviceValues)new Wpd.PortableDeviceValuesClass();
        try
        {
            Guid oFolder = new Guid("27E2E392-A111-48E0-AB0C-E17705A05F85");
            iValues.SetGuidValue(ref oKey, ref oFolder);
            Guid oResult;
            iValues.GetGuidValue(ref oKey, out oResult);
            Check(oResult == oFolder, "WPD folder content type");
            // Exercise the last COM slot and verify the result through the first one.
            iValues.Clear();
            uint uCount;
            iValues.GetCount(out uCount);
            Check(uCount == 0, "Last method of the WPD property bag");
        }
        finally { Marshal.ReleaseComObject(iValues); }

        // The collection must retain its own copy after the input variant has been released.
        Wpd.IPortableDevicePropVariantCollection iIds =
            (Wpd.IPortableDevicePropVariantCollection)new Wpd.PortableDevicePropVariantCollectionClass();
        try
        {
            Wpd.PROPVARIANT oId = new Wpd.PROPVARIANT
            {
                vt = (short)VarEnum.VT_LPWSTR,
                data = Marshal.StringToCoTaskMemUni("Kamera-Ä")
            };
            try { iIds.Add(ref oId); }
            finally { Wpd.PROPVARIANT.PropVariantClear(ref oId); }
            ushort uType;
            // Inspect the retained variant after the caller has released its original value.
            iIds.GetType(out uType);
            Check(uType == (ushort)VarEnum.VT_LPWSTR, "WPD variant type slot");
            iIds.GetAt(0, out oId);
            try
            {
                Check(oId.vt == (short)VarEnum.VT_LPWSTR &&
                    "Kamera-Ä".Equals(Marshal.PtrToStringUni(oId.data)), "WPD Unicode object ID");
            }
            finally { Wpd.PROPVARIANT.PropVariantClear(ref oId); }
            iIds.Clear();
            uint uCount;
            iIds.GetCount(out uCount);
            Check(uCount == 0, "WPD variant collection clear slot");
        }
        finally { Marshal.ReleaseComObject(iIds); }
    }

    /// <summary>Checks visibility independently of media filtering and simulates device removal during a write.</summary>
    /// <param name="strRoot">Isolated test directory.</param>
    private static void TestPortableImportOutcome(string strRoot)
    {
        PortableDeviceFileTransfer oPhone = new PortableDeviceFileTransfer("phone");
        string strEmpty = ImportPhotosAndVideos.Properties.Resources.NoDeviceContent;
        string strSkipped = string.Format(ImportPhotosAndVideos.Properties.Resources.ImportedCount, 0);
        Check(!string.IsNullOrEmpty(strEmpty) && strEmpty.Equals(oPhone.CompletionMessage(0, false)),
            "No visible device objects");
        // A storage object alone does not establish that the user has shared any media.
        oPhone.ObserveContent(new Guid("99ED0160-17FF-4C44-9D98-1D7A6F941921"));
        Check(strEmpty.Equals(oPhone.CompletionMessage(0, false)), "Storage alone is not a visible folder");
        oPhone.ObserveContent(new Guid("27E2E392-A111-48E0-AB0C-E17705A05F85"));
        Check(strSkipped.Equals(oPhone.CompletionMessage(0, false)), "Visible folders without media");
        oPhone = new PortableDeviceFileTransfer("phone");
        oPhone.ObserveContent(new Guid("EF2107D5-A52A-4243-A26B-62D4176D7603"));
        Check(strSkipped.Equals(oPhone.CompletionMessage(0, false)), "Already imported or unsupported files");
        Check(!PortableDeviceFileTransfer.IsDisconnect(new COMException("", unchecked((int)0x80004005))),
            "An unrelated COM error must not be hidden");

        string strFolder = Path.Combine(strRoot, "unplug");
        ImportFolderDestination oDest = new ImportFolderDestination(
            strFolder,
            true,
            false,
            SubfolderDistributionType.NoSubfolders,
            false,
            () => false,
            bCreateSavedInfo: true);
        // Simulate a disconnect after one successful file and during the next transfer.
        DateTime dtmDate = new DateTime(2020, 3, 15);
        MediaFile oFirst = new MediaFile(
            "saved.jpg",
            1,
            dtmDate,
            "phone",
            "first");
        oDest.Import(oFirst, oStream => oStream.WriteByte(7));
        MediaFile oPartial = new MediaFile(
            "interrupted.mp4",
            1024,
            dtmDate,
            "phone",
            "second");
        // Drivers report both device removal and generic device failure on interrupted reads.
        foreach (uint uError in new uint[] { 0x800701B1, 0x8007001F })
        {
            bool bDisconnected = false;
            try
            {
                oDest.Import(oPartial, oStream =>
                {
                    oStream.WriteByte(9);
                    throw new COMException("Disconnected", unchecked((int)uError));
                });
            }
            catch (COMException oError) when (PortableDeviceFileTransfer.IsDisconnect(oError))
            {
                bDisconnected = true;
            }

            // Only the fully published file should contribute to the completion message and history.
            Check(bDisconnected && oDest.Imported == 1 &&
                string.Format(ImportPhotosAndVideos.Properties.Resources.DeviceDisconnected, 1)
                    .Equals(oPhone.CompletionMessage(oDest.Imported, bDisconnected)), "Show the committed count");
        }
        string[] astrFiles = Directory.GetFiles(strFolder, "*", SearchOption.AllDirectories);
        Check(ImportHistory.Load(strFolder).Files.Single().FileName.Equals(oFirst.FileName) &&
            File.ReadAllBytes(Directory.GetFiles(strFolder, "*.jpg").Single()).Single() == 7 &&
            Directory.GetFiles(strFolder, "*.mp4").Length == 0 &&
            Directory.GetFiles(strFolder, "*.tmp", SearchOption.AllDirectories).Length == 0 &&
            astrFiles.Count(strPath => Path.GetExtension(strPath).Equals(".chk")) == 1 &&
            astrFiles.Count(strPath => Path.GetExtension(strPath).Equals(".chked")) == 1,
            "Unexpected files after disconnect: " + string.Join(", ", astrFiles));
    }

    /// <summary>Check USB serial extraction and formatted volume identities.</summary>
    /// <param name="strRoot">Local test directory on a formatted volume.</param>
    private static void TestSourceIdentifiers(string strRoot)
    {
        const string c_strClass = "#{6ac27878-a6fa-4155-ba85-f98f491d4f33}";
        const string c_strDirect = @"\\?\usb#vid_04e8&pid_6865#abc12345678" + c_strClass;
        const string c_strFunction = @"\\?\usb#vid_04e8&pid_6860&ms_comp_mtp&samsung_android#6&90dc09d&0&0000" + c_strClass;
        string strDirect = PortableSourceIdentity.Device(null, c_strDirect);
        string strSerial = PortableSourceIdentity.UsbSerial(c_strFunction, strId =>
        {
            Check(strId == @"USB\VID_04E8&PID_6860&MS_COMP_MTP&SAMSUNG_ANDROID\6&90DC09D&0&0000",
                "Locate the USB function");
            return @"USB\VID_04E8&PID_6860\abc12345678";
        });
        Check(strDirect == "WPD:Device:ABC12345678" && strDirect == "WPD:Device:" + strSerial,
            "Direct and composite connections share a serial");
        Check(PortableSourceIdentity.UsbSerial(c_strFunction, strId => @"USB\VID_0001&PID_0002\Hub") == null &&
            PortableSourceIdentity.UsbSerial(c_strFunction, strId => null) == null &&
            PortableSourceIdentity.UsbSerial(c_strDirect.Replace("abc12345678", "6&90dc09d&0&0000"), null) == null,
            "No hub, location or shared interface class as device ID");
        Check(PortableSourceIdentity.Device(null, c_strFunction.Replace("04e8", "0000")).StartsWith("WPD:Connection:"),
            "Missing physical parent");
        // Query the same local volume through a folder and its drive root.
        string strVolume = DriveSourceIdentity.Resolve(strRoot);
        Check(strVolume.StartsWith(DriveSourceIdentity.c_strPrefix, StringComparison.Ordinal) &&
            strVolume == DriveSourceIdentity.Resolve(Path.GetPathRoot(strRoot)), "Same local volume");
        Check(DriveSourceIdentity.FromSerial("exFAT", 123) == "Volume:EXFAT:0000007B" &&
            DriveSourceIdentity.FromSerial("EXFAT", 124) != DriveSourceIdentity.FromSerial("exFAT", 123) &&
            DriveSourceIdentity.FromSerial("NTFS", 0) == null && DriveSourceIdentity.FromSerial("NTFS", uint.MaxValue) == null,
            "Distinct cards and missing volume serials");
    }

    /// <summary>Check WPD device and storage identity across connections.</summary>
    /// <param name="strRoot">Isolated target for the on-disk history round trip.</param>
    private static void TestPortableIdentity(string strRoot)
    {
        const string c_strDirect = @"\\?\usb#vid_1234&pid_0001#phone#{interface}";
        const string c_strHub = @"\\?\usb#vid_1234&pid_0002#6&hub&0&0000#{interface}";
        Wpd.IPortableDeviceValues iValues =
            (Wpd.IPortableDeviceValues)new Wpd.PortableDeviceValuesClass();
        try
        {
            Wpd._tagpropertykey oSerial = new Wpd._tagpropertykey(
                new Guid("26D4979A-E643-4626-9E2B-736DC0C92FDC"), 9);
            // Both placeholder serials and generated USB locations require the connection fallback.
            iValues.SetStringValue(ref oSerial, "00000000");
            string strFallback = PortableSourceIdentity.Device(iValues, c_strDirect);
            iValues.SetStringValue(ref oSerial, "6&90dc09d&0&0000");
            Check(strFallback == PortableSourceIdentity.Device(iValues, c_strDirect), "Reject generated location as serial");
            Check(strFallback.StartsWith("WPD:Connection:", StringComparison.Ordinal) &&
                !strFallback.Contains("vid_") && !strFallback.Equals(PortableSourceIdentity.Device(null, c_strHub)),
                "Unidentified devices must not share a generic ID");

            Wpd._tagpropertykey oUnique = new Wpd._tagpropertykey(
                new Guid("463DD662-7FC4-4291-911C-7F4C9CCA9799"), 2);
            byte[] aUnique = Guid.NewGuid().ToByteArray();
            iValues.SetBufferValue(
                ref oUnique,
                aUnique,
                (uint)aUnique.Length);
            string strUnique = PortableSourceIdentity.Device(iValues, c_strDirect);
            // The functional ID should survive a different connection path.
            Check(strUnique.StartsWith("WPD:Id:", StringComparison.Ordinal) &&
                strUnique.Equals(PortableSourceIdentity.Device(iValues, c_strHub)),
                "Functional device ID is independent of USB port");

            iValues.SetStringValue(ref oSerial, " Abc-761 ");
            string strPhone = PortableSourceIdentity.Device(iValues, c_strDirect);
            iValues.SetStringValue(ref oSerial, "ABC-761");
            string strReconnected = PortableSourceIdentity.Device(iValues, c_strHub);
            Check(strPhone.Equals("WPD:Device:ABC-761") && strPhone.Equals(strReconnected),
                "Device serial survives USB mode and port changes");
            iValues.SetStringValue(ref oSerial, "ABC-762");
            string strOther = PortableSourceIdentity.Device(iValues, c_strHub);
            Check(!strPhone.Equals(strOther), "Two devices on one port");

            Wpd._tagpropertykey oStorage = new Wpd._tagpropertykey(
                new Guid("01A3057A-74D6-4E80-BEA7-DC4C212CE50A"), 8);
            Wpd._tagpropertykey oType = new Wpd._tagpropertykey(oStorage.fmtid, 2);
            // Fixed storage inherits the phone identity while a removable card can move between phones.
            Check(PortableSourceIdentity.Storage(iValues, strPhone).Equals(strPhone), "No storage serial");
            iValues.SetStringValue(ref oStorage, "card-17");
            iValues.SetUnsignedIntegerValue(ref oType, 3);
            Check(PortableSourceIdentity.Storage(iValues, strPhone).Equals(strPhone), "Fixed phone storage");
            iValues.SetUnsignedIntegerValue(ref oType, 4);
            string strCard = PortableSourceIdentity.Storage(iValues, strPhone);
            Check(strCard.Equals("WPD:Storage:CARD-17") &&
                strCard.Equals(PortableSourceIdentity.Storage(iValues, strOther)), "Card moved between phones");
            iValues.SetStringValue(ref oStorage, "card-18");
            string strSecondCard = PortableSourceIdentity.Storage(iValues, strPhone);
            Check(!strCard.Equals(strSecondCard), "Two cards in the same slot");

            // Verify that reconnects and card changes also survive serialization and reloading.
            string strTarget = Path.Combine(strRoot, "device-history");
            Wpd._tagpropertykey oName = new Wpd._tagpropertykey(
                new Guid("EF6B490D-5CD8-437A-AFFC-DA8B60EE4A3C"), 12);
            iValues.SetStringValue(ref oName, "IMG_20200812_120000.jpg");
            int nCopies = 0;
            foreach (string strId in new[] { strPhone, strReconnected, strOther, strCard, strSecondCard })
            {
                PortableDeviceFileTransfer oTransfer = new PortableDeviceFileTransfer(
                    nCopies == 0 ? c_strDirect : c_strHub);
                MediaFile oMedia = oTransfer.ReadMetadata(
                    iValues,
                    "object",
                    strId,
                    @"Storage\DCIM");
                ImportFolderDestination oDest = new ImportFolderDestination(
                    strTarget, true, false, SubfolderDistributionType.NoSubfolders, false, () => false);
                oDest.Import(oMedia, oStream => oStream.WriteByte((byte)++nCopies));
            }
            XElement oHistory = XElement.Load(Path.Combine(strTarget, ImportHistory.FileName));
            Check(nCopies == 4 && oHistory.Elements("d").Select(oEntry => oEntry.Value)
                .SequenceEqual(new[] { strPhone, strOther, strCard, strSecondCard }),
                "Reconnect skips one duplicate and persists only media identities");
        }
        finally { Marshal.ReleaseComObject(iValues); }
    }

    /// <summary>Exercises repeated WPD object IDs and back-references without a connected device.</summary>
    private static void TestPortableFolderTraversal()
    {
        var folders = new PortableDeviceFileTransfer.FolderStack("phone");
        Check(folders.Pop().Id == "DEVICE", "Start at device root");
        folders.Schedule("storage", "Internal", "phone");
        folders.Schedule("storage", "Internal", "phone");
        Check(folders.Count == 1 && folders.Pop().Id == "storage", "Schedule duplicate folder only once");
        folders.Schedule("DEVICE", @"Internal\Root", "phone");
        folders.Schedule("storage", @"Internal\Alias", "phone");
        // Previously visited objects must remain excluded even after they leave the pending stack.
        Check(folders.Count == 0, "Skip references to folders already scanned");
        folders.Schedule("camera1", @"Internal\DCIM\Camera", "phone");
        folders.Schedule("camera2", @"SD\DCIM\Camera", "card");
        Check(folders.Count == 2, "Same folder name on different storage remains distinct");
        Check(folders.Pop().SourceId.Equals("card") && folders.Pop().SourceId.Equals("phone"),
            "Each pending folder carries its own storage identity");
        var next = new PortableDeviceFileTransfer.FolderStack("phone");
        next.Schedule("storage", "Internal", "phone");
        Check(next.Count == 2, "Fresh folder tracking on the next import");
    }

    /// <summary>Checks exclusions against paths that resemble legitimate user album names.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestSourceFolderFilter(string root)
    {
        Check(SourceFolderFilter.ShouldSkip(@"Interner Speicher\ANDROID", "Data") &&
            SourceFolderFilter.ShouldSkip("SD-Karte/Android", "obb") &&
            !SourceFolderFilter.ShouldSkip(@"SD-Karte\Android", "media") &&
            !SourceFolderFilter.ShouldSkip(@"SD-Karte\MyAndroid", "data"), "Portable storage folder filter");

        string source = Path.Combine(root, "filterSource");
        string target = Path.Combine(root, "filterTarget");
        string[] excluded = { @"Android\data\app", @"Android\OBB\app", @"DCIM\.thumbnails",
            @"Pictures\THUMBS\hidden", "Thumbnails", ".Thumbs", ".cache", "$RECYCLE.BIN",
            "System Volume Information", ".Trashes", "RestoreInfo" };
        string[] included = { @"Android\media\app", @"DCIM\Camera", @"Pictures\Data", "Thumbs Up", "MyThumbnails" };
        int id = 0;
        // Give each fixture a unique file name so duplicate filtering cannot mask a folder selection error.
        foreach (string path in excluded.Concat(included))
        {
            string folder = Directory.CreateDirectory(Path.Combine(source, path)).FullName;
            File.WriteAllText(Path.Combine(folder, "photo" + id++ + ".jpg"), path);
        }
        var dest = new ImportFolderDestination(target, false, false, SubfolderDistributionType.NoSubfolders,
            false, () => false);
        new GeneralDriveFileTransfer(source).StartImport(dest);
        var copied = Directory.GetFiles(target, "*.jpg").Select(File.ReadAllText);
        Check(copied.OrderBy(x => x).SequenceEqual(included.OrderBy(x => x)), "Only exact excluded subtrees skipped");
    }

    /// <summary>Compares storage-relative phone paths with volume-relative drive paths.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestOriginalFolders(string root)
    {
        string folder = Path.Combine(root, "originalFolders");
        Func<ImportFolderDestination> open = () => new ImportFolderDestination(folder, true, false,
            SubfolderDistributionType.OriginalSubfolder, false, () => false);
        var dest = open();
        var date = new DateTime(2024, 5, 6);
        // Creates a photo for testing the mapping of source folders.
        // device: Identity of the volume or portable device.
        // path: Directory relative to the source root.
        MediaFile Photo(string device, string path) =>
            new MediaFile("pic.jpg", 1, date, device, "id", path);
        var phone = Photo("phone", @"Interner Speicher\DCIM\Camera");
        var card = Photo("phone", @"SD-Karte\DCIM\Camera");
        var top = Photo("phone", "Internal storage");
        var drive = Photo(@"\\?\Volume{test}\", @"Pictures\Trip");
        var volume = Photo(DriveSourceIdentity.FromSerial("exFAT", 123), @"First\Second");
        // Import a volume-backed file directly to test path reconstruction without a live drive transfer.
        dest.Import(volume, output => output.WriteByte(6));
        var raw = new MediaFile("pic.raf", 1, date, drive.SourceDeviceId, "id", drive.SourceDirectory);
        var external = new[] { drive, raw };
        dest.Import(phone, output => output.WriteByte(1));
        dest.Import(card, output => output.WriteByte(2));
        dest.Import(top, output => output.WriteByte(3));
        dest.ImportGroup(MediaGroup.ForImport(external, bFilesFromDrive: true).Single(), (file, output) => output.WriteByte(4));
        string name = "2024-05-06 pic";
        Check(File.ReadAllBytes(Path.Combine(folder, @"DCIM\Camera", name + ".jpg")).Single() == 1 &&
            File.ReadAllBytes(Path.Combine(folder, @"DCIM\Camera", name + " (2).jpg")).Single() == 2 &&
            File.Exists(Path.Combine(folder, name + ".jpg")), "Omit only the WPD storage level");
        Check(File.Exists(Path.Combine(folder, @"Pictures\Trip", name + ".jpg")) &&
            File.Exists(Path.Combine(folder, @"Pictures\Trip", name + ".raf")), "Retain the first external folder and sidecar");
        // Reopen the destination to force reconstruction from source paths rather than live transfer state.
        var again = open();
        Check(File.Exists(Path.Combine(folder, @"First\Second", name + ".jpg")), "Volume keeps first folder");
        foreach (var original in new[] { phone, card, top, volume })
            again.Import(original, output => { throw new Exception("Repeated WPD file"); });
        again.ImportGroup(MediaGroup.ForImport(external, bFilesFromDrive: true).Single(),
            (file, output) => { throw new Exception("Repeated drive file"); });
        Check(again.Imported == 0, "Original folders restored from history");
        // A parent component from device metadata must not escape the selected destination.
        try
        {
            again.Import(Photo("phone", @"Storage\..\other"), output => output.WriteByte(5));
            throw new Exception("Parent folder accepted");
        }
        catch (InvalidDataException) { }
    }

    /// <summary>Checks every possible main extension against all lower ranks and a companion.</summary>
    private static void TestMediaPriorities()
    {
        // Within a shared rank the ordinal file name decides, regardless of enumeration order.
        string[] astrExtensions = {
            "jpeg", "jpg", "heic", "heif", "m2ts", "mts", "cr3", "cr2", "nef", "arw", "raf",
            "dng", "tif", "tiff", "mov", "mp4", "m4v", "3gp", "avi", "png", "webp", "mkv",
            "webm", "mpeg", "mpg", "wmv", "bmp", "gif"
        };
        DateTime dtmDate = new DateTime(2020, 3, 15);
        List<MediaFile> aFiles = new List<MediaFile>
        {
            new MediaFile(
                "clip.aae",
                1,
                dtmDate,
                "camera",
                "sidecar")
        };
        Check(!MediaGroup.GroupFiles(aFiles).Any(), "Companions alone cannot start a group");
        // Add higher-priority formats one at a time so each new candidate must become the main file.
        foreach (string strExtension in astrExtensions.Reverse())
        {
            string strName = "clip." + strExtension.ToUpperInvariant();
            MediaFile oCandidate = new MediaFile(
                strName,
                1,
                dtmDate,
                "camera",
                strName);
            aFiles.Add(oCandidate);
            MediaGroup oGroup = MediaGroup.GroupFiles(aFiles).Single();
            Check(oGroup.MainFile == oCandidate && oGroup.Files.Count == aFiles.Count,
                "Main file priority for " + strName);
        }
    }

    /// <summary>Checks that companion files keep their shared name through renaming and collisions.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestMediaGroups(string root)
    {
        string input = Directory.CreateDirectory(Path.Combine(root, "groupSource")).FullName;
        string folder = Path.Combine(root, "groupTarget");
        DateTime main = new DateTime(2023, 10, 4, 17, 0, 0, DateTimeKind.Local);
        DateTime other = main.AddDays(10);
        Action<string, DateTime> add = (name, date) =>
        {
            string path = Path.Combine(input, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, name);
            File.SetLastWriteTime(path, date);
        };
        add(@"A\photo.CR2", other);
        add(@"A\PHOTO.RAF", other);
        add(@"A\photo.MTS", other);
        add(@"A\Photo.JpEg", main);
        // Include both simple and compound companion names in the same source directory.
        add(@"A\clip.modd", other);
        add(@"A\CLIP.MOFF", other);
        add(@"A\Clip.M2TS", main);
        add(@"A\Clip.M2TS.modd", other);
        add(@"A\raw.raf", other);
        add(@"A\orphan.moff", other);
        // Reuse the same photo stem in another directory to ensure grouping stays local to the source folder.
        add(@"B\Photo.jpg", other);
        add(@"B\Photo.CR2", main);
        add(@"B\Trip.MTS", main);
        add(@"B\trip.modd", other);
        var drive = new GeneralDriveFileTransfer(input);
        Func<ImportFolderDestination> destination = () => new ImportFolderDestination(folder, true,
            false, SubfolderDistributionType.FileDateFolder, false, () => false);
        var first = destination();
        drive.StartImport(first);
        Check(first.Imported == 13, "Directory groups and unpaired sidecar");
        // Compare original contents as well as target names to detect a companion assigned to the wrong group.
        string photos = Path.Combine(folder, @"2023-10-04\2023-10-04 Photo");
        Check(File.ReadAllText(photos + ".CR2") == @"A\photo.CR2" && File.Exists(photos + ".RAF") &&
            File.Exists(photos + ".MTS") && File.Exists(photos + ".JpEg"), "JPEG priority and exact casing");
        Check(File.GetLastWriteTime(photos + ".RAF") == other, "Individual timestamp retained");
        string clips = Path.Combine(folder, @"2023-10-04\2023-10-04 Clip");
        Check(File.Exists(clips + ".modd") && File.Exists(clips + ".MOFF") &&
            File.Exists(clips + ".M2TS.modd") && File.Exists(clips + ".M2TS"), "M2TS group");
        Check(File.Exists(Path.Combine(folder, @"2023-10-04\2023-10-04 Trip.modd")), "MTS group");
        Check(File.Exists(Path.Combine(folder, @"2023-10-14\2023-10-14 raw.raf")) &&
            File.ReadAllText(Path.Combine(folder, @"2023-10-14\2023-10-14 Photo.CR2")) == @"B\Photo.CR2",
            "Fallback date and separation by source directory");

        var repeat = destination();
        drive.StartImport(repeat);
        Check(repeat.Imported == 0, "Group paths reconstructed from history");
        // Remove one companion only. Its replacement should reuse the main file's existing stem.
        File.Delete(photos + ".RAF");
        var missing = destination();
        drive.StartImport(missing);
        Check(missing.Imported == 1 && File.Exists(photos + ".RAF"), "Restore missing companion beside main file");

        string collisions = Directory.CreateDirectory(Path.Combine(root, "groupCollisions")).FullName;
        // Occupy only the RAW target to force the entire group to take the next free number.
        File.WriteAllText(Path.Combine(collisions, "2023-10-04 Photo.CR2"), "keep");
        var numbered = new ImportFolderDestination(collisions, false, false,
            SubfolderDistributionType.NoSubfolders, false, () => false);
        drive.StartImport(numbered);
        Check(File.Exists(Path.Combine(collisions, "2023-10-04 Photo (2).JpEg")) &&
            File.Exists(Path.Combine(collisions, "2023-10-04 Photo (2).CR2")) &&
            File.ReadAllText(Path.Combine(collisions, "2023-10-04 Photo.CR2")) == "keep",
            "A companion collision numbers the whole group");
        string source = Directory.CreateDirectory(Path.Combine(root, "parallelSource")).FullName;
        string target = Path.Combine(root, "parallelTarget");
        input = source;
        // The three source folders compete for one stem. Any worker may claim the unnumbered name.
        // Vary the path lengths so the file contents have different sizes even with identical dates.
        foreach (string sub in new[] { "one", "four", "three" })
        {
            add(sub + @"\shared.JPG", main);
            add(sub + @"\shared.RAF", other);
            add(sub + @"\shared.pp3", other);
        }
        var parallel = new GeneralDriveFileTransfer(source);
        var grouped = new ImportFolderDestination(target, true, true,
            SubfolderDistributionType.NoSubfolders, true, () => false, bCreateSavedInfo: true);
        parallel.StartImport(grouped);
        Check(grouped.Imported == 9, "Three groups from parallel sources");
        // Check that every companion and recovery file uses its group's assigned collision suffix.
        foreach (string suffix in new[] { "", " (2)", " (3)" })
        {
            string stem = Path.Combine(target, "2023-10-04 shared" + suffix);
            foreach (string ext in new[] { ".JPG", ".RAF", ".pp3" })
                Check(File.Exists(Path.Combine(target, "RestoreInfo", Path.GetFileName(stem) + ext + ".chk")),
                    "Parallel imports preserve the final ordinal and extension");
            string sub = File.ReadAllText(stem + ".JPG").Split('\\')[0];
            Check(File.ReadAllText(stem + ".RAF") == sub + @"\shared.RAF" &&
                File.ReadAllText(stem + ".pp3") == sub + @"\shared.pp3", "Matching ordinal across extensions");
        }
        var again = new ImportFolderDestination(target, true, false,
            SubfolderDistributionType.NoSubfolders, false, () => false);
        parallel.StartImport(again);
        Check(again.Imported == 0, "Numbered groups use the same paths after reload");
    }

    /// <summary>Exercises the single download and date decision for an entire phone group.</summary>
    /// <param name="strRoot">Temporary root for this scenario’s files and directories.</param>
    private static void TestPortableDates(string strRoot)
    {
        string strImage = Path.Combine(strRoot, "embedded.jpg");
        WriteExifJpeg(strImage);
        byte[] aImage = File.ReadAllBytes(strImage);
        const string c_strSource = @"Internal\DCIM\Camera";
        MediaFile oSidecar = new MediaFile(
            "IMG_1234.aae",
            1,
            new DateTime(2023, 5, 6),
            "phone",
            "companion",
            c_strSource);
        // Recreate the group on each import so a previous metadata lookup cannot supply the date.
        Func<MediaGroup> dGroup = () => MediaGroup.ForImport(new[] {
            oSidecar,
            new MediaFile(
                "IMG_1234.jpg",
                aImage.Length,
                DateTime.MinValue,
                "phone",
                "main",
                c_strSource)
        }).Single();

        string strRootFolder = Path.Combine(strRoot, "phone-exif");
        Func<ImportFolderDestination> dDestination = () => new ImportFolderDestination(
            strRootFolder,
            true,
            false,
            SubfolderDistributionType.FileDateFolder,
            false,
            () => false,
            bCreateSavedInfo: true);
        MediaGroup oGroup = dGroup();
        // Count source reads to detect a second download of a staged main file.
        int nCopies = 0;
        dDestination().ImportGroup(oGroup, (oFile, oOutput) =>
        {
            if (++nCopies == 1)
            {
                Check(oFile == oGroup.MainFile, "Download the JPEG before its companion");
                oOutput.Write(
                    aImage,
                    0,
                    aImage.Length);
            }
            else
                oOutput.WriteByte(7);
        });
        string strFolder = Path.Combine(strRootFolder, "2018-02-21");
        // The staged image and its companion must use the date found inside the image.
        string strStem = Path.Combine(strFolder, "2018-02-21 1234");
        Check(nCopies == 2 && oGroup.ProgressTracker.Percent == 100 &&
            File.ReadAllBytes(strStem + ".jpg").SequenceEqual(aImage) &&
            File.ReadAllBytes(strStem + ".aae").Single() == 7, "One EXIF date for both files");
        VerifyRecoveryFile(
            Path.Combine(strFolder, @"RestoreInfo\2018-02-21 1234.jpg.chk"),
            aImage,
            File.GetLastWriteTimeUtc(strStem + ".jpg"));
        // Reopen the history and fail immediately if either member is requested again.
        dDestination().ImportGroup(dGroup(), (oFile, oOutput) =>
        {
            throw new Exception("Repeated EXIF group downloaded again");
        });

        // An undated JPEG keeps its prefix even if its companion has a valid timestamp.
        foreach (SubfolderDistributionType eMode in Enum.GetValues(typeof(SubfolderDistributionType)))
        {
            string strTarget = Path.Combine(strRoot, "unknown-" + eMode);
            ImportFolderDestination oDest = new ImportFolderDestination(
                strTarget,
                true,
                false,
                eMode,
                false,
                () => false);
            oDest.ImportGroup(dGroup(), (oFile, oOutput) =>
            {
                byte[] aBytes = new byte[oFile.Size];
                oOutput.Write(
                    aBytes,
                    0,
                    aBytes.Length);
            });
            // An undated file keeps its source path only under the original-folder placement rule.
            string strExpected = eMode == SubfolderDistributionType.OriginalSubfolder
                ? Path.Combine(strTarget, @"DCIM\Camera") : strTarget;
            Check(File.Exists(Path.Combine(strExpected, "IMG_1234.jpg")) &&
                File.Exists(Path.Combine(strExpected, "IMG_1234.aae")) &&
                Directory.GetFiles(strTarget, "*.tmp", SearchOption.AllDirectories).Length == 0,
                "Undated group placement for " + eMode);
        }

        // A date in the name takes priority over all device metadata.
        ImportFolderDestination oDates = dDestination();
        DateTime dtmModified = new DateTime(2021, 7, 3);
        DateTime dtmAuthored = new DateTime(2016, 8, 2);
        foreach (string strName in new[] { "IMG_20140701_120000.jpg", "IMG_5555.jpg" })
        {
            MediaFile oDated = new MediaFile(
                strName,
                aImage.Length,
                dtmModified,
                "phone",
                strName,
                c_strSource,
                dtmAuthored);
            // Supply competing dates to verify the precedence of file name, embedded metadata and WPD properties.
            oDates.Import(oDated, oOutput => oOutput.Write(
                aImage,
                0,
                aImage.Length));
        }
        Check(Directory.GetFiles(Path.Combine(strRootFolder, "2014-07-01"), "*.jpg").Length == 1 &&
            File.GetLastWriteTime(Path.Combine(strRootFolder, @"2018-02-21\2018-02-21 5555.jpg")) == dtmModified,
            "Filename precedes EXIF, which precedes device dates without changing modification time");
        MediaFile oVideo = new MediaFile(
            "IMG_9876.mp4",
            1,
            DateTime.MinValue,
            "phone",
            "video");
        // Check the video fallback independently of the JPEG metadata reader.
        oDates.Import(oVideo, oOutput => oOutput.WriteByte(9));
        Check(File.Exists(Path.Combine(strRootFolder, "IMG_9876.mp4")), "Undated video keeps its name");

        bool bCancelled = false;
        string strCancelled = Path.Combine(strRoot, "cancel-image");
        ImportFolderDestination oCancelled = new ImportFolderDestination(
            strCancelled,
            false,
            false,
            SubfolderDistributionType.FileYearFolder,
            false,
            () => bCancelled);
        // Cancel while writing the staging file, before a final name has been selected.
        oCancelled.ImportGroup(dGroup(), (oFile, oOutput) =>
        {
            oOutput.WriteByte(1);
            bCancelled = true;
        });
        Check(!Directory.EnumerateFiles(strCancelled).Any(), "Discard cancelled EXIF staging file");
    }

    /// <summary>Corrupt movie metadata must not change the bytes, source identity or fallback order.</summary>
    /// <param name="strRoot">Temporary root for this scenario’s files and directories.</param>
    private static void TestMetadataFallback(string strRoot)
    {
        byte[] aData = Atom("moov", Atom("mvhd", BigEndian(1 << 24), BigEndian(long.MaxValue, 8)));
        string strFolder = Path.Combine(strRoot, "fallback");
        DateTime dtmModified = new DateTime(2020, 7, 23, 12, 0, 0);
        DateTime dtmAuthored = new DateTime(2012, 1, 21);
        ImportFolderDestination oDest = new ImportFolderDestination(
            strFolder,
            true,
            false,
            SubfolderDistributionType.FileYearFolder,
            false,
            () => false);
        // Feed the same malformed metadata through direct drive access and portable staging.
        foreach (bool bFromDrive in new[] { true, false })
        {
            string strPath = Path.Combine(strRoot, "movie.mp4");
            File.WriteAllBytes(strPath, aData);
            MediaFile oMovie = new MediaFile(
                "movie.mp4",
                aData.Length,
                dtmModified,
                bFromDrive ? "drive" : "phone",
                bFromDrive ? strPath : "objectId",
                "DCIM",
                bFromDrive ? (DateTime?)null : dtmAuthored);
            // Exercise the normal group planner so an unreadable date cannot bypass the copy fallback.
            MediaGroup oGroup = MediaGroup.ForImport(new[] { oMovie }, bFromDrive).Single();
            oDest.ImportGroup(oGroup, (oFile, oOutput) => oOutput.Write(
                aData,
                0,
                aData.Length));
            string strResult = Path.Combine(strFolder, bFromDrive
                ? @"2020\2020-07-23 movie.mp4" : @"2012\2012-01-21 movie.mp4");
            Check(File.ReadAllBytes(strResult).SequenceEqual(aData) &&
                File.GetLastWriteTime(strResult) == dtmModified, "Keep source date on metadata failure");
        }
        Check(Directory.GetFiles(strFolder, "*.tmp", SearchOption.AllDirectories).Length == 0,
            "No remaining staging files after malformed metadata");
    }

    /// <summary>Builds small metadata fixtures without needing a media encoder.</summary>
    /// <param name="aaParts">Byte sequences in their intended file order.</param>
    private static byte[] JoinBytes(params byte[][] aaParts)
    {
        return aaParts.SelectMany(aPart => aPart).ToArray();
    }

    /// <summary>Encodes a metadata tag or text field as ASCII.</summary>
    /// <param name="strText">Text to embed in the test file.</param>
    private static byte[] Ascii(string strText) => Encoding.ASCII.GetBytes(strText);

    /// <summary>Encodes a fixed-width integer most significant byte first.</summary>
    /// <param name="lNumber">Integer to encode.</param>
    /// <param name="nWidth">Number of bytes to emit.</param>
    private static byte[] BigEndian(long lNumber, int nWidth = 4)
    {
        byte[] aValue = new byte[nWidth];
        for (int i = nWidth - 1; i >= 0; --i)
        {
            aValue[i] = (byte)lNumber;
            lNumber >>= 8;
        }
        return aValue;
    }

    /// <summary>Builds an ISO media box with its size, type and payload.</summary>
    /// <param name="strTag">Four-character box type.</param>
    /// <param name="aaParts">Payload fragments in file order.</param>
    private static byte[] Atom(string strTag, params byte[][] aaParts)
    {
        byte[] aPayload = JoinBytes(aaParts);
        return JoinBytes(BigEndian(aPayload.Length + 8), Ascii(strTag), aPayload);
    }

    /// <summary>Each valid fixture also exercises truncation and the original extension of a staged file.</summary>
    /// <param name="strRoot">Temporary directory for the original and staged files.</param>
    /// <param name="strName">Original file name used to select the metadata reader.</param>
    /// <param name="aData">Complete test file contents.</param>
    /// <param name="dtmExpected">Date expected from the intact metadata.</param>
    private static void CheckMetadata(
        string strRoot,
        string strName,
        byte[] aData,
        DateTime dtmExpected)
    {
        string strFile = Path.Combine(strRoot, "probe.tmp");
        File.WriteAllBytes(strFile, aData);
        // Read the fixture with its original extension even when the staging path has a temporary name.
        DateTime? dtmActual = MediaMetadata.Read(strFile, strName);
        Check(dtmActual == dtmExpected && dtmActual.Value.Kind == dtmExpected.Kind,
            "Embedded date of " + strName + " was " + dtmActual);
        File.WriteAllBytes(strFile, aData.Take(7).ToArray());
        Check(!MediaMetadata.Read(strFile, strName).HasValue, "Truncated " + strName);
        File.Delete(strFile);
    }

    /// <summary>Tests both TIFF byte orders and containers that point to an EXIF directory.</summary>
    /// <param name="strRoot">Temporary root for this scenario’s files and directories.</param>
    private static void TestImageDates(string strRoot)
    {
        string strPath = Path.Combine(strRoot, "fixture.jpg");
        WriteExifJpeg(strPath);
        byte[] aJpeg = File.ReadAllBytes(strPath);
        byte[] aTiff = aJpeg.Skip(12).Take(64).ToArray();
        DateTime dtmExpected = new DateTime(2018, 2, 21, 1, 2, 3);
        foreach (string strExt in new[] { "tif", "tiff", "cr2", "nef", "arw", "dng" })
            CheckMetadata(strRoot, "photo." + strExt, aTiff, dtmExpected);

        // Repeat the same date with a big-endian directory to catch host byte order assumptions.
        byte[] aBig = JoinBytes(
            new byte[] { 77, 77, 0, 42, 0, 0, 0, 8, 0, 1, 0x90, 3, 0, 2 },
            BigEndian(20), BigEndian(26), BigEndian(0), Ascii("2018:02:21 01:02:03\0"));
        CheckMetadata(strRoot, "main.TIF", aBig, dtmExpected);
        byte[] aRaf = JoinBytes(
            Ascii("FUJIFILMCCD-RAW "), new byte[68], BigEndian(92), BigEndian(aJpeg.Length), aJpeg);
        CheckMetadata(strRoot, "main.raf", aRaf, dtmExpected);

        byte[] aPng = JoinBytes(
            new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 },
            BigEndian(aTiff.Length), Ascii("eXIf"), aTiff, new byte[4]);
        CheckMetadata(strRoot, "main.png", aPng, dtmExpected);
        byte[] aWebp = JoinBytes(
            Ascii("RIFF"), BigEndian(76).Reverse().ToArray(),
            Ascii("WEBPEXIF"), BigEndian(64).Reverse().ToArray(), aTiff);
        CheckMetadata(strRoot, "main.webp", aWebp, dtmExpected);

        // A self-referencing EXIF directory must terminate even when no date is present.
        Array.Copy(BigEndian(8).Reverse().ToArray(), 0, aTiff, 18, 4);
        File.WriteAllBytes(strPath, aTiff);
        Check(MediaMetadata.Read(strPath, "cycle.nef") == null, "TIFF cycle");
        aTiff[18] = 0xff;
        File.WriteAllBytes(strPath, aTiff);
        Check(MediaMetadata.Read(strPath, "bounds.dng") == null, "TIFF offset outside file");
    }

    /// <summary>HEIF item IDs, the embedded TIFF offset and Canon's nested UUID are independent.</summary>
    /// <param name="strRoot">Temporary root for this scenario’s files and directories.</param>
    private static void TestIsoImages(string strRoot)
    {
        string strPath = Path.Combine(strRoot, "container.jpg");
        WriteExifJpeg(strPath);
        byte[] aTiff = File.ReadAllBytes(strPath).Skip(12).Take(64).ToArray();
        byte[] aExif = JoinBytes(BigEndian(6), Ascii("Exif\0\0"), aTiff);
        byte[] aInfo = Atom("iinf",
            new byte[] { 0, 0, 0, 0, 0, 1 },
            Atom("infe", new byte[] { 2, 0, 0, 0, 0, 7, 0, 0 }, Ascii("Exif\0")));
        // Describe the EXIF extent separately from the item that identifies its type.
        byte[] aLocation = Atom("iloc",
            new byte[] { 0, 0, 0, 0, 0x44, 0, 0, 1, 0, 7, 0, 0, 0, 1 },
            BigEndian(8), BigEndian(aExif.Length));
        DateTime dtmExpected = new DateTime(2018, 2, 21, 1, 2, 3);
        byte[] aHeic = JoinBytes(
            Atom("mdat", aExif), Atom("meta", BigEndian(0), aLocation, aInfo));
        CheckMetadata(strRoot, "photo.HEIC", aHeic, dtmExpected);

        byte[] aRelative = Atom("iloc",
            new byte[] { 1, 0, 0, 0, 0x44, 0, 0, 1, 0, 7, 0, 1, 0, 0, 0, 1 },
            BigEndian(0), BigEndian(aExif.Length));
        // Exercise a HEIF item whose offsets are relative to the embedded data box.
        byte[] aHeif = Atom("meta", BigEndian(0), aInfo, aRelative, Atom("idat", aExif));
        CheckMetadata(strRoot, "photo.heif", aHeif, dtmExpected);
        byte[] aCanon = Atom("moov", Atom("uuid",
            new byte[] { 0x85, 0xc0, 0xb6, 0x87, 0x82, 0x0f, 0x11, 0xe0,
                0x81, 0x11, 0xf4, 0xce, 0x46, 0x2b, 0x6a, 0x48 },
            Atom("CMT2", aTiff)));
        CheckMetadata(strRoot, "photo.cr3", aCanon, dtmExpected);

        // Download one phone image, then place the entire group using its EXIF date.
        string strFolder = Path.Combine(strRoot, "phone-heic");
        DateTime dtmModified = new DateTime(2024, 3, 1);
        MediaFile[] aFiles = {
            new MediaFile("IMG_3456.heic", -1, dtmModified, "phone", "image"),
            new MediaFile("IMG_3456.mov", 1, dtmModified, "phone", "video")
        };
        for (int i = 0; i < 2; ++i)
        {
            ImportFolderDestination oDest = new ImportFolderDestination(
                strFolder, true, false, SubfolderDistributionType.FileYearMonthFolder, false, () => false);
            int nReads = 0;
            // Rebuild the input objects so only the saved history can recover the earlier capture date.
            MediaFile[] aFresh = aFiles.Select(oFile => new MediaFile(
                oFile.FileName, oFile.Size, dtmModified, "phone", oFile.Location)).ToArray();
            oDest.ImportGroup(MediaGroup.ForImport(aFresh).Single(), (oFile, oOutput) =>
            {
                ++nReads;
                if (oFile.Location.Equals("image"))
                    oOutput.Write(aHeic, 0, aHeic.Length);
                else
                    oOutput.WriteByte(9);
            });
            Check(nReads == (i == 0 ? 2 : 0), "No repeated download after EXIF lookup");
        }
        string strStem = Path.Combine(strFolder, @"2018-02\2018-02-21 3456");
        Check(File.Exists(strStem + ".heic") && File.Exists(strStem + ".mov") &&
            File.GetLastWriteTime(strStem + ".heic") == dtmModified, "HEIC group placement and timestamp");
    }

    /// <summary>Exercises creation time precedence, both QuickTime widths and indexed Apple metadata.</summary>
    /// <param name="strRoot">Temporary root for this scenario’s files and directories.</param>
    private static void TestMovieDates(string strRoot)
    {
        DateTime dtmUtc = new DateTime(2019, 6, 2, 20, 1, 2, DateTimeKind.Utc);
        long lSeconds = (long)(dtmUtc - new DateTime(1904, 1, 1)).TotalSeconds;
        byte[] aMovie = Atom("moov", Atom("mvhd", BigEndian(0), BigEndian(lSeconds)));
        CheckMetadata(strRoot, "film.mp4", aMovie, dtmUtc);
        byte[] aTrack = Atom("moov", Atom("trak", Atom("mdia",
            Atom("mdhd", BigEndian(1 << 24), BigEndian(lSeconds, 8)))));
        CheckMetadata(strRoot, "film.m4v", aTrack, dtmUtc);
        CheckMetadata(strRoot, "film.3gp", aTrack, dtmUtc);

        // Use a keyed Apple creation date to test precedence over container header times.
        byte[] aKeys = Atom("keys", BigEndian(0), BigEndian(1),
            Atom("mdta", Ascii("com.apple.quicktime.creationdate")));
        byte[] aList = Atom("ilst", Atom("\0\0\0\u0001",
            Atom("data", new byte[8], Ascii("2017-02-11T00:02:03+0500"))));
        byte[] aMov = Atom("moov", Atom("mvhd", BigEndian(0), BigEndian(lSeconds)),
            Atom("meta", aList, aKeys));
        CheckMetadata(strRoot, "film.mov", aMov, new DateTime(2017, 2, 11, 0, 2, 3));

        // Skip a payload larger than the reader's total I/O budget without loading it.
        string strPath = Path.Combine(strRoot, "large.mp4");
        const int c_nSize = 5 * 1024 * 1024;
        using (FileStream oFile = File.Create(strPath))
        {
            byte[] aHeader = JoinBytes(BigEndian(1), Ascii("mdat"), BigEndian(c_nSize, 8));
            oFile.Write(aHeader, 0, aHeader.Length);
            oFile.Position = c_nSize;
            oFile.Write(aMovie, 0, aMovie.Length);
        }
        Check(MediaMetadata.Read(strPath, strPath) == dtmUtc, "Skip extended-length media payload");
        File.WriteAllBytes(strPath, JoinBytes(BigEndian(1), Ascii("moov"), BigEndian(long.MaxValue, 8)));
        Check(!MediaMetadata.Read(strPath, strPath).HasValue, "Oversized container");
        File.WriteAllBytes(strPath, Atom("moov", Atom("mvhd", new byte[8])));
        Check(!MediaMetadata.Read(strPath, strPath).HasValue, "Zero movie time is unknown");
    }

    /// <summary>Test RIFF, EBML and AVCHD packed dates across a packet boundary.</summary>
    /// <param name="strRoot">Temporary root for this scenario’s files and directories.</param>
    private static void TestVideoDates(string strRoot)
    {
        byte[] aAvi = JoinBytes(
            Ascii("RIFF"), new byte[] { 48, 0, 0, 0 }, Ascii("AVI LIST"),
            new byte[] { 36, 0, 0, 0 }, Ascii("hdrlIDIT"),
            new byte[] { 24, 0, 0, 0 }, Ascii("Wed Feb 21 01:02:03 2018"));
        CheckMetadata(strRoot, "film.avi", aAvi, new DateTime(2018, 2, 21, 1, 2, 3));
        byte[] aEbml = JoinBytes(
            new byte[] { 0x1a, 0x45, 0xdf, 0xa3, 0x80, 0x18, 0x53, 0x80, 0x67, 0xff,
                0x15, 0x49, 0xa9, 0x66, 0x8b, 0x44, 0x61, 0x88 },
            BigEndian(-1000000000L, 8));
        // A date before the Matroska epoch requires a signed displacement.
        DateTime dtmUtc = new DateTime(2000, 12, 31, 23, 59, 59, DateTimeKind.Utc);
        CheckMetadata(strRoot, "film.mkv", aEbml, dtmUtc);
        CheckMetadata(strRoot, "film.webm", aEbml, dtmUtc);

        byte[] aFirst = new byte[188];
        byte[] aNext = new byte[188];
        byte[] aHeader = { 0x47, 0x41, 0x11, 0x10, 0, 0, 1, 0xe0, 0, 0, 0x80, 0, 0 };
        aHeader.CopyTo(aFirst, 0);
        new byte[] { 0x47, 0x01, 0x11, 0x11 }.CopyTo(aNext, 0);
        byte[] aData = {
            0, 0, 1, 6, 5, 31, 0x17, 0xee, 0x8c, 0x60, 0xf8, 0x4d, 0x11, 0xd9, 0x8c, 0xd6,
            0x08, 0, 0x20, 0x0c, 0x9a, 0x66, 77, 68, 80, 77, 2,
            0x18, 2, 0x20, 0x12, 0x03, 0x19, 0x25, 0x17, 0x36, 0x12, 0x80
        };
        // Split the recording data across two packets and leave the second packet header intact.
        Array.Copy(aData, 0, aFirst, 158, 30);
        Array.Copy(aData, 30, aNext, 4, aData.Length - 30);
        DateTime dtmExpected = new DateTime(2012, 3, 25, 17, 36, 12);
        CheckMetadata(strRoot, "cam.mts", JoinBytes(aFirst, aNext), dtmExpected);
        CheckMetadata(strRoot, "cam.m2ts", JoinBytes(new byte[4], aFirst, new byte[4], aNext), dtmExpected);
    }

    /// <summary>Builds a JPEG with a known capture date independent of the file timestamp.</summary>
    /// <param name="path">Destination of the synthetic JPEG fixture.</param>
    private static void WriteExifJpeg(string path)
    {
        // Minimal EXIF APP1 with an ExifIFD pointer and DateTimeOriginal.
        using (var jpeg = new MemoryStream())
        using (var bitmap = new System.Drawing.Bitmap(2, 2))
        using (var output = new BinaryWriter(File.Create(path)))
        {
            bitmap.Save(jpeg, System.Drawing.Imaging.ImageFormat.Jpeg);
            output.Write(new byte[] { 0xff, 0xd8, 0xff, 0xe1, 0, 72 });
            output.Write(Encoding.ASCII.GetBytes("Exif\0\0II"));
            output.Write((ushort)42);
            output.Write(8);
            output.Write((ushort)1);
            // The first TIFF directory points to a separate EXIF directory containing DateTimeOriginal.
            output.Write((ushort)0x8769);
            output.Write((ushort)4);
            output.Write(1);
            output.Write(26);
            output.Write(0);
            output.Write((ushort)1);
            output.Write((ushort)0x9003);
            output.Write((ushort)2);
            output.Write(20);
            output.Write(44);
            output.Write(0);
            output.Write(Encoding.ASCII.GetBytes("2018:02:21 01:02:03\0"));
            output.Write(jpeg.ToArray(), 2, (int)jpeg.Length - 2);
        }
    }

    /// <summary>Exercises filename dates, EXIF fallback and placement of grouped media.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestNaming(string root)
    {
        string input = Directory.CreateDirectory(Path.Combine(root, "namingSource")).FullName;
        string folder = Path.Combine(root, "namingTarget");
        string jpeg = Path.Combine(input, "DSCF1234.jpg");
        WriteExifJpeg(jpeg);
        File.Copy(jpeg, Path.Combine(input, "Screenshot20010101_124951.jpg"));
        File.WriteAllText(Path.Combine(input, "DSCF1234.RAF"), "raw");
        var modified = new DateTime(2026, 12, 14, 11, 0, 0, DateTimeKind.Local).AddTicks(1234567);
        foreach (string file in Directory.GetFiles(input)) File.SetLastWriteTime(file, modified);

        var drive = new GeneralDriveFileTransfer(input);
        Func<ImportFolderDestination> destination = () => new ImportFolderDestination(folder, true,
            false, SubfolderDistributionType.FileDateFolder, false, () => false, bCreateSavedInfo: true);
        var first = destination();
        drive.StartImport(first);
        // The date in the JPEG determines both target names even when the RAW file has a different extension.
        string stem = Path.Combine(folder, @"2018-02-21\2018-02-21 1234");
        Check(File.Exists(stem + ".jpg") && File.Exists(stem + ".RAF"), "EXIF group date and prefix");
        Check(File.Exists(Path.Combine(folder, @"2001-01-01\2001-01-01 Screenshot124951.jpg")),
            "Name takes precedence over EXIF");
        Check(File.GetLastWriteTime(stem + ".jpg") == modified, "Original file timestamp retained");
        var second = destination();
        drive.StartImport(second);
        Check(second.Imported == 0, "Recognize EXIF targets after reload");

        // Use separate destinations so the yearly and monthly layouts each start with an empty history.
        Action<SubfolderDistributionType, string, string> checkFolders = (placement, exifFolder, nameFolder) =>
        {
            string target = Path.Combine(root, placement.ToString());
            var import = new ImportFolderDestination(target, true, false, placement, false, () => false);
            drive.StartImport(import);
            string groupStem = Path.Combine(target, exifFolder, "2018-02-21 1234");
            Check(File.Exists(groupStem + ".jpg") && File.Exists(groupStem + ".RAF") &&
                File.Exists(Path.Combine(target, nameFolder, "2001-01-01 Screenshot124951.jpg")),
                "Photo folders from EXIF and file name for " + placement);
            var repeat = new ImportFolderDestination(target, true, false, placement, false, () => false);
            drive.StartImport(repeat);
            Check(repeat.Imported == 0, "Recognize existing files for " + placement);
        };
        checkFolders(SubfolderDistributionType.FileYearMonthFolder, "2018-02", "2001-01");
        checkFolders(SubfolderDistributionType.FileYearFolder, "2018", "2001");
        File.Delete(stem + ".RAF");
        string chk = Path.Combine(Path.GetDirectoryName(stem), "RestoreInfo", Path.GetFileName(stem) + ".RAF.chk");
        string marker = Path.ChangeExtension(chk, ".chked");
        File.SetAttributes(marker, FileAttributes.Normal);
        File.WriteAllText(marker, "obsolete");
        File.SetLastWriteTimeUtc(marker, modified.ToUniversalTime().AddDays(-1));
        DateTime started = DateTime.UtcNow;
        // Simulate an older recovery file that lacks both required attributes.
        File.SetAttributes(chk, FileAttributes.Normal);
        File.WriteAllText(chk, "obsolete");
        File.SetLastWriteTimeUtc(chk, modified.ToUniversalTime().AddDays(-1));
        var third = destination();
        drive.StartImport(third);
        Check(third.Imported == 1 && File.Exists(stem + ".RAF"), "Recreate sidecar in EXIF folder");
        var attributes = FileAttributes.Hidden | FileAttributes.System;
        VerifyRecoveryFile(
            chk,
            File.ReadAllBytes(stem + ".RAF"),
            File.GetLastWriteTimeUtc(stem + ".RAF"));
        Check(File.GetLastWriteTimeUtc(chk) == File.GetLastWriteTimeUtc(stem + ".RAF"), "Replaced .chk timestamp");
        Check((File.GetAttributes(chk) & attributes) == attributes, "Replaced .chk is hidden and system");
        Check(new FileInfo(marker).Length == 0 && (File.GetAttributes(marker) & attributes) == attributes &&
            File.GetLastWriteTimeUtc(marker) >= started && File.GetLastWriteTimeUtc(marker) <= DateTime.UtcNow,
            "Reimport replaces the old marker with an empty hidden system file");

        var planner = new ImportPlanner(folder, SubfolderDistributionType.FileDateFolder, false,
            false, false, new MediaFile[0]);
        // Even a WPD ID resembling a readable local file must never supply EXIF.
        Action<string, string> checkName = (name, expected) =>
        {
            var source = new MediaFile(name, 1, modified, "phone", jpeg);
            var group = MediaGroup.GroupFiles(new[] { source }).Single();
            Check(planner.TargetStem(group) == Path.Combine(folder, expected), "Name mapping: " + name);
        };
        checkName("Coolpix_2001-01-01_12-49-51.jpg", @"2001-01-01\2001-01-01 12-49-51 Coolpix");
        checkName("20010101124951 (2).mts", @"2001-01-01\2001-01-01 124951 (2)");
        checkName("2001-01-01 124951.jpg", @"2001-01-01\2001-01-01 124951");
        checkName("2024-02-29_123456.mp4", @"2024-02-29\2024-02-29_123456");
        checkName("IMG_20230229_123456.jpg", @"2026-12-14\2026-12-14 20230229_123456");
        foreach (var prefix in new[] { "DSC ", "DSCF", "DSC", "_DSF", "DSF", "IMG_", "_MG_" })
            checkName(prefix + "0007.jpg", @"2026-12-14\2026-12-14 0007");
    }

    /// <summary>Exercises history serialization and invalid input using isolated XML fixtures.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestImportHistory(string root)
    {
        string folder = Directory.CreateDirectory(Path.Combine(root, "history")).FullName;
        string path = Path.Combine(folder, ImportHistory.FileName);
        Check(!ImportHistory.Load(folder).Files.Any() && !File.Exists(path), "Empty destination");
        DateTime utc = new DateTime(2024, 2, 29, 1, 2, 3, 45, DateTimeKind.Utc);
        // Include sub-millisecond ticks to test the precision limit of the UTC history format.
        DateTime date = utc.ToLocalTime().AddTicks(123);
        var history = ImportHistory.Load(folder);
        history.Add(new MediaFile("älter.jpg", 5000000000L, utc, "phone&1", null, "DCIM"));
        history.Add(new MediaFile("neu.mp4", -1, date, "phone&1", @"Bilder\Übersee\neu.mp4", "DCIM"));
        history.Add(new MediaFile("root.jpg", 0, date.ToUniversalTime(), "phone2", "root.jpg"));
        history.Save();
        Check((File.GetAttributes(path) & (FileAttributes.Hidden | FileAttributes.System)) == FileAttributes.Hidden,
            "Import history must be hidden without the system attribute");
        byte[] bytes = File.ReadAllBytes(path);
        string text = new UTF8Encoding(false, true).GetString(bytes);
        Check(text.StartsWith("<i>") && !text.Contains("Übersee") && !text.Contains(" l=\""), "UTF-8 without BOM");
// Debug output may add line breaks but both builds must preserve the same XML records.
#if DEBUG
        Check(text.Contains("\n"), "Readable Debug history");
#else
        Check(!text.Contains("\n") && !text.Contains("\r"), "Compact Release history");
#endif
        var xml = XElement.Parse(text);
        Check(xml.Elements("f").All(f => (string)f.Attribute("t") == "20240229010203045"),
            "Invariant UTC timestamp with leading zeros");
        Check(xml.Elements("d").Count() == 2 && xml.Elements("p").Count() == 2 &&
            xml.Elements("f").Count() == 3 && (int)xml.Element("f").Attribute("p") == 0 &&
            xml.Element("p").Value == "DCIM" && (int)xml.Elements("f").ElementAt(1).Attribute("p") == 0, "Shared references");
        // Check that reading the records preserves the serialized document byte for byte.
        var loaded = ImportHistory.Load(folder).Files.ToArray();
        Check(File.ReadAllBytes(path).SequenceEqual(bytes), "Loading preserves the original UTF-8 bytes");
        Check(loaded.Length == 3 && loaded[0].FileName == "älter.jpg" &&
            loaded[0].Location == null && loaded[0].SourceDeviceId == "phone&1" &&
            loaded[0].Size == 5000000000L && loaded[0].LastWriteTime == utc && loaded[0].LastWriteTime.Kind == DateTimeKind.Utc &&
            loaded[1].Size == -1 && loaded[1].Location == null &&
            loaded[2].Location == null && loaded[2].SourceDirectory == "" && loaded[2].LastWriteTime.Kind == DateTimeKind.Utc,
            "All MediaFile fields round trip");
        var cached = ImportHistory.Load(folder);
        // FileMode.Create cannot overwrite hidden files when preparing invalid test data.
        File.SetAttributes(path, FileAttributes.Normal);
        // Reject alternative timestamp formats even when a general date parser would accept them.
        foreach (string invalid in new[] { "639329472000000000", "2024-02-29T01:02:03.045Z", "20240229010203" })
        {
            var document = new XElement(xml);
            document.Element("f").SetAttributeValue("t", invalid);
            document.Save(path);
            byte[] original = File.ReadAllBytes(path);
            try { ImportHistory.Load(folder); throw new Exception("Invalid timestamp accepted: " + invalid); }
            catch (FormatException) { }
            Check(original.SequenceEqual(File.ReadAllBytes(path)), "Invalid timestamp preserved");
        }
        // Binary appends require UTF-8. Reject incompatible input without rewriting it.
        File.WriteAllText(path, text, Encoding.Unicode);
        byte[] aOriginal = File.ReadAllBytes(path);
        try { ImportHistory.Load(folder); throw new Exception("Non-UTF-8 history accepted"); }
        catch (InvalidDataException) { }
        Check(aOriginal.SequenceEqual(File.ReadAllBytes(path)), "Incompatible input preserved");

        // Simulate another process replacing the history after the form has cached it.
        File.WriteAllBytes(path, bytes);
        File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddMinutes(-2));
        Check(!cached.IsCurrent(folder), "Detect history changes before import");
        var refreshed = new ImportFolderDestination(folder, true, true, SubfolderDistributionType.NoSubfolders,
            false, () => false, cached);
        var source = new MediaFile(loaded[1].FileName, loaded[1].Size, date, loaded[1].SourceDeviceId, "", "DCIM");
        refreshed.Import(source, output => { throw new Exception("History record ignored"); });
        Check(File.ReadAllBytes(path).SequenceEqual(bytes), "Refreshing the history preserves its bytes");
        // Replace the valid document with a truncated element to exercise the load error path.
        File.WriteAllText(path, "<i><f", Encoding.UTF8);
        byte[] truncated = File.ReadAllBytes(path);
        try { ImportHistory.Load(folder); throw new Exception("Truncated XML accepted"); }
        catch (System.Xml.XmlException) { }
        Check(truncated.SequenceEqual(File.ReadAllBytes(path)), "Truncated history preserved");
        File.WriteAllBytes(path, bytes);
        history = ImportHistory.Load(folder);
        bytes = File.ReadAllBytes(path);
        // An invalid XML character must fail before any bytes of the previous history are lost.
        history.Add(new MediaFile("bad\u0001.jpg", 1, date, "bad", "file.jpg"));
        try { history.Save(); throw new Exception("Invalid XML character accepted"); }
        catch (System.Xml.XmlException) { }
        Check(bytes.SequenceEqual(File.ReadAllBytes(path)), "Failed write preserves original");
        File.WriteAllText(path, text.Replace("d=\"0\"", "d=\"9\""), Encoding.UTF8);
        bytes = File.ReadAllBytes(path);
        try { ImportHistory.Load(folder); throw new Exception("Invalid device index accepted"); }
        catch (InvalidDataException) { }
        Check(bytes.SequenceEqual(File.ReadAllBytes(path)) && Directory.GetFiles(folder, "*.tmp").Length == 0,
            "Invalid history untouched and temporary files removed");
    }

    /// <summary>Distinguishes Windows storage aliases from independent portable device interfaces.</summary>
    private static void TestStorageInterfaces()
    {
        const string prefix = @"\\?\SWD#WPDBUSENUM#";
        const string suffix = "#{6ac27878-a6fa-4155-ba85-f98f491d4f33}";
        foreach (string instance in new[] {
            "_??_USBSTOR#Disk&Ven_Example&Prod_Stick#123#{53f56307-b6bf-11d0-94f2-00a0c91efb8b}",
            "_??_STORAGE#Volume#disk", "_??_scsi#disk&Ven_USB",
            "{12345678-1234-1234-1234-123456789abc}#0000000000100000" })
            Check(PortableDeviceManager.IsStorageInterface(prefix + instance + suffix), "WPD drive alias");
        Check(!PortableDeviceManager.IsStorageInterface(@"\\?\USB#VID_1234&PID_5678#123" + suffix) &&
            !PortableDeviceManager.IsStorageInterface(prefix + "Camera" + suffix), "Retain portable interfaces");
    }

    /// <summary>Compares the leading icon area in both text directions without displaying a form.</summary>
    private static void TestDeviceItems()
    {
        var phone = new ComboBoxItem("Phone", "id", DeviceKind.Portable);
        var drive = new ComboBoxItem("USB", @"E:\", DeviceKind.ExternalDrive);
        Check(phone.ToString() == phone.m_strName && drive.ToString() == drive.m_strName, "Device labels without suffixes");
        using (DeviceItemRenderer oRenderer = new DeviceItemRenderer())
        using (var image = new System.Drawing.Bitmap(240, 32))
        using (var graphics = System.Drawing.Graphics.FromImage(image))
        {
            var args = new System.Windows.Forms.DrawItemEventArgs(graphics, System.Drawing.SystemFonts.MessageBoxFont,
                new System.Drawing.Rectangle(0, 0, image.Width, image.Height), 0, System.Windows.Forms.DrawItemState.None,
                System.Drawing.Color.Black, System.Drawing.Color.White);
            // Render both reading directions into a bitmap so icon placement can be checked without a window.
            Func<ComboBoxItem, bool, int[]> icon = (item, rtl) =>
            {
                graphics.Clear(System.Drawing.Color.White);
                oRenderer.DrawContent(
                    args,
                    item,
                    rtl);
                // Sample the leading square of the item so text pixels do not affect the icon comparison.
                int start = rtl ? image.Width - image.Height : 0;
                return Enumerable.Range(0, 32 * 32).Select(i => image.GetPixel(start + i % 32, i / 32).ToArgb()).ToArray();
            };
            var left = icon(phone, false);
            var right = icon(drive, true);
            Check(left.Distinct().Count() > 1 && right.Distinct().Count() > 1 && !left.SequenceEqual(right),
                "Distinct icons for portable devices and external drives");
            Check(left.SequenceEqual(icon(phone, true)) && right.SequenceEqual(icon(drive, false)),
                "Device icons move to the leading edge for RTL");
        }
    }

    /// <summary>Checks all persisted folder rules and rejects unknown placement names.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestFolderSettings(string root)
    {
        string folder = Directory.CreateDirectory(Path.Combine(root, "folderSettings")).FullName;
        string path = Path.Combine(folder, "ImportPhotosAndVideosFolderSettings.xml");
        Check(ImportFolderSettings.Load(folder) == null && !File.Exists(path), "No settings created by selection");
        foreach (SubfolderDistributionType placement in Enum.GetValues(typeof(SubfolderDistributionType)))
        {
            ImportFolderSettings.Save(folder, placement);
            Check((File.GetAttributes(path) & (FileAttributes.Hidden | FileAttributes.System)) == FileAttributes.Hidden,
                "Folder settings must be hidden without the system attribute");
            Check(XElement.Load(path).Elements().Single().Value == placement.ToString() &&
                ImportFolderSettings.Load(folder) == placement, "Save and reload " + placement);
        }
        Check(Directory.GetFiles(folder).Length == 1, "Replace settings without leftover temp files");
        // Remove the hidden flag so the test can overwrite the file with an invalid placement rule.
        File.SetAttributes(path, FileAttributes.Normal);
        File.WriteAllText(path, "<ImportPhotosAndVideosFolderSettings><SubfolderDistribution>Unknown</SubfolderDistribution></ImportPhotosAndVideosFolderSettings>");
        try { ImportFolderSettings.Load(folder); throw new Exception("Invalid placement accepted"); }
        catch (InvalidDataException) { }
    }

    /// <summary>Simulates removable volumes changing drive letters across launches.</summary>
    /// <param name="root">Temporary root for this scenario’s files and directories.</param>
    private static void TestSavedDestination(string root)
    {
        var settings = new ImportPhotosAndVideos.Properties.Settings();
        settings.DestinationFolder = "";
        int saves = 0;
        // Exercise the settings API without changing the test runner's user.config.
        settings.SettingsSaving += (sender, args) => { saves++; args.Cancel = true; };
        var local = new SavedDestination(settings, SavedDestination.GetVolumeName);
        string pictures = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
        Check(local.Resolve(bUsePicturesIfUnset: true) == (pictures.Length == 0 ? null : pictures),
            "Use the personal Pictures folder on first startup");
        Check(local.Resolve() == null && saves == 0 && settings.DestinationFolder == "",
            "Periodic scans never reapply or save the startup default");
        local.Save(root);
        Check(saves == 1, "Save via user settings");
        Check(new SavedDestination(settings, SavedDestination.GetVolumeName).Resolve(bUsePicturesIfUnset: true) == root,
            "Restore an existing folder on the local Windows volume");

        // Simulate a drive letter change without requiring a second physical volume.
        string mounted = @"E:\";
        Func<string, string> volume = drive => drive == mounted ? @"\\?\Volume{photos}\" : @"\\?\Volume{other}\";
        var external = new SavedDestination(settings, volume);
        external.Save(@"E:\Fotos\Sommer 2026");
        string saved = settings.DestinationFolder;
        string[] drives = { @"E:\", @"F:\" };
        mounted = null;
        Check(external.Resolve(bUsePicturesIfUnset: true) == null, "Keep disconnected destination instead of Pictures");
        Check(external.Resolve(saved, drives, path => true) == null, "Old letter reused by another drive");
        mounted = @"F:\";
        Check(external.Resolve(saved, drives, path => true) == @"F:\Fotos\Sommer 2026", "New letter");
        var first = new ComboBoxItem("USB", drives[0], DeviceKind.ExternalDrive);
        // Use the same scanned devices while switching destinations to verify that filtering is reversible.
        var second = new ComboBoxItem("Photos", drives[1], DeviceKind.ExternalDrive);
        var phone = new ComboBoxItem("Phone", "wpd", DeviceKind.Portable);
        var devices = new List<ComboBoxItem> { first, second, phone };
        string restored = external.Resolve(saved, drives, path => true);
        Check(ComboBoxItem.SourcesFor(devices, restored).SequenceEqual(new[] { first, phone }),
            "Exclude the restored destination at its current drive letter");
        Check(ComboBoxItem.SourcesFor(devices, @"e:\New").SequenceEqual(new[] { second, phone }),
            "Changing destination makes the previous drive available immediately");
        Check(ComboBoxItem.SourcesFor(devices, @"C:\Photos").SequenceEqual(devices) &&
            ComboBoxItem.SourcesFor(devices, "").Count == 3, "All sources available on unrelated or empty destination");
        Check(ComboBoxItem.SourcesFor(new List<ComboBoxItem> { first }, drives[0]).Count == 0,
            "Destination drive cannot be the only source");
        Check(external.Resolve(saved, drives, path => false) == null, "Missing subfolder");
        // Test a destination at the volume root, where the stored relative path is empty.
        external.Save(mounted);
        mounted = @"E:\";
        Check(external.Resolve(settings.DestinationFolder, drives, path => true) == mounted, "Volume root");
        Check(saves == 3, "Save each selected destination once");
    }

    /// <summary>Creates a destination using the test output folder and cancellation flag.</summary>
    private ImportFolderDestination Destination()
    {
        return new ImportFolderDestination(FolderPath, true, true, SubfolderDistributionType.NoSubfolders,
            true, () => CancellationPending);
    }

    /// <summary>Runs drive transfers and exercises portable stream handling through COM test objects.</summary>
    /// <param name="root">Temporary source root containing the drive fixtures and test destination.</param>
    private void Run(string root)
    {
        FolderPath = Path.Combine(root, "import");
        var drive = new GeneralDriveFileTransfer(root);
        Check(drive.Connect(), "Connect");
        // Assign unique contents to the same filename in six folders to detect accidental overwrites.
        for (int i = 1; i <= 6; i++)
        {
            string sub = Directory.CreateDirectory(Path.Combine(root, i.ToString())).FullName;
            byte[] data = new byte[131075 + i];
            new Random(i).NextBytes(data);
            File.WriteAllBytes(Path.Combine(sub, "same.jpg"), data);
            File.SetLastWriteTime(Path.Combine(sub, "same.jpg"), new DateTime(2026, 12, 15, 11, 0, 0));
        }
        File.WriteAllText(Path.Combine(root, "skip.txt"), "ignore");
        drive.StartImport(this);
        Check(scanning == null && scanned.Count == 7 && scanned[0] == root &&
            Enumerable.Range(1, 6).All(i => scanned.Contains(Path.Combine(root, i.ToString()))),
            "Scan progress for the root and every source folder");
        var firstScan = scanned.ToArray();
        // Discard observations from the first run to detect stale traversal state on the second.
        scanned.Clear();
        drive.StartImport(this);
        Check(scanned.Count == firstScan.Length && firstScan.All(scanned.Contains),
            "Each drive directory is scanned once again on a new import");
        var dest = Destination();
        drive.StartImport(dest);
        Check(dest.Imported == 6, "Name collisions or filter");
        var copies = ImportHistory.Load(FolderPath).Files.ToArray();
        Check(copies.Length == 6 && copies.Select(f => f.SourceDirectory).Distinct().Count() == 6,
            "Parallel imports preserve all source folders");
        int ordinal = 0;
        // Match each target to its recorded source because parallel workers can finish in any order.
        foreach (MediaFile item in copies)
        {
            string original = Path.Combine(Path.GetPathRoot(root), item.SourceDirectory, item.FileName);
            ordinal++;
            string target = "2026-12-15 same" + (ordinal == 1 ? "" : " (" + ordinal + ")") + ".jpg";
            Check(File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(Path.Combine(FolderPath, target))),
                "Parallel import preserves the bytes of each matching source");
        }
        Check(File.Exists(Path.Combine(FolderPath, "2026-12-15 same (6).jpg")), "Sixth numbered copy");
        // Start with a fresh destination before testing incomplete and cancelled transfers.
        dest = Destination();
        drive.StartImport(dest);
        Check(dest.Imported == 0, "History or destination recursion");
        var file = new MediaFile("test.mp4", 13, DateTime.Today, "device", "object-id");
        try
        {
            dest.Import(file, stream => stream.WriteByte(1));
            throw new Exception("Accepted partial transfer");
        }
        catch (IOException) { }
        dest.Import(file, stream => { stream.WriteByte(2); CancellationPending = true; });
        Check(Directory.GetFiles(FolderPath).Length == 7, "Temporary file leaked");
        CancellationPending = false;
        // Use an in-memory WPD property bag to test a size above 4 GiB without allocating a large file.
        Wpd.IPortableDeviceValues values = (Wpd.IPortableDeviceValues)new Wpd.PortableDeviceValuesClass();
        try
        {
            var key = new Wpd._tagpropertykey {
                fmtid = new Guid("EF6B490D-5CD8-437A-AFFC-DA8B60EE4A3C"), pid = 12 };
            values.SetStringValue(ref key, "camera.MOV");
            key.pid = 11;
            values.SetUnsignedLargeIntegerValue(ref key, 4294967297);
            PortableDeviceFileTransfer oPhone = new PortableDeviceFileTransfer("device");
            // A missing timestamp must never become today's date during metadata extraction.
            MediaFile oUndated = oPhone.ReadMetadata(values, "object", "phone");
            Check(oUndated.LastWriteTime == DateTime.MinValue && !oUndated.ContentDate.HasValue,
                "Missing WPD dates remain unknown");
            var modified = new ImportPhotosAndVideos.PortableDevice._tagpropertykey(key.fmtid, 19);
            var date = new ImportPhotosAndVideos.PortableDevice.PROPVARIANT {
                vt = (short)VarEnum.VT_DATE, date = new DateTime(2020, 3, 5).ToOADate() };
            values.SetValue(ref modified, ref date);
            var media = new PortableDeviceFileTransfer("device").ReadMetadata(
                values,
                "object",
                "phone",
                @"Storage\DCIM\Camera");
            Check(media.FileName == "camera.MOV" && media.Size == 4294967297 &&
                media.SourceDirectory == @"Storage\DCIM\Camera" && media.Location == "object" &&
                media.LastWriteTime == new DateTime(2020, 3, 5), "WPD property values");
            // Set creation and authoring dates in turn while preserving the original modification time.
            foreach (int nId in new[] { 18, 20 })
            {
                DateTime dtmExpected = new DateTime(1980 + nId, 4, 6);
                modified = new ImportPhotosAndVideos.PortableDevice._tagpropertykey(key.fmtid, nId);
                date.date = dtmExpected.ToOADate();
                values.SetValue(ref modified, ref date);
                MediaFile oDated = oPhone.ReadMetadata(values, "object", "phone");
                Check(oDated.ContentDate == dtmExpected && oDated.LastWriteTime == media.LastWriteTime,
                    "Prefer authored over created over modified while retaining the source timestamp");
            }
        }
        finally { Marshal.ReleaseComObject(values); }
        // Use an in-memory COM stream so the copy loop can be tested without physical hardware.
        IStream input;
        CreateStreamOnHGlobal(IntPtr.Zero, true, out input);
        try
        {
            // Thirteen bytes in five-byte reads force a short final COM read before EOF.
            byte[] data = Enumerable.Range(1, 13).Select(i => (byte)i).ToArray();
            input.Write(data, data.Length, IntPtr.Zero);
            input.Seek(0, 0, IntPtr.Zero);
            dest.Import(file, stream => PortableDeviceFileTransfer.CopyStream(input, stream, new byte[5], 5, dest));
            Check(File.ReadAllBytes(Directory.GetFiles(FolderPath, "*.mp4").Single()).SequenceEqual(data),
                "Short final COM read");
        }
        finally { Marshal.ReleaseComObject(input); }
    }
}

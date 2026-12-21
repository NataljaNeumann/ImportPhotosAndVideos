using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// This class does transfer from usual drives
    /// </summary>
    //*******************************************************************************************************
    public class GeneralDriveFileTransfer : IDeviceFileTransfer
    {
        //===================================================================================================
        /// <summary>
        /// The Id of the device
        /// </summary>
        private readonly string m_strDeviceId;

        //===================================================================================================
        /// <summary>
        /// The name of the device
        /// </summary>
        public string DeviceName 
        { 
            get; 
            private set; 
        }


        //===================================================================================================
        /// <summary>
        /// Constructs a new gereral drive file transfer object
        /// </summary>
        /// <param name="strDeviceName">The name of device (e.g. c:\)</param>
        //===================================================================================================
        public GeneralDriveFileTransfer(
            string strDeviceName
            )
        {
            // Use the absolute root for enumeration and retain the volume identity across drive letter changes.
            DeviceName = Path.GetFullPath(strDeviceName);
            m_strDeviceId = DriveSourceIdentity.Resolve(DeviceName);
        }

        //===================================================================================================
        /// <summary>
        /// Returns true, if the device is in attached state
        /// </summary>
        /// <returns>true iff success</returns>
        //===================================================================================================
        public bool Connect()
        { 
            return Directory.Exists(DeviceName);
        }

        //===================================================================================================
        /// <summary>
        /// Does nothing, since there is no need to disconnect from usual drives
        /// </summary>
        public void Disconnect() 
        {
        }


        //===================================================================================================
        /// <summary>
        /// Gets or sets information, if deletion shal be allowed
        /// </summary>
        public bool AllowDeletion
        {
            get;
            set;
        }

        //===================================================================================================
        /// <summary>
        /// Copies the original drive file to the supplied stream while monitoring cancellation.
        /// </summary>
        /// <param name="oFile">The original file</param>
        /// <param name="oOutputStream">The stream to put the contents of the file</param>
        /// <param name="oDestination">The destination location</param>
        //===================================================================================================
        public void ReadOriginal(
            MediaFile oFile, 
            Stream oOutputStream, 
            IImportDestination oDestination
            )
        {
            using (FileStream oInputStream = File.OpenRead(oFile.Location))
            {
                byte[] aBuffer = new byte[128 * 1024];
                int nCount;

                // Stop between reads so a cancelled verification does not consume the rest of a large file.
                while (!oDestination.CancellationPending &&
                        (nCount = oInputStream.Read(aBuffer, 0, aBuffer.Length)) > 0)
                {
                    oOutputStream.Write(aBuffer, 0, nCount);
                }
            }
        }

        //===================================================================================================
        /// <summary>
        /// Validates the source identity and modification time before deleting a drive file.
        /// </summary>
        /// <param name="oFile">Source file whose identity and metadata must still match before deletion.</param>
        /// <exception cref="IOException"></exception>
        //===================================================================================================
        public void DeleteOriginal(
            MediaFile oFile
            )
        {
            var oSource = new FileInfo(oFile.Location);

            // Check the original's identity and metadata again immediately before deletion.
            if (!AllowDeletion ||
                oFile.SourceDeviceId != m_strDeviceId ||
                !oSource.FullName.StartsWith(DeviceName.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase) ||
                !oSource.Exists ||
                (oSource.Attributes & FileAttributes.ReparsePoint) != 0 ||
                oSource.Length != oFile.Size ||
                oSource.LastWriteTime != oFile.LastWriteTime)
            {
                throw new IOException(string.Format(Properties.Resources.SourceChangedBeforeDeletion, oFile.FileName));
            }

            oSource.Delete();
        }


        //===================================================================================================
        /// <summary>
        /// Enumerates media groups one source directory at a time.
        /// </summary>
        /// <param name="oDestination">The import destination</param>
        /// <returns>Collection of media groups</returns>
        //===================================================================================================
        private IEnumerable<MediaGroup> Groups(
            IImportDestination oDestination
            )
        {
            Stack<string> oDirectories = new Stack<string>();

            // Workers share this enumerator, so the set belongs to this import only.
            var oVisitedDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            oDirectories.Push(DeviceName);

            while (oDirectories.Count > 0 && !oDestination.CancellationPending)
            {
                string strDirectory = oDirectories.Pop();

                // Record the path before enumeration so repeated entries cannot schedule the same subtree twice.
                if (!oVisitedDirs.Add(strDirectory.TrimEnd(Path.DirectorySeparatorChar))) 
                    continue;

                // A destination nested in the scanned tree must never feed its own output back into the import.
                if (String.Equals(strDirectory.TrimEnd('\\'), oDestination.FolderPath.TrimEnd('\\'),
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                IFolderScanProgress iScan = oDestination as IFolderScanProgress;

                IEnumerable<MediaGroup> oGroups;

                if (iScan != null)
                {
                    // Signal the scan before enumerating entries, which can block on removable media.
                    iScan.ScanningFolder = strDirectory;
                }

                try
                {
                    FileSystemInfo[] aEntries;

                    try 
                    { 
                        aEntries = new DirectoryInfo(strDirectory).GetFileSystemInfos(); 
                    }
                    catch (UnauthorizedAccessException) 
                    { 
                        // Skip an inaccessible directory while leaving the other queued directories available.
                        continue; 
                    }

                    List<MediaFile> aFiles = new List<MediaFile>();

                    // Classify files and subdirectories from the same directory snapshot.
                    foreach (FileSystemInfo oEntry in aEntries)
                    {
                        if (oDestination.CancellationPending) 
                            yield break;

                        // Do not follow directory junctions into another tree or back to an ancestor.
                        if ((oEntry.Attributes & (FileAttributes.ReparsePoint | FileAttributes.System)) != 0)
                            continue;

                        if (oEntry is DirectoryInfo)
                        {
                            if (!SourceFolderFilter.ShouldSkip(strDirectory, oEntry.Name))
                                oDirectories.Push(oEntry.FullName);
                        }
                        else
                        {
                            FileInfo fiSource = (FileInfo)oEntry;

                            // Retain both the path used to open the file and the drive-relative folder used for history.
                            aFiles.Add(new MediaFile(
                                fiSource.Name, 
                                fiSource.Length,
                                fiSource.LastWriteTime, 
                                m_strDeviceId,
                                fiSource.FullName, 
                                fiSource.DirectoryName.Substring(Path.GetPathRoot(fiSource.FullName).Length)
                            ));
                        }
                    }

                    // Finish collecting siblings before choosing the main file and its companions.
                    oGroups = MediaGroup.ForImport(aFiles, bFilesFromDrive: true);
                }
                finally
                {
                    if (iScan != null) 
                        iScan.ScanningFolder = null;
                }

                foreach (var oGroup in oGroups) 
                    yield return oGroup;
            }
        }


        //===================================================================================================
        /// <summary>
        /// Transfers drive media groups using parallel workers.
        /// </summary>
        /// <param name="oDestination">The import destination</param>
        /// <exception cref="IOException">In case of problems</exception>
        //===================================================================================================
        public void StartImport(
            IImportDestination oDestination
            )
        {
            // Share only enumeration. Each of the three workers owns its input and output.
            using (IEnumerator<MediaGroup> oGroups = Groups(oDestination).GetEnumerator())
            {
                Exception oFailure = null;
                ThreadStart oWorker = delegate
                {
                    // Each worker reuses its own read buffer across groups without sharing mutable data with other copies.
                    byte[] aBuffer = new byte[128 * 1024];
                    try
                    {
                        while (!oDestination.CancellationPending)
                        {
                            MediaGroup oGroup;

                            // Only one worker may advance the directory iterator. Each copy runs after releasing this lock.
                            lock (oGroups)
                            {
                                if (oFailure != null || !oGroups.MoveNext()) 
                                    return;

                                oGroup = oGroups.Current;
                            }

                            // Opening the stream inside the callback avoids reading files rejected by the planner.
                            oDestination.ImportGroup(oGroup, delegate(MediaFile oFile, Stream oOutputStream)
                            {
                                using (Stream oInputStream = File.OpenRead(oFile.Location))
                                {
                                    int nCount;
                                    while (!oDestination.CancellationPending &&
                                        (nCount = oInputStream.Read(aBuffer, 0, aBuffer.Length)) > 0)
                                    {
                                        oOutputStream.Write(aBuffer, 0, nCount);
                                    }
                                }
                            });
                        }
                    }
                    catch (Exception oEx)
                    {
                        // Preserve the first failure and stop assigning groups to the remaining workers.
                        lock (oGroups) 
                        { 
                            if (oFailure == null) 
                                oFailure = oEx; 
                        }
                    }
                };

                // The calling worker also copies files, so only two additional threads are needed.
                Thread oFirst = new Thread(oWorker);
                Thread oSecond = new Thread(oWorker);

                oFirst.Start();

                try
                {
                    oSecond.Start();
                    oWorker();
                    oSecond.Join();
                }
                finally 
                { 
                    // Wait for the first thread even if starting the second one failed.
                    oFirst.Join(); 
                }

                if (oFailure != null)
                {
                    throw new IOException(oFailure.Message, oFailure);
                }
            }
        }
    }
}

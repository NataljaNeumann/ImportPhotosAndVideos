using System;
using System.IO;

namespace ImportPhotosAndVideos
{

    //*******************************************************************************************************
    /// <summary>
    /// Objects of this class enforce saving of additional info for restoring single block
    /// failures
    /// </summary>
    //*******************************************************************************************************
    internal sealed class PendingSaveOfRestoreInfo : IDisposable
    {
        //===================================================================================================
        /// <summary>
        /// The path of media file that need additional info
        /// </summary>
        private readonly string m_oMediaFilePath;
        //===================================================================================================
        /// <summary>
        /// The path for saved info file (CHK)
        /// </summary>
        private readonly string m_TargetChkFilePath;
        //===================================================================================================
        /// <summary>
        /// The path for temporary file
        /// </summary>
        private readonly string m_strTemporaryFilePath;

        //===================================================================================================
        /// <summary>
        /// Constructs a new pending save of restore info
        /// </summary>
        /// <param name="strMediaFilePath">The path of media file</param>
        /// <param name="oSavedInfo">The additional analysis information for restoring single block failures
        /// </param>
        //===================================================================================================
        internal PendingSaveOfRestoreInfo(
            string strMediaFilePath, 
            SyncFoldersApi.SavedInfo oSavedInfo
            )
        {
            m_oMediaFilePath = strMediaFilePath;

            string strRestoreFolderPath = 
                Path.Combine(Path.GetDirectoryName(strMediaFilePath), "RestoreInfo");

            if (!Directory.Exists(strRestoreFolderPath))
            {
                DirectoryInfo di = Directory.CreateDirectory(strRestoreFolderPath);
                di.Attributes |= FileAttributes.Hidden | FileAttributes.System;
            }

            // Keep the complete media name, including its extension and any collision number.
            m_TargetChkFilePath = 
                Path.Combine(strRestoreFolderPath, Path.GetFileName(strMediaFilePath) + ".chk");

            // Stage recovery data in the final directory so publication only needs a local rename.
            m_strTemporaryFilePath = TemporaryFilesCleanup.NewPath(strRestoreFolderPath);

            try
            {
                // Close the temporary stream before setting attributes or moving the file into place.
                using (FileStream oStream =
                    File.Open(m_strTemporaryFilePath, FileMode.CreateNew, FileAccess.Write))
                {
                    oSavedInfo.SaveTo(oStream);
                }
                SetRestoreAttributes(m_strTemporaryFilePath);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Marks the recovery file as hidden and system.
        /// </summary>
        /// <param name="strPath">Path for setting attributes</param>
        //===================================================================================================
        private static void SetRestoreAttributes(
            string strPath
            )
        {
            const FileAttributes eFlags = FileAttributes.Hidden | FileAttributes.System;

            FileAttributes eFileAttributes = File.GetAttributes(strPath);

            if ((eFileAttributes & eFlags) != eFlags)
            {
                File.SetAttributes(strPath, eFileAttributes | eFlags);
            }
        }

        //===================================================================================================
        /// <summary>
        /// Publishes the staged recovery data and updates the empty verification marker.
        /// </summary>
        //===================================================================================================
        internal void Commit()
        {
            // Propagate the change time from media file to the chk file
            File.SetLastWriteTimeUtc(m_strTemporaryFilePath, File.GetLastWriteTimeUtc(m_oMediaFilePath));

            // Both files belong to this import. Discard stale copies without making backups.
            string strMarker = Path.ChangeExtension(m_TargetChkFilePath, ".chked");
            if (File.Exists(m_TargetChkFilePath))
            {
                File.Delete(m_TargetChkFilePath);
            };

            File.Move(m_strTemporaryFilePath, m_TargetChkFilePath);

            bool bCreated = false;
            try
            {
                if (File.Exists(strMarker))
                    File.Delete(strMarker);

                // Publish an empty marker only after the new recovery data is in place.
                using (FileStream oMarker = File.Open(
                    strMarker,
                    FileMode.CreateNew,
                    FileAccess.Write))
                {
                    bCreated = true;
                }

                SetRestoreAttributes(strMarker);

                // The marker records verification time, whereas the recovery file follows the media timestamp.
                File.SetLastWriteTimeUtc(strMarker, DateTime.UtcNow);
            }
            catch
            {
                // Remove only the new files when the caller has to cancel this import.
                if (bCreated) 
                    File.Delete(strMarker);

                File.Delete(m_TargetChkFilePath);

                throw;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Deletes any staged recovery file left after completion or failure.
        /// </summary>
        //===================================================================================================
        public void Dispose()
        {
            File.Delete(m_strTemporaryFilePath);
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;

namespace ImportPhotosAndVideos
{
    //===================================================================================================
    /// <summary>
    /// Removes leftover import files from tracked destination folders after all workers finish.
    /// </summary>
    //===================================================================================================
    internal sealed class TemporaryFilesCleanup
    {
        //===================================================================================================
        /// <summary>
        /// The prefix for temporary files
        /// </summary>
        private const string c_strPrefix = "ImportPhotosAndVideos.";

        //===================================================================================================
        /// <summary>
        /// The folders to consider
        /// </summary>
        private readonly HashSet<string> m_oFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        //===================================================================================================
        /// <summary>
        /// Creates a new temporary path that can be identified and cleaned up later
        /// </summary>
        /// <param name="strFolder">The folder for path creation</param>
        /// <returns>the path</returns>
        //===================================================================================================
        internal static string NewPath(string strFolder)
        {
            return Path.Combine(strFolder, c_strPrefix + Guid.NewGuid().ToString("N") + ".tmp");
        }

        //===================================================================================================
        /// <summary>
        /// Called while planning under the destination lock.
        /// </summary>
        /// <param name="strFolder">Folder to add to the list for searching</param>
        //===================================================================================================
        internal void Track(string strFolder)
        {
            m_oFolders.Add(strFolder);
        }

        //===================================================================================================
        /// <summary>
        /// Decides if a file in destination directory looks like a temporary file that we could
        /// create for import
        /// </summary>
        /// <param name="strName">File name to test without its directory.</param>
        /// <param name="strPrefix">Prefix identifying temporary files created by the importer.</param>
        /// <returns>True for the expected prefix, 32 hexadecimal GUID digits and .tmp extension.</returns>
        //===================================================================================================
        private static bool IsImportFile(string strName, string strPrefix)
        {
            return strName.Length == strPrefix.Length + 32 + 4 &&
                strName.StartsWith(strPrefix, StringComparison.OrdinalIgnoreCase) &&
                strName.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase) &&
                Guid.TryParseExact(strName.Substring(strPrefix.Length, 32), "N", out _);
        }

        //===================================================================================================
        /// <summary>
        /// All transfer workers have exited, cleanup the directories. Never recurse into unrelated folders.
        /// </summary>
        /// <param name="dCancelled">Delegate for determiing, if process was canceled</param>
        //===================================================================================================
        internal void Cleanup(Func<bool> dCancelled)
        {
            // Use the recorded output folders as the complete search scope.
            // No source traversal is needed.
            foreach (string strFolder in m_oFolders)
            {
                if (dCancelled()) 
                    return;

                try
                {
                    DirectoryInfo di = new DirectoryInfo(strFolder);
                    // A recorded path may have been replaced by a junction
                    // since the file was copied.
                    if (!di.Exists ||
                        (di.Attributes & FileAttributes.ReparsePoint) != 0)
                    {
                        continue;
                    }

                    foreach (FileInfo fi in di.EnumerateFiles("*.tmp", SearchOption.TopDirectoryOnly))
                    {
                        if (dCancelled()) 
                            return;

                        // The extension alone is insufficient.
                        // Recognize both the current naming scheme and older XML temporary files.
                        if (!IsImportFile(fi.Name, c_strPrefix) &&
                            !IsImportFile(fi.Name, ImportHistory.FileName + "."))
                        {
                            continue;
                        }

                        try
                        {
                            // A matching file name alone must never authorize removal of a link.
                            if ((fi.Attributes & FileAttributes.ReparsePoint) == 0)
                            {
                                fi.Delete();
                            }
                        }
                        // A locked file should not prevent cleanup of the remaining entries.
                        catch (IOException) { } // In use or no longer available.
                        catch (UnauthorizedAccessException) { }
                    }
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}

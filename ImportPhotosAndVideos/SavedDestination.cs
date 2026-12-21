using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using ImportPhotosAndVideos.Properties;

namespace ImportPhotosAndVideos
{

    //*******************************************************************************************************
    /// <summary>
    /// Provides methods for working with saved destinations
    /// </summary>
    //*******************************************************************************************************
    internal sealed class SavedDestination
    {
        //===================================================================================================
        /// <summary>
        /// Settings
        /// </summary>
        private readonly Settings m_oSettings;
        //===================================================================================================
        /// <summary>
        /// The function for calculation of volume name
        /// </summary>
        private readonly Func<string, string> dVolumeName;

        //===================================================================================================
        /// <summary>
        /// Configures how the destination path and its volume are saved and resolved.
        /// </summary>
        //===================================================================================================
        internal SavedDestination()
            : this(Settings.Default, GetVolumeName)
        {
        }

        //===================================================================================================
        /// <summary>
        /// Configures how the destination path and its volume are saved and resolved.
        /// </summary>
        /// <param name="oSettings">User preferences storing the last destination.</param>
        /// <param name="dVolumeName">Callback that resolves a drive root to its volume name.</param>
        //===================================================================================================
        internal SavedDestination(
            Settings oSettings, 
            Func<string, string> dVolumeName
            )
        {
            this.m_oSettings = oSettings;
            this.dVolumeName = dVolumeName;
        }

        //===================================================================================================
        /// <summary>
        /// Calculates the volume mount point (kernel function)
        /// </summary>
        /// <param name="strRoot">Mount point ending in a directory separator.</param>
        /// <param name="oNameStringBuilder">Buffer receiving the volume GUID path.</param>
        /// <param name="nCapacity">Buffer size in characters including space for the terminator.</param>
        /// <returns></returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern bool GetVolumeNameForVolumeMountPoint(
            string strRoot, StringBuilder oNameStringBuilder, int nCapacity);


        //===================================================================================================
        /// <summary>
        /// Gets volume name for a root
        /// </summary>
        /// <param name="strRoot">The root for calculation of volume name</param>
        /// <returns>The name of the volume</returns>
        //===================================================================================================
        internal static string GetVolumeName(string strRoot)
        {
            // allocate buffer
            StringBuilder oNameStringBuilder = new StringBuilder(64);

            // call kernel function
            return GetVolumeNameForVolumeMountPoint(
                    strRoot,
                    oNameStringBuilder,
                    oNameStringBuilder.Capacity)
                ? oNameStringBuilder.ToString() : null;
        }

        //===================================================================================================
        /// <summary>
        /// Saves the destination to settings
        /// </summary>
        /// <param name="strFolder">Destination path selected by the user.</param>
        /// <exception cref="IOException">In case th volume couldn't be determined</exception>
        //===================================================================================================
        internal void Save(
            string strFolder
            )
        {
            // Split the absolute path once so the volume can be mounted under another letter later.
            string strPath = Path.GetFullPath(strFolder);
            string strRoot = Path.GetPathRoot(strPath);
            string strVolume = dVolumeName(strRoot);

            if (String.IsNullOrEmpty(strVolume))
            {
                throw new IOException(Properties.Resources.UnknownDestinationVolume);
            }

            // Store a volume GUID path, e.g. \\?\Volume{...}\Pictures, without the drive letter.
            lock (m_oSettings)
            {
                m_oSettings.DestinationFolder = strVolume + strPath.Substring(strRoot.Length);
                m_oSettings.Save();
            }
        }

        //===================================================================================================
        /// <summary>
        /// Resolves the destination folder
        /// </summary>
        /// <param name="bUsePicturesIfUnset">Indicates, if the pictures folder should be used as default
        /// </param>
        /// <returns>Path of folder</returns>
        //===================================================================================================
        internal string Resolve(
            bool bUsePicturesIfUnset = false
            )
        {
            string strSaved;

            // Copy the setting under the lock, then perform potentially slow volume lookups outside it.
            lock (m_oSettings)
            {
                strSaved = m_oSettings.DestinationFolder;
            }

            // Only an unset destination qualifies for the Pictures default. A missing drive may return.
            if (String.IsNullOrWhiteSpace(strSaved))
            {
                if (!bUsePicturesIfUnset)
                {
                    return null;
                }

                string strPictures = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

                return String.IsNullOrEmpty(strPictures) ? null : strPictures;
            }

            return Resolve(strSaved, Directory.GetLogicalDrives(), Directory.Exists);
        }


        //===================================================================================================
        /// <summary>
        /// Locates the saved folder after a possible change of drive letter.
        /// </summary>
        /// <param name="strSaved">The saved folder</param>
        /// <param name="iRoots">Mounted drive roots to check for the saved volume.</param>
        /// <param name="dExists">Function for determination if a folder exists</param>
        /// <returns></returns>
        //===================================================================================================
        internal string Resolve(
            string strSaved, 
            IEnumerable<string> iRoots, 
            Func<string, bool> dExists
            )
        {
            // The old drive letter may now point to a different volume. Match the saved volume first.
            foreach (string strRoot in iRoots)
            {
                string strVolume = dVolumeName(strRoot);

                if (String.IsNullOrEmpty(strVolume) ||
                    !strSaved.StartsWith(strVolume, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Reattach the relative suffix only after finding a match, then verify the directory still exists.
                string strCandidate = strRoot + strSaved.Substring(strVolume.Length);

                if (dExists(strCandidate))
                {
                    return strCandidate;
                }
            }
            return null;
        }
    }
}

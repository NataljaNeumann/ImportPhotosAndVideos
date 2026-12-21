using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace ImportPhotosAndVideos
{

    //*******************************************************************************************************
    /// <summary>
    /// Identifies the formatted source volume independently of its reader and drive letter.
    /// </summary>
    //*******************************************************************************************************
    internal static class DriveSourceIdentity
    {
        //===================================================================================================
        /// <summary>
        /// Distinguishes drive-relative paths from WPD storage paths in import history.
        /// </summary>
        internal const string c_strPrefix = "Volume:";

        //===================================================================================================
        /// <summary>
        /// Read the file system and serial assigned when the volume was formatted.
        /// </summary>
        /// <param name="strRoot">Volume root ending in a directory separator.</param>
        /// <param name="pLabel">Optional volume label buffer, or zero to omit the label.</param>
        /// <param name="uLabelSize">Capacity of the label buffer in characters.</param>
        /// <param name="uSerial">Receives the serial assigned during formatting.</param>
        /// <param name="uMaximumComponentLength">Receives the maximum length of a path component in characters.</param>
        /// <param name="uFlags">Receives the supported file system features.</param>
        /// <param name="oFileSystem">Receives the file system name.</param>
        /// <param name="uCapacity">Capacity of the file system buffer in characters.</param>
        //===================================================================================================
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetVolumeInformationW(
            string strRoot,
            IntPtr pLabel,
            uint uLabelSize,
            out uint uSerial,
            out uint uMaximumComponentLength,
            out uint uFlags,
            StringBuilder oFileSystem,
            uint uCapacity);

        //===================================================================================================
        /// <summary>
        /// Use the Windows volume name or source path if no usable serial is available.
        /// </summary>
        /// <param name="strPath">Absolute source path.</param>
        //===================================================================================================
        internal static string Resolve(
            string strPath
            )
        {
            string strRoot = Path.GetPathRoot(strPath);

            // Query the formatted volume once so a change of drive letter or reader does not affect the key.
            StringBuilder oFileSystem = new StringBuilder(261);

            if (GetVolumeInformationW(
                strRoot,
                IntPtr.Zero,
                0,
                out uint uSerial,
                out _,
                out _,
                oFileSystem,
                (uint)oFileSystem.Capacity))
            {
                string strId = FromSerial(oFileSystem.ToString(), uSerial);

                if (strId != null)
                    return strId;
            }

            // Fall back to the Windows volume name before using a path tied to the current drive letter.
            return SavedDestination.GetVolumeName(strRoot) ?? strPath;
        }

        //===================================================================================================
        /// <summary>
        /// Exclude placeholder serials to avoid grouping unrelated media together.
        /// </summary>
        /// <param name="strFileSystem">File system name supplied by Windows.</param>
        /// <param name="uSerial">Volume serial number.</param>
        //===================================================================================================
        internal static string FromSerial(
            string strFileSystem,
            uint uSerial
            )
        {
            if (uSerial == 0 || uSerial == uint.MaxValue || string.IsNullOrWhiteSpace(strFileSystem))
                return null;

            return c_strPrefix + strFileSystem.ToUpperInvariant() + ":" + 
                uSerial.ToString("X8", CultureInfo.InvariantCulture);
        }
    }
}

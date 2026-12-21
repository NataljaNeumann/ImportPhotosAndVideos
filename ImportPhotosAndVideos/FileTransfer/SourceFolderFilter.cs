using System;
using System.Collections.Generic;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// This class provides indication which folders should be imported
    /// </summary>
    //*******************************************************************************************************
    internal static class SourceFolderFilter
    {

        //===================================================================================================
        /// <summary>
        /// Contains folders that should be skipped in any case
        /// </summary>
        private static readonly HashSet<string> s_oExcludedFolderNames = 
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Thumbs", ".thumbs", "Thumbnail", ".thumbnail", "Thumbnails", ".thumbnails",
            ".cache", "$RECYCLE.BIN", "System Volume Information", ".Trashes", "RestoreInfo"
        };

        //===================================================================================================
        /// <summary>
        /// Provides indication, if a folder shall be skipped
        /// </summary>
        /// <param name="strParent">Parent folder</param>
        /// <param name="strName">The name of the folder</param>
        /// <returns>true iff the source folder shall be skipped</returns>
        //===================================================================================================
        internal static bool ShouldSkip(string strParent, string strName)
        {
            // Match complete folder names so a user album such as Thumbs Up remains eligible.
            if (s_oExcludedFolderNames.Contains(strName)) return true;

            // Keep Android/media and unrelated folders named Data or OBB.
            if (!string.Equals(strName, "data", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(strName, "obb", StringComparison.OrdinalIgnoreCase)) return false;

            // Check the parent at a component boundary so a folder named MyAndroid does not match.
            return strParent.Equals("Android", StringComparison.OrdinalIgnoreCase) ||
                strParent.EndsWith(@"\Android", StringComparison.OrdinalIgnoreCase) ||
                strParent.EndsWith("/Android", StringComparison.OrdinalIgnoreCase);
        }
    }
}

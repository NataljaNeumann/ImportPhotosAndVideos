using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// This class performs planing of import of files
    /// </summary>
    //*******************************************************************************************************
    internal sealed class ImportPlanner
    {
        //===================================================================================================
        /// <summary>
        /// File name with prefix, e.g. Screenshot20010101_124951.jpg
        /// </summary>
        private static readonly Regex s_oPrefixedDate = new Regex(@"^(.*)(20[0-9]{6})[\s_-](.*)$");
        //===================================================================================================
        /// <summary>
        /// File name with all data concatenadted, e.g. 20010101124951.jpg
        /// </summary>
        private static readonly Regex s_oCompactDate = new Regex(@"^(20[0-9]{6})([0-9]{6}(?:\s?\([0-9]+\))?)$");
        //===================================================================================================
        /// <summary>
        /// File name already in target format, e.g 2001-01-01 124951.jpg
        /// </summary>
        private static readonly Regex s_oFormattedDate = new Regex(@"^([0-9]{4}-[0-9]{2}-[0-9]{2})[\s_-]");
        //===================================================================================================
        /// <summary>
        /// File name in target format, preceded by a string e.g Coolpix_2001-01-01_12-49-51.jpg
        /// </summary>
        private static readonly Regex s_oEmbeddedDate = new Regex(@"^(.+)[\s_-](20[0-9]{2}-[0-9]{2}-[0-9]{2})[\s_-](.*)$");
        //===================================================================================================
        /// <summary>
        /// Prefixes of camera specific names
        /// </summary>
        private static readonly Regex s_oCameraPrefix = new Regex(@"^(?:DSC |DSCF|DSC|_DSF|DSF|IMG_|_MG_)");
        //===================================================================================================
        /// <summary>
        /// The target date naming format
        /// </summary>
        private const string c_strTargetNamingDayFormat = "yyyy-MM-dd";

        //===================================================================================================
        /// <summary>
        /// The destination folder for importing
        /// </summary>
        private readonly string m_strRootDestination;
        //===================================================================================================
        /// <summary>
        /// Information, how the files should be spread among the subfolders of the root folder
        /// </summary>
        private readonly SubfolderDistributionType eSubfolderDistribution;
        //===================================================================================================
        /// <summary>
        /// The day of import
        /// </summary>
        private readonly DateTime m_dtmToday = DateTime.Today;
        //===================================================================================================
        /// <summary>
        /// Information, if particular files should be skipped
        /// </summary>
        private readonly bool m_bSkipPresent, m_bSkipDeleted, m_bSkipDuplicates;
        //===================================================================================================
        /// <summary>
        /// The plan, what shall be imported and where
        /// </summary>
        private readonly Dictionary<MediaFile, string> m_oPlan = new Dictionary<MediaFile, string>();
        //===================================================================================================
        /// <summary>
        /// Information, where the files shall be taken from
        /// </summary>
        private readonly Dictionary<string, MediaFile> m_oOrigins =
            new Dictionary<string, MediaFile>(StringComparer.OrdinalIgnoreCase);

        //===================================================================================================
        /// <summary>
        /// Reconstructs target paths from the import history using the current folder layout.
        /// </summary>
        /// <param name="strFolder">Root destination used to calculate target paths.</param>
        /// <param name="eDistribution">The required distribution among subfolders</param>
        /// <param name="bSkipPresent">Shall the still present files be skipped</param>
        /// <param name="bSkipDeleted">Shall also the deleted files be skipped</param>
        /// <param name="bSkipDuplicates">Skip matching target files even across different source folders and devices.</param>
        /// <param name="iMediaFiles">Previously imported files loaded from the destination history.</param>
        //===================================================================================================
        internal ImportPlanner(
            string strFolder, 
            SubfolderDistributionType eDistribution, 
            bool bSkipPresent,
            bool bSkipDeleted, 
            bool bSkipDuplicates, 
            IEnumerable<MediaFile> iMediaFiles
            )
        {
            // save settings
            m_strRootDestination = strFolder;
            eSubfolderDistribution = eDistribution;
            m_bSkipPresent = bSkipPresent;
            m_bSkipDeleted = bSkipDeleted;
            m_bSkipDuplicates = bSkipDuplicates;

            // go through all the groups
            // Rebuild the destination map using the current layout. The history stores source identities.
            foreach (MediaGroup oGroup in MediaGroup.GroupFiles(iMediaFiles))
            {
                // determine stem
                string strStem = TargetStem(oGroup);

                // find a free ordinal for the stem
                int nOrdinal = 1;
                while (oGroup.Files.Any(f => m_oOrigins.ContainsKey(Target(strStem, nOrdinal, f)))) 
                    nOrdinal++;

                // remember the files in the plan
                foreach (MediaFile oFile in oGroup.Files) 
                    Remember(oFile, Target(strStem, nOrdinal, oFile));
            }
        }

        //===================================================================================================
        /// <summary>
        /// Tries to parse day out of the given string
        /// </summary>
        /// <param name="strText">Text to parse</param>
        /// <param name="rdtmDay">[out] the date</param>
        /// <returns>true iff the parsing succeeded</returns>
        //===================================================================================================
        private static bool TryDay(string strText, out DateTime rdtmDay)
        {
            return DateTime.TryParseExact(
                strText, 
                strText.Length == 8 ? "yyyyMMdd" : c_strTargetNamingDayFormat,
                CultureInfo.InvariantCulture, 
                DateTimeStyles.None, 
                out rdtmDay);
        }

        //===================================================================================================
        /// <summary>
        /// Extracts a calendar date and a normalized target stem from a recognized camera name.
        /// </summary>
        /// <param name="strOriginalName">The original file name</param>
        /// <param name="rdtmDate">[out] the date</param>
        /// <param name="rstrStem">[out] the stem</param>
        /// <returns>true iff parsing succeeds</returns>
        //===================================================================================================
        private static bool TryName(string strOriginalName, out DateTime rdtmDate, out string rstrStem)
        {
            rstrStem = strOriginalName;
            rdtmDate = DateTime.MinValue;

            // File name with prefix, e.g. Screenshot20010101_124951.jpg 
            Match oMatch = s_oPrefixedDate.Match(strOriginalName);

            if (oMatch.Success && TryDay(oMatch.Groups[2].Value, out rdtmDate))
            {
                rstrStem = rdtmDate.ToString(c_strTargetNamingDayFormat, CultureInfo.InvariantCulture) + 
                    " " +
                    oMatch.Groups[1].Value + 
                    oMatch.Groups[3].Value;

                return true;
            }

            // File name with all data concatenadted, e.g. 20010101124951.jpg
            oMatch = s_oCompactDate.Match(strOriginalName);
            if (oMatch.Success && TryDay(oMatch.Groups[1].Value, out rdtmDate))
            {
                rstrStem = rdtmDate.ToString(c_strTargetNamingDayFormat, CultureInfo.InvariantCulture) + 
                    " " + 
                    oMatch.Groups[2].Value;

                return true;
            }

            // File name already in target format, e.g 2001-01-01 124951.jpg
            oMatch = s_oFormattedDate.Match(strOriginalName);
            if (oMatch.Success && TryDay(oMatch.Groups[1].Value, out rdtmDate))
            {
                return true;
            }

            // File name in target format, preceded by a string e.g Coolpix_2001-01-01_12-49-51.jpg
            oMatch = s_oEmbeddedDate.Match(strOriginalName);
            if (oMatch.Success && TryDay(oMatch.Groups[2].Value, out rdtmDate))
            {
                rstrStem = oMatch.Groups[2].Value + " " + oMatch.Groups[3].Value + " " + oMatch.Groups[1].Value;
                return true;
            }

            return false;
        }


        //===================================================================================================
        /// <summary>
        /// Checks whether the main file needs a local copy for metadata lookup.
        /// </summary>
        /// <param name="oGroup">Group whose target is being planned under the destination lock.</param>
        //===================================================================================================
        internal bool NeedsLocalFile(MediaGroup oGroup)
        {
            MediaFile oMain = oGroup.MainFile;
            // Even the shortest supported metadata header needs eight bytes.
            if (oGroup.FromDrive ||
                (oMain.Size >= 0 && oMain.Size < 8) ||
                !MediaMetadata.Supports(oMain.FileName) ||
                TryName(Path.GetFileNameWithoutExtension(oMain.FileName), out _, out _))
            {
                return false;
            }

            // Skip the device read when the history already determines that the main file is skipped.
            // A requested fresh import can also discover metadata missed by an earlier reader.
            string strTarget;
            MediaFile oKnown;
            MediaFile oKey = HistoryKey(oMain);

            if (m_oPlan.TryGetValue(oKey, out strTarget) &&
                m_oOrigins.TryGetValue(strTarget, out oKnown) && 
                oKnown.Equals(oKey))
            {
                if (File.Exists(strTarget) ? m_bSkipPresent : m_bSkipDeleted)
                {
                    // A skipped main file still supplies the stored capture date for newly discovered companions.
                    oMain.ContentDate = oKnown.ContentDate ?? oMain.ContentDate;
                    return false;
                }
            }
            return true;
        }

        //===================================================================================================
        /// <summary>
        /// Calculates a folder from the root folder and a subfolder of the original file
        /// </summary>
        /// <param name="oGroup">Group of media files</param>
        /// <returns>Target path, based on root folder and original subfolder</returns>
        /// <exception cref="InvalidDataException">In case there are problems with source folder</exception>
        //===================================================================================================
        private string RootPlusOriginalSubFolder(
            MediaGroup oGroup
            )
        {
            MediaFile oFile = oGroup.MainFile;

            if (string.IsNullOrEmpty(oFile.SourceDirectory))
            {
                return m_strRootDestination;
            }

            // Drive paths are already relative to the volume. History has no live
            // transfer type, so recognize the volume ID and its fallback forms.
            string strId = oFile.SourceDeviceId;

            bool bIsDrive = oGroup.FromDrive
                || strId.StartsWith(DriveSourceIdentity.c_strPrefix, StringComparison.Ordinal)
                || strId.StartsWith(@"\\?\Volume{", StringComparison.OrdinalIgnoreCase)
                || (strId.Length >= 3 && strId[1] == ':' && strId[2] == Path.DirectorySeparatorChar);

            string[] astrPathParts = 
                oFile.SourceDirectory.Split(new[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);

            string strFolder = m_strRootDestination;

            // WPD starts with a storage object whose display name depends on the device.
            for (int i = bIsDrive ? 0 : 1; i < astrPathParts.Length; i++)
            {
                string strPartOfFolderPath = astrPathParts[i];

                // Reject parent traversal and invalid path components before combining them with the destination.
                if (strPartOfFolderPath.TrimEnd(' ', '.').Length == 0 ||
                    strPartOfFolderPath.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    throw new InvalidDataException(string.Format(Properties.Resources.InvalidSourceFolder, oFile.SourceDirectory));
                }
                strFolder = Path.Combine(strFolder, strPartOfFolderPath);
            }
            return strFolder;
        }

        //===================================================================================================
        /// <summary>
        /// Calculates target stem of file names for a group
        /// </summary>
        /// <param name="oGroup">Group of files</param>
        /// <returns>The target stem for file names</returns>
        //===================================================================================================
        internal string TargetStem(
            MediaGroup oGroup
            )
        {
            // The stem for file names
            string strStem;

            // Find the key file for the group and its name
            MediaFile oKeyFile = oGroup.MainFile;
            string strKeyFileName = Path.GetFileNameWithoutExtension(oKeyFile.FileName);

            // Find the date for the group
            DateTime dtGroupDate;
            if (!TryName(strKeyFileName, out dtGroupDate, out strStem))
            {
                if (oGroup.FromDrive)
                {
                    oKeyFile.ContentDate = MediaMetadata.Read(oKeyFile.Location, oKeyFile.FileName);
                }

                dtGroupDate = oKeyFile.ContentDate ?? oKeyFile.LastWriteTime;
                if (dtGroupDate == DateTime.MinValue)
                {
                    // Without a date preserve the complete camera stem, including any prefix.
                    string strBase = eSubfolderDistribution == SubfolderDistributionType.OriginalSubfolder
                        ? RootPlusOriginalSubFolder(oGroup) : m_strRootDestination;

                    return Path.Combine(strBase, strKeyFileName);
                }

                // Convert UTC to the local calendar day before constructing a date-based name or folder.
                if (dtGroupDate.Kind == DateTimeKind.Utc)
                    dtGroupDate = dtGroupDate.ToLocalTime();

                // Retain the original stem if removing the camera prefix would leave an empty name.
                string strReducedCameraFileName = s_oCameraPrefix.Replace(strKeyFileName, "").Trim();

                strStem = dtGroupDate.ToString(c_strTargetNamingDayFormat, CultureInfo.InvariantCulture) +
                    " " +
                    (strReducedCameraFileName.Length == 0 ? strKeyFileName : strReducedCameraFileName);
            }

            string strFolder = m_strRootDestination;

            if (eSubfolderDistribution == SubfolderDistributionType.OriginalSubfolder)
            {
                strFolder = RootPlusOriginalSubFolder(oGroup);
            }
            else if (eSubfolderDistribution != SubfolderDistributionType.NoSubfolders)
            {
                // Use one import day for the whole run, even if a long transfer crosses midnight.
                DateTime dtFolderDate = 
                    eSubfolderDistribution == SubfolderDistributionType.ImportDateFolder 
                    ? m_dtmToday : dtGroupDate;

                string strFormatOfDate = 
                    eSubfolderDistribution == SubfolderDistributionType.FileYearMonthFolder ? "yyyy-MM" :
                    eSubfolderDistribution == SubfolderDistributionType.FileYearFolder ? "yyyy" 
                    : c_strTargetNamingDayFormat;

                strFolder = Path.Combine(
                    m_strRootDestination, 
                    dtFolderDate.ToString(strFormatOfDate, CultureInfo.InvariantCulture));
            }

            return Path.Combine(strFolder, strStem);
        }

        //===================================================================================================
        /// <summary>
        /// Combines the shared stem, optional collision number and original file suffix.
        /// </summary>
        /// <param name="strStem">The stem of file name</param>
        /// <param name="nOrdinal">The ordinal number for this stem</param>
        /// <param name="oFile">The media file</param>
        /// <returns>The target name</returns>
        //===================================================================================================
        private static string Target(
            string strStem, 
            int nOrdinal, 
            MediaFile oFile
            )
        {
            string strNumberSuffix = 
                nOrdinal == 1 ? "" : " (" + nOrdinal.ToString(CultureInfo.InvariantCulture) + ")";

            return strStem + strNumberSuffix + MediaGroup.Ending(oFile);
        }

        //===================================================================================================
        /// <summary>
        /// Creates a new media file as key that lacks date and time parts smaller than milliseconds
        /// </summary>
        /// <param name="oFile">The file to calculate the key from</param>
        /// <returns>A key file without microseconds and ticks in universal time</returns>
        //===================================================================================================
        internal static MediaFile HistoryKey(MediaFile oFile)
        {
            DateTime dtmUtc = oFile.LastWriteTime == DateTime.MinValue
                ? DateTime.MinValue : oFile.LastWriteTime.ToUniversalTime();

            // Match the millisecond precision of the UTC timestamp written to the history.
            dtmUtc = dtmUtc.AddTicks(-(dtmUtc.Ticks % TimeSpan.TicksPerMillisecond));

            return new MediaFile(
                oFile.FileName,
                oFile.Size,
                dtmUtc, 
                oFile.SourceDeviceId, 
                null, 
                oFile.SourceDirectory,
                oFile.ContentDate);
        }

        //===================================================================================================
        /// <summary>
        /// Associates a source file with its planned target and records the original name for duplicate checks.
        /// </summary>
        /// <param name="oFile">Source metadata used to build the history key.</param>
        /// <param name="strTarget">Full target path including any collision suffix.</param>
        /// <returns>true iff this is the first occurence of this file</returns>
        //===================================================================================================
        internal bool Remember(
            MediaFile oFile, 
            string strTarget
            )
        {
            MediaFile oKeyFile = HistoryKey(oFile);

            bool bFirst = !m_oPlan.ContainsKey(oKeyFile);

            m_oPlan[oKeyFile] = strTarget;
            m_oOrigins[strTarget] = oKeyFile;

            return bFirst;
        }


        //===================================================================================================
        /// <summary>
        /// Checks the candidate target against the original name if known, file length and modification time.
        /// </summary>
        /// <param name="oFile">The media file</param>
        /// <param name="strPath">The path of the file</param>
        /// <returns>true iff the file shall be skipped</returns>
        //===================================================================================================
        private bool SkipDuplicate(
            MediaFile oFile, 
            string strPath
            )
        {
            if (!m_bSkipDuplicates) 
                return false;

            MediaFile oPreviousFile;

            // Different camera names can produce the same target after removing a prefix.
            // Compare the original names when known, regardless of the source device or folder.
            if (m_oOrigins.TryGetValue(strPath, out oPreviousFile) &&
                !oPreviousFile.FileName.Equals(oFile.FileName, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // The optional duplicate check compares length and modification time without reading file contents.
            FileInfo fi = new FileInfo(strPath);

            return fi.Exists && 
                fi.Length == oFile.Size && 
                fi.LastWriteTimeUtc == oFile.LastWriteTime.ToUniversalTime();
        }

        //===================================================================================================
        /// <summary>
        /// History contains modification times only. Recalculate the path from the live group 
        /// when embedded metadata supplies a different day, including for previously imported sidecars.
        /// </summary>
        /// <param name="oGroup">The group of files</param>
        /// <param name="strStem">The stem of the file name</param>
        //===================================================================================================
        private void RefreshTargets(
            MediaGroup oGroup, 
            string strStem
            )
        {
            int nOrdinal = 1;

            foreach (MediaFile oFile in oGroup.Files)
            {
                MediaFile oKeyFile = HistoryKey(oFile);

                string strPrevious;

                if (!m_oPlan.TryGetValue(oKeyFile, out strPrevious))
                    continue;

                // Preserve an existing numbered name if it already belongs to the recalculated stem.
                if (strPrevious.Equals(Target(strStem, 1, oFile), StringComparison.OrdinalIgnoreCase) ||
                    strPrevious.StartsWith(strStem + " (", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                MediaFile oOwner;

                // Remove an old reservation only if this source still owns it.
                if (m_oOrigins.TryGetValue(strPrevious, out oOwner) && oOwner.Equals(oKeyFile)) 
                    m_oOrigins.Remove(strPrevious);

                // Preserve reservations owned by other sources when metadata changes this group's target stem.
                while (m_oOrigins.TryGetValue(Target(strStem, nOrdinal, oFile), out oOwner) && !oOwner.Equals(oKeyFile))
                    nOrdinal++;

                Remember(oFile, Target(strStem, nOrdinal, oFile));
            }
        }

        //===================================================================================================
        /// <summary>
        /// Selects eligible group members and finds a shared collision-free target number.
        /// </summary>
        /// <param name="oGroup">The group of media files</param>
        /// <param name="strStem">Full target path before adding a collision number or file extension.</param>
        /// <returns>Plan for import</returns>
        //===================================================================================================
        internal List<KeyValuePair<MediaFile, string>> Plan(
            MediaGroup oGroup, 
            string strStem
            )
        {
            RefreshTargets(oGroup, strStem);

            List<MediaFile> oPendinFiles = new List<MediaFile>();
            string strAnchor = null;

            // History decides eligibility per file. A missing companion can still be imported independently.
            foreach (MediaFile oFile in oGroup.Files)
            {
                string strPrevious;
                if (m_oPlan.TryGetValue(HistoryKey(oFile), out strPrevious))
                {
                    bool bExists = File.Exists(strPrevious);
                    if (bExists ? m_bSkipPresent : m_bSkipDeleted)
                    {
                        // An existing member fixes the shared stem, including any number already assigned to the group.
                        if (bExists && strAnchor == null)
                            strAnchor = strPrevious.Substring(0, strPrevious.Length - MediaGroup.Ending(oFile).Length);

                        continue;
                    }
                }
                oPendinFiles.Add(oFile);
            }

            // Select one free ordinal for the entire group, including sidecars.
            List<KeyValuePair<MediaFile, string>> oResultingPlan =
                new List<KeyValuePair<MediaFile, string>>();

            // Try one ordinal for all pending members. A single collision invalidates that candidate for the group.
            for (int nOrdinal = 1; oPendinFiles.Count > 0; nOrdinal++)
            {
                oResultingPlan.Clear();

                bool bOrdinalOccupied = false;
                for (int i = 0; i < oPendinFiles.Count; )
                {
                    MediaFile oFile = oPendinFiles[i];

                    string strTargetPath = Target(strAnchor ?? strStem, nOrdinal, oFile);

                    if (SkipDuplicate(oFile, strTargetPath))
                    {
                        // Removing the duplicate shifts the next pending member into the same index.
                        oPendinFiles.RemoveAt(i);
                        continue;
                    }

                    if (File.Exists(strTargetPath) ||
                        Directory.Exists(strTargetPath))
                    {
                        bOrdinalOccupied = true;
                    }

                    oResultingPlan.Add(new KeyValuePair<MediaFile, string>(oFile, strTargetPath));

                    ++i;
                }
                if (!bOrdinalOccupied) 
                    break;

                // An occupied anchored name forces the next attempt to start from the unnumbered stem.
                strAnchor = null;
            }

            return oResultingPlan;
        }
    }
}

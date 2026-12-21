using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Groups a main media file and its companions so they share a date and destination stem.
    /// </summary>
    //*******************************************************************************************************
    public sealed class MediaGroup
    {
        //===================================================================================================
        /// <summary>
        /// Each supported extension has a rank for selecting the group's main file.
        /// Equivalent extensions share a rank and use the ordinal file name as a tie breaker.
        /// </summary>
        private static readonly Dictionary<string, int> s_oMediaPriorities =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                // Preserve the established order for camera photos and AVCHD recordings.
                { ".jpg", 0 }, 
                { ".jpeg", 0 },
                { ".heic", 1 }, 
                { ".heif", 1 },
                { ".mts", 2 }, 
                { ".m2ts", 2 },

                // Prefer camera originals to converted images and exported video files.
                { ".cr3", 3 },
                { ".cr2", 4 },
                { ".nef", 5 },
                { ".arw", 6 },
                { ".raf", 7 },
                { ".dng", 8 },
                { ".tif", 9 }, 
                { ".tiff", 9 },

                // Prefer common camera video formats to previews and web exports.
                { ".mov", 10 },
                { ".mp4", 11 },
                { ".m4v", 12 },
                { ".3gp", 13 },
                { ".avi", 14 },
                { ".png", 15 },
                { ".webp", 16 },
                { ".mkv", 17 },
                { ".webm", 18 },

                // These formats currently rely on the file name or device and file timestamps.
                { ".mpg", 19 }, 
                { ".mpeg", 19 },
                { ".wmv", 20 },
                { ".bmp", 21 },
                { ".gif", 22 }
            };

        //===================================================================================================
        /// <summary>
        /// Additional files that appear along media files
        /// </summary>
        private static readonly HashSet<string> CompoundSidecars = new HashSet<string>(new string[]
            {".modd", ".moff", ".xmp", ".aae", ".thm", ".lrv", ".srt", ".cpi"}
            , StringComparer.OrdinalIgnoreCase);

        //===================================================================================================
        /// <summary>
        /// Files in the media group
        /// </summary>
        public IList<MediaFile> Files 
        { 
            get; 
            private set; 
        }

        //===================================================================================================
        /// <summary>
        /// Indicates if source is a drive or portable device
        /// </summary>
        internal bool FromDrive 
        {
            get; 
            private set;
        }

        //===================================================================================================
        /// <summary>
        /// The object that keeps information about the progress
        /// </summary>
        internal FolderProgress ProgressTracker
        {
            get;
            private set;
        }

        //===================================================================================================
        /// <summary>
        /// Constructs group of media files from list of files
        /// </summary>
        /// <param name="iFiles">The collection of files</param>
        /// <param name="bFilesFromDrive">Information if source is a drive</param>
        /// <returns>A collection of groups</returns>
        //===================================================================================================
        internal static IEnumerable<MediaGroup> ForImport(
            IEnumerable<MediaFile> iFiles, 
            bool bFilesFromDrive = false)
        {
            // The source has already read this directory. No second device scan is needed.
            List<MediaGroup> oGroups = GroupFiles(iFiles, bFilesFromDrive).ToList();

            // An empty folder has no main file from which to derive a progress label.
            if (oGroups.Count == 0)
            {
                return oGroups;
            }

            FolderProgress oProgress = new FolderProgress(
                oGroups[0].MainFile.SourceDirectory,
                oGroups.Sum(group => group.Files.Sum(FolderProgress.Weight))
            );

            // Workers handling separate groups in this folder contribute to the same progress counter.
            foreach (MediaGroup oGroup in oGroups)
            {
                oGroup.ProgressTracker = oProgress;
            }

            return oGroups;
        }

        //===================================================================================================
        /// <summary>
        /// The main file in a file group
        /// </summary>
        public MediaFile MainFile
        {
            get
            {
                return Files[0]; 
            }
        }

        //===================================================================================================
        /// <summary>
        /// Associates related files with the main file selected for naming and date lookup.
        /// </summary>
        /// <param name="iMembers">The members of the group</param>
        //===================================================================================================
        private MediaGroup(IEnumerable<MediaFile> iMembers)
        {
            // The first member determines the group's date.
            // Break equal priorities consistently across scans.
            Files = iMembers
                .OrderBy(Priority)
                .ThenBy(f => f.FileName, StringComparer.Ordinal)
                .ToList()
                .AsReadOnly();
        }


        //===================================================================================================
        /// <summary>
        /// Calculates priorities of media files for ordering
        /// </summary>
        /// <param name="oFile">Candidate for the main file of this group.</param>
        /// <returns>Lower ranks take precedence over higher ranks.</returns>
        //===================================================================================================
        private static int Priority(
            MediaFile oFile
            )
        {
            // Companions remain in the group but cannot supply its date or base name.
            int nRank;
            return s_oMediaPriorities.TryGetValue(Path.GetExtension(oFile.FileName), out nRank)
                ? nRank : int.MaxValue;
        }

        //===================================================================================================
        /// <summary>
        /// Derives the group name, accounting for sidecars such as Clip.MTS.modd.
        /// </summary>
        /// <param name="oFile">Source file whose original name determines group membership.</param>
        /// <returns></returns>
        //===================================================================================================
        private static string Stem(
            MediaFile oFile
            )
        {
            string strStem = Path.GetFileNameWithoutExtension(oFile.FileName);

            // For a name such as clip.mts.modd, strip both extensions
            // for grouping and restore them in Ending.
            if (CompoundSidecars.Contains(
                    Path.GetExtension(oFile.FileName)) &&
                    s_oMediaPriorities.ContainsKey(Path.GetExtension(strStem)))
            {
                strStem = Path.GetFileNameWithoutExtension(strStem);
            }

            return strStem;
        }

        //===================================================================================================
        /// <summary>
        /// Returns the file extension or compound sidecar suffix to append to the shared stem.
        /// </summary>
        /// <param name="oFile">The file for calculation</param>
        /// <returns>Suffix</returns>
        //===================================================================================================
        internal static string Ending(
            MediaFile oFile
            )
        {
            return oFile.FileName.Substring(Stem(oFile).Length);
        }

        //===================================================================================================
        /// <summary>
        /// Groups related media and sidecars by source and common file stem.
        /// </summary>
        /// <param name="files">Files to split</param>
        /// <param name="fromDrive">Information, if the files come from a drive</param>
        /// <returns>Groups of media files</returns>
        //===================================================================================================
        internal static IEnumerable<MediaGroup> GroupFiles(
            IEnumerable<MediaFile> files, 
            bool fromDrive = false
            )
        {
            IEnumerable<MediaFile> oValidFiles = files
                .Where(f => !String.IsNullOrEmpty(f.FileName) &&
                    f.FileName.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
                    Path.HasExtension(f.FileName) && 
                    Stem(f).Length > 0);

            // History can include many devices and directories. Never join their groups.
            // Include both the source device and parent path so equal stems
            // in different albums stay separate.
            foreach (var group in oValidFiles
                .GroupBy(f => new 
                    { 
                        f.SourceDeviceId, 
                        f.SourceDirectory, 
                        Name = Stem(f).ToUpperInvariant() 
                    }))
            {
                MediaGroup oResult = new MediaGroup(group)
                {
                    FromDrive = fromDrive
                };

                // A recognized main file admits companions even with vendor-specific extensions.
                if (s_oMediaPriorities.ContainsKey(Path.GetExtension(oResult.MainFile.FileName)))
                {
                    yield return oResult;
                }
            }
        }
    }
}

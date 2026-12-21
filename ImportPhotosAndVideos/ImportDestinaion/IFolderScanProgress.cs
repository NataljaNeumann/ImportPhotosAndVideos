using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Receives notifications when enumeration of a source folder begins or ends.
    /// </summary>
    //*******************************************************************************************************
    internal interface IFolderScanProgress
    {
        //===================================================================================================
        /// <summary>
        /// An empty path denotes the device root. A nonempty path identifies the folder being scanned.
        /// Null when enumeration and grouping are complete.
        /// </summary>
        /// <remarks>Clear the path in a finally block so a failed scan cannot mask copy progress.</remarks>
        string ScanningFolder { set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    //*******************************************************************************************************
    /// <summary>
    /// Pairs the property set GUID with an identifier scoped to that property set.
    /// </summary>
    //*******************************************************************************************************
    [StructLayout(LayoutKind.Sequential)]
    public struct _tagpropertykey
    {
        public Guid fmtid; // Format ID (GUID)
        public int pid;    // Property ID (integer)

        //===================================================================================================
        /// <summary>
        /// Creates the pair passed to the native property accessors.
        /// </summary>
        /// <param name="formatId">GUID shared by properties in the same set.</param>
        /// <param name="propertyId">Numeric identifier within that set.</param>
        //===================================================================================================
        public _tagpropertykey(Guid formatId, int propertyId)
        {
            this.fmtid = formatId;
            this.pid = propertyId;
        }

        //===================================================================================================
        /// <summary>
        /// Formats the property set GUID and numeric identifier for display.
        /// </summary>
        //===================================================================================================
        public override string ToString()
        {
            return string.Format(
                Properties.Resources.PropertyKeyDescription,
                fmtid,
                pid);
        }
    }
}

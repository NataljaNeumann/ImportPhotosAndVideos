using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    [StructLayout(LayoutKind.Sequential)]
    public struct _tagpropertykey
    {
        public Guid fmtid; // Format ID (GUID)
        public int pid;    // Property ID (integer)

        public _tagpropertykey(Guid formatId, int propertyId)
        {
            this.fmtid = formatId;
            this.pid = propertyId;
        }

        public override string ToString()
        {
            return "Format ID: "+fmtid+", Property ID: "+pid;
        }
    }
}

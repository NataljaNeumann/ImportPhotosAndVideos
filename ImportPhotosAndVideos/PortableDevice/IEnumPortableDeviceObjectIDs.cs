using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos
{
    [ComImport]
    [Guid("10ECE955-CF41-4728-BFA0-41EEDF1BBF19")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IEnumPortableDeviceObjectIDs
    {
        void Next(
            uint cObjects,
            [MarshalAs(UnmanagedType.LPWStr)] out string objectID,
            out uint fetched);

        void Skip(uint cObjects);

        void Reset();

        void Clone(out IEnumPortableDeviceObjectIDs enumObjectIDs);
    }
}

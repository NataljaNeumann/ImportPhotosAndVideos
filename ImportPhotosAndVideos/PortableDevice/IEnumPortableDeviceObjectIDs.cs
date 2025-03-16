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
            [In] uint cObjects,
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder objectID,
            [Out] out uint fetched);

        void Skip([In] uint cObjects);

        void Reset();

        void Clone([Out] out IEnumPortableDeviceObjectIDs enumObjectIDs);
    }
}

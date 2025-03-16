using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos
{
    [ComImport]
    [Guid("6A96ED84-7C73-4480-9938-BF5AF477D426")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceContent
    {
        void EnumObjects(
            uint flags,
            [In, MarshalAs(UnmanagedType.LPWStr)] string parentObjectID,
            IntPtr filter,
            out IEnumPortableDeviceObjectIDs enumObjectIDs);

        void Properties(out IntPtr properties);

        void Transfer(out IntPtr resources);

        void CreateObjectWithPropertiesOnly(IntPtr objectProperties, out string objectID);

        void CreateObjectWithPropertiesAndData(
            IntPtr objectProperties,
            out IntPtr dataStream,
            ref uint optimalWriteBufferSize,
            out string objectID);

        void Delete(uint options, IntPtr objectIDs, out IntPtr failedObjectIDs);

        void GetObjectIDsFromPersistentUniqueIDs(
            IntPtr persistentUniqueIDs,
            out IntPtr objectIDs);

        void Cancel();
    }
}

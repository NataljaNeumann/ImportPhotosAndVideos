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
            [In] PortableDevice.IPortableDeviceValues filter,
            out IEnumPortableDeviceObjectIDs enumObjectIDs);

        void Properties(
            [Out] out ImportPhotosAndVideos.PortableDevice.IPortableDeviceProperties properties);

        void Transfer(
            [Out] out ImportPhotosAndVideos.PortableDevice.IPortableDeviceResources resources);

        void CreateObjectWithPropertiesOnly(
            [In] ImportPhotosAndVideos.PortableDevice.IPortableDeviceValues objectProperties, 
            [In, Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder objectID);

        void CreateObjectWithPropertiesAndData(
            [In] ImportPhotosAndVideos.PortableDevice.IPortableDeviceValues objectProperties,
            [Out] out PortableDevice.IStream dataStream,
            [In, Out] ref uint optimalWriteBufferSize,
            [In, Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder objectID);

        void Delete(
            [In] uint options, 
            [In] PortableDevice.IPortableDevicePropVariantCollection objectIDs,
            [In, Out] ref PortableDevice.IPortableDevicePropVariantCollection failedObjectIDs);

        void GetObjectIDsFromPersistentUniqueIDs(
            [In] PortableDevice.IPortableDevicePropVariantCollection persistentUniqueIDs,
            [Out] out PortableDevice.IPortableDevicePropVariantCollection objectIDs);

        void Cancel();
    }
}

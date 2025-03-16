using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{

    [ComImport]
    [Guid("7F6D695C-03DF-4439-A809-59266BEEE3A6")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceProperties
    {
        void GetSupportedProperties(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [Out] out IPortableDeviceKeyCollection ppKeys);

        void GetPropertyAttributes(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] ref _tagpropertykey key,
            [Out] out IPortableDeviceValues ppAttributes);

        void GetValues(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] IPortableDeviceKeyCollection pKeys,
            [Out] out IPortableDeviceValues ppValues);

        void SetValues(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] IPortableDeviceValues pValues,
            [Out] out IPortableDeviceValues ppResults);

        void Delete(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] IPortableDeviceKeyCollection pKeys);

        void Cancel();
    }
}

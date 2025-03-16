using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImportPhotosAndVideos.PortableDevice
{
    using System;
    using System.Runtime.InteropServices;
    using PortableDeviceApiLib;

    [ComImport]
    [Guid("10ECE955-CF41-4728-BFA0-41EEDF1BBF19")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceResources
    {
        void GetSupportedResources(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [Out] out IPortableDeviceKeyCollection ppKeys
        );

        void GetResourceAttributes(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] ref _tagpropertykey key,
            [Out] out IPortableDeviceValues ppResourceAttributes
        );

        void GetStream(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] ref _tagpropertykey key,
            [In] uint mode,
            [Out] out uint pOptimalBufferSize,
            [Out] out IStream ppStream
        );

        void Delete(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] ref _tagpropertykey key
        );

        void Cancel();
    }
}

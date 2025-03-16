using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos
{
    [ComImport]
    [Guid("625E2DF8-6392-4CF0-9AD1-3CFA5F17775C")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDevice
    {
        void Open(
            [In, MarshalAs(UnmanagedType.LPWStr)] string deviceID, 
            IntPtr clientInfo
            );

        void Close();

        void GetContent(
            [Out] out IPortableDeviceContent content);

        void GetCapabilities(
            [Out] out ImportPhotosAndVideos.PortableDevice.IPortableDeviceCapabilities capabilities);

        void Cancel();

        void GetPnPDeviceID(
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pnpDeviceID, 
            ref uint cchPnPDeviceID
            );
    }
}

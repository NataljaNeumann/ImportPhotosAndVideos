using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos
{
    [ComImport]
    [Guid("728A21C5-3D9E-48D7-9810-864848F0F404")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDevice
    {
        void Open([In, MarshalAs(UnmanagedType.LPWStr)] string deviceID, IntPtr clientInfo);

        void Close();

        void GetContent(out IPortableDeviceContent content);

        void GetCapabilities(out IntPtr capabilities);

        void Cancel();

        void GetPnPDeviceID([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pnpDeviceID, ref uint cchPnPDeviceID);
    }
}

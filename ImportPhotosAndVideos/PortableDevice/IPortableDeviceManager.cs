using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos
{
    [ComImport]
    [Guid("A1567595-4C2F-4574-A6FA-ECEF917B9A40")] // IID for IPortableDeviceManager
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPortableDeviceManager
    {
        void GetDevices(
            [Out, MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] pPnPDeviceIDs,
            ref uint pcPnPDeviceIDs);

        void RefreshDeviceList();

        void GetDeviceFriendlyName(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPnPDeviceID,
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pDeviceFriendlyName,
            ref uint pcchDeviceFriendlyName);

        void GetDeviceDescription(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPnPDeviceID,
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pDeviceDescription,
            ref uint pcchDeviceDescription);

        void GetDeviceManufacturer(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPnPDeviceID,
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pDeviceManufacturer,
            ref uint pcchDeviceManufacturer);

        void GetDeviceProperty(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPnPDeviceID,
            [MarshalAs(UnmanagedType.LPWStr)] string pszDevicePropertyName,
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pDeviceProperty,
            ref uint pcchDeviceProperty);

        void GetPrivateDevices(
            [Out, MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] pPnPDeviceIDs,
            ref uint pcPnPDeviceIDs);
    }

}

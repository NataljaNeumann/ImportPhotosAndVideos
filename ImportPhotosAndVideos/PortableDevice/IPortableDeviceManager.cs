using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    /// <summary>Discovers WPD device IDs and resolves display metadata before opening a session.</summary>
    [ComImport]
    [Guid("A1567595-4C2F-4574-A6FA-ECEF917B9A40")] // IID for IPortableDeviceManager
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPortableDeviceManager
    {
        // Pass a null array to obtain the count, then allocate that many slots for the second call.
        /// <summary>Enumerates connected public WPD devices.</summary>
        /// <param name="pPnPDeviceIDs">Receives the Plug and Play IDs, or null to query the count.</param>
        /// <param name="pcPnPDeviceIDs">Array capacity on input and number of device IDs on output.</param>
        void GetDevices(
            [Out, MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 1)] string[] pPnPDeviceIDs,
            ref uint pcPnPDeviceIDs);

        /// <summary>Refreshes the cached list after devices are attached or removed.</summary>
        void RefreshDeviceList();

        // Query the required character count before allocating the friendly name buffer.
        /// <summary>Retrieves the device name intended for display.</summary>
        /// <param name="pszPnPDeviceID">Plug and Play identifier of the device.</param>
        /// <param name="pDeviceFriendlyName">Buffer for the friendly name, or null to query its size.</param>
        /// <param name="pcchDeviceFriendlyName">Buffer capacity and required length in characters, including the terminator.</param>
        void GetDeviceFriendlyName(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPnPDeviceID,
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pDeviceFriendlyName,
            ref uint pcchDeviceFriendlyName);

        /// <summary>Retrieves the description reported for a device.</summary>
        /// <param name="pszPnPDeviceID">Plug and Play identifier of the device.</param>
        /// <param name="pDeviceDescription">Buffer for the description, or null to query its size.</param>
        /// <param name="pcchDeviceDescription">Buffer capacity and required length in characters, including the terminator.</param>
        void GetDeviceDescription(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPnPDeviceID,
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pDeviceDescription,
            ref uint pcchDeviceDescription);

        /// <summary>Retrieves the manufacturer name reported for a device.</summary>
        /// <param name="pszPnPDeviceID">Plug and Play identifier of the device.</param>
        /// <param name="pDeviceManufacturer">Buffer for the manufacturer, or null to query its size.</param>
        /// <param name="pcchDeviceManufacturer">Buffer capacity and required length in characters, including the terminator.</param>
        void GetDeviceManufacturer(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPnPDeviceID,
            [Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pDeviceManufacturer,
            ref uint pcchDeviceManufacturer);

        /// <summary>Reads a named property from the device manager.</summary>
        /// <param name="pszPnPDeviceID">Plug and Play identifier of the device.</param>
        /// <param name="pszDevicePropertyName">Name of the device property.</param>
        /// <param name="data">Buffer for the raw property data.</param>
        /// <param name="byteCount">Buffer capacity on input and property size in bytes on output.</param>
        /// <param name="type">Receives the registry type of the property data.</param>
        void GetDeviceProperty(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPnPDeviceID,
            [MarshalAs(UnmanagedType.LPWStr)] string pszDevicePropertyName,
            [Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 3)] byte[] data,
            ref uint byteCount,
            out uint type);

        // Private devices are enumerated separately from the list used by the source selector.
        /// <summary>Enumerates devices registered for private access.</summary>
        /// <param name="pPnPDeviceIDs">Receives private device IDs, or null to query the count.</param>
        /// <param name="pcPnPDeviceIDs">Array capacity on input and number of device IDs on output.</param>
        void GetPrivateDevices(
            [Out, MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 1)] string[] pPnPDeviceIDs,
            ref uint pcPnPDeviceIDs);
    }

}

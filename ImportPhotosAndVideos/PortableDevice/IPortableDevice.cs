using System;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    /// <summary>Represents a WPD session opened with the Plug and Play identifier of a device.</summary>
    [ComImport]
    [Guid("625E2DF8-6392-4CF0-9AD1-3CFA5F17775C")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDevice
    {
        // Keep the native method order from PortableDeviceApi.h, including unused slots.
        /// <summary>Opens a WPD session for a connected device.</summary>
        /// <param name="deviceID">Plug and Play device identifier from the device manager.</param>
        /// <param name="clientInfo">Client identification and requested access settings.</param>
        void Open(
            [MarshalAs(UnmanagedType.LPWStr)] string deviceID,
            IPortableDeviceValues clientInfo);

        /// <summary>Sends a WPD command to the open device.</summary>
        /// <param name="flags">Command dispatch flags.</param>
        /// <param name="parameters">Command identifier and input arguments.</param>
        /// <param name="results">Receives the command status and output values.</param>
        void SendCommand(
            uint flags,
            IPortableDeviceValues parameters,
            out IPortableDeviceValues results);

        /// <summary>Obtains access to the device object hierarchy.</summary>
        /// <param name="content">Receives the content interface for this session.</param>
        void Content(out IPortableDeviceContent content);

        /// <summary>Opens the capability query interface for this device.</summary>
        /// <param name="capabilities">Receives the interface for inspecting supported operations and formats.</param>
        void Capabilities(out IPortableDeviceCapabilities capabilities);

        /// <summary>Cancels pending operations on this device session.</summary>
        void Cancel();

        /// <summary>Closes the connection to the device.</summary>
        void Close();

        // The callback pointer must implement IPortableDeviceEventCallback.
        /// <summary>Registers a callback for device events.</summary>
        /// <param name="flags">Event subscription flags.</param>
        /// <param name="callback">Pointer to the COM event callback.</param>
        /// <param name="parameters">Additional subscription parameters.</param>
        /// <param name="cookie">Receives the token needed to cancel this subscription.</param>
        void Advise(
            uint flags,
            IntPtr callback,
            IPortableDeviceValues parameters,
            [MarshalAs(UnmanagedType.LPWStr)] out string cookie);

        /// <summary>Unregisters a device event callback.</summary>
        /// <param name="cookie">Subscription token returned by Advise.</param>
        void Unadvise([MarshalAs(UnmanagedType.LPWStr)] string cookie);

        /// <summary>Retrieves the Plug and Play identifier of the open device.</summary>
        /// <param name="deviceID">Receives the device identifier used to open the session.</param>
        void GetPnPDeviceID([MarshalAs(UnmanagedType.LPWStr)] out string deviceID);
    }
}

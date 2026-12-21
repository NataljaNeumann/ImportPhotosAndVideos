using System;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    /// <summary>Provides access to the binary resources associated with a device object.</summary>
    [ComImport]
    [Guid("FD8878AC-D841-4D17-891C-E6829CDB6934")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceResources
    {
        /// <summary>Lists the binary resources exposed by a device object.</summary>
        /// <param name="objectID">Session ID of the object to inspect.</param>
        /// <param name="ppKeys">Receives the supported resource keys.</param>
        void GetSupportedResources(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [Out] out IPortableDeviceKeyCollection ppKeys
        );

        /// <summary>Queries the attributes of one binary resource.</summary>
        /// <param name="objectID">Session ID of the containing object.</param>
        /// <param name="key">Key identifying the resource.</param>
        /// <param name="ppResourceAttributes">Receives the resource metadata and access flags.</param>
        void GetResourceAttributes(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] ref _tagpropertykey key,
            [Out] out IPortableDeviceValues ppResourceAttributes
        );

        /// <summary>Opens one binary resource of the selected object.</summary>
        /// <param name="objectID">Identifier in the open device session.</param>
        /// <param name="key">Resource key, for example the default file content.</param>
        /// <param name="mode">Requested storage access flags.</param>
        /// <param name="pOptimalBufferSize">Transfer size suggested by the driver, in bytes.</param>
        /// <param name="ppStream">Stream to release when the transfer finishes.</param>
        void GetStream(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] ref _tagpropertykey key,
            [In] uint mode,
            [Out] out uint pOptimalBufferSize,
            [Out] out System.Runtime.InteropServices.ComTypes.IStream ppStream
        );

        /// <summary>Deletes selected resources from a device object.</summary>
        /// <param name="objectID">Session ID of the containing object.</param>
        /// <param name="keys">Keys of the resources to remove.</param>
        void Delete(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] IPortableDeviceKeyCollection keys
        );

        /// <summary>Cancels an outstanding resource operation.</summary>
        void Cancel();

        /// <summary>Starts writing a new binary resource on a device object.</summary>
        /// <param name="attributes">Attributes identifying the object and resource to create.</param>
        /// <param name="data">Receives the writable resource stream.</param>
        /// <param name="optimalWriteBufferSize">Receives the recommended write size in bytes.</param>
        /// <param name="cookie">Receives the token identifying the creation request.</param>
        void CreateResource(
            IPortableDeviceValues attributes,
            out System.Runtime.InteropServices.ComTypes.IStream data,
            out uint optimalWriteBufferSize,
            [MarshalAs(UnmanagedType.LPWStr)] out string cookie);
    }
}

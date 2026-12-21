using System;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    /// <summary>Exposes the device object tree, its metadata and its resource streams.</summary>
    [ComImport]
    [Guid("6A96ED84-7C73-4480-9938-BF5AF477D426")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceContent
    {
        /// <summary>Starts enumeration of the immediate children of one object.</summary>
        /// <param name="flags">Enumeration flags supplied to WPD.</param>
        /// <param name="parentObjectID">Parent identifier, or DEVICE for the root.</param>
        /// <param name="filter">Optional object property filter.</param>
        /// <param name="enumObjectIDs">Enumerator for this level of the tree.</param>
        void EnumObjects(
            uint flags,
            [In, MarshalAs(UnmanagedType.LPWStr)] string parentObjectID,
            [In] IPortableDeviceValues filter,
            out IEnumPortableDeviceObjectIDs enumObjectIDs);

        /// <summary>Opens the interface for reading and updating object metadata.</summary>
        /// <param name="properties">Receives the property access interface.</param>
        void Properties(
            [Out] out IPortableDeviceProperties properties);

        /// <summary>Opens the interface for transferring binary resources.</summary>
        /// <param name="resources">Receives the resource access interface.</param>
        void Transfer(
            [Out] out IPortableDeviceResources resources);

        /// <summary>Creates an object whose properties fully describe its contents.</summary>
        /// <param name="objectProperties">Initial properties including the parent object ID.</param>
        /// <param name="objectID">Receives the new object ID.</param>
        void CreateObjectWithPropertiesOnly(
            [In] IPortableDeviceValues objectProperties,
            [Out, MarshalAs(UnmanagedType.LPWStr)] out string objectID);

        // Creation with data returns a writable stream and the transfer size recommended by the driver.
        /// <summary>Starts creating an object whose payload is supplied through a stream.</summary>
        /// <param name="objectProperties">Initial properties of the object.</param>
        /// <param name="dataStream">Receives the stream to write and commit.</param>
        /// <param name="optimalWriteBufferSize">Receives the recommended write size in bytes.</param>
        /// <param name="cookie">Receives the token identifying the creation request.</param>
        void CreateObjectWithPropertiesAndData(
            [In] IPortableDeviceValues objectProperties,
            [Out] out System.Runtime.InteropServices.ComTypes.IStream dataStream,
            [Out] out uint optimalWriteBufferSize,
            [Out, MarshalAs(UnmanagedType.LPWStr)] out string cookie);

        /// <summary>Requests deletion of the selected objects.</summary>
        /// <param name="options">Deletion mode controlling how child objects are handled.</param>
        /// <param name="objectIDs">Object IDs selected for deletion.</param>
        /// <param name="results">Receives the status for each requested deletion.</param>
        void Delete(
            [In] uint options,
            [In] IPortableDevicePropVariantCollection objectIDs,
            [Out] out IPortableDevicePropVariantCollection results);

        // Resolve persistent identifiers again when a device is reopened in another session.
        /// <summary>Resolves persistent identifiers to object IDs valid in this session.</summary>
        /// <param name="persistentUniqueIDs">Persistent identifiers to resolve.</param>
        /// <param name="objectIDs">Receives the corresponding session object IDs.</param>
        void GetObjectIDsFromPersistentUniqueIDs(
            [In] IPortableDevicePropVariantCollection persistentUniqueIDs,
            [Out] out IPortableDevicePropVariantCollection objectIDs);

        /// <summary>Cancels an outstanding content operation.</summary>
        void Cancel();

        /// <summary>Moves selected objects to another folder on the device.</summary>
        /// <param name="objectIDs">IDs of the objects to move.</param>
        /// <param name="destinationFolderID">ID of the receiving folder.</param>
        /// <param name="results">Receives the status of each move.</param>
        void Move(
            IPortableDevicePropVariantCollection objectIDs,
            [MarshalAs(UnmanagedType.LPWStr)] string destinationFolderID,
            out IPortableDevicePropVariantCollection results);

        /// <summary>Copies selected objects into a device folder.</summary>
        /// <param name="objectIDs">IDs of the objects to copy.</param>
        /// <param name="destinationFolderID">ID of the receiving folder.</param>
        /// <param name="results">Receives the status of each copy.</param>
        void Copy(
            IPortableDevicePropVariantCollection objectIDs,
            [MarshalAs(UnmanagedType.LPWStr)] string destinationFolderID,
            out IPortableDevicePropVariantCollection results);
    }
}

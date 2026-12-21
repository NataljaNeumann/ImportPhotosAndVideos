using System;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    /// <summary>Enumerates the child object IDs returned for one portable device folder.</summary>
    [ComImport]
    [Guid("10ECE955-CF41-4728-BFA0-41EEDF1BBF19")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IEnumPortableDeviceObjectIDs
    {
        /// <summary>Advances the enumeration and reports how many object IDs were available.</summary>
        /// <param name="cObjects">Requested number of objects.</param>
        /// <param name="objectID">Buffer for the returned identifier.</param>
        /// <param name="fetched">Actual count, zero when enumeration is exhausted.</param>
        void Next(
            [In] uint cObjects,
            [Out, MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 0)] string[] objectID,
            [Out] out uint fetched);

        /// <summary>Advances the cursor without returning the skipped object IDs.</summary>
        /// <param name="cObjects">Number of object IDs to skip.</param>
        void Skip([In] uint cObjects);

        /// <summary>Returns the cursor to the beginning of the enumeration.</summary>
        void Reset();

        /// <summary>Creates an independent enumerator at the current position.</summary>
        /// <param name="enumObjectIDs">Receives the copied enumerator.</param>
        void Clone([Out] out IEnumPortableDeviceObjectIDs enumObjectIDs);

        /// <summary>Cancels an outstanding enumeration request.</summary>
        void Cancel();
    }
}

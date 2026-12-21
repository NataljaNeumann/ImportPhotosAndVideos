using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    /// <summary>Maps the native PROPVARIANT header and its overlapping payload fields.</summary>
    [StructLayout(LayoutKind.Explicit)]
    public struct PROPVARIANT
    {
        [FieldOffset(0)] public short vt;  // Value type
        [FieldOffset(2)] public short wReserved1;
        [FieldOffset(4)] public short wReserved2;
        [FieldOffset(6)] public short wReserved3;
        // The type tag at offset zero selects which interpretation of the payload at offset eight is valid.
        [FieldOffset(8)] public double date;
        [FieldOffset(8)] public long fileTime;
        [FieldOffset(8)] public int error;
        // The largest union member is a counted array (16 bytes on x64, 8 on x86).
        [FieldOffset(8)] private CountedArray array;

        // Including a count and a pointer lets the runtime account for pointer alignment on 64-bit Windows.
        /// <summary>Models the count and aligned pointer of a native PROPVARIANT array member.</summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct CountedArray
        {
            public uint count;
            public IntPtr elements;
        }

        // Release any native allocation owned by a returned variant after consuming its value.
        /// <summary>Frees storage owned by a native property variant and resets its type.</summary>
        /// <param name="value">Variant to clear after consuming its payload.</param>
        [DllImport("ole32.dll")]
        public static extern int PropVariantClear(ref PROPVARIANT value);
        [FieldOffset(8)] public IntPtr data;  // Pointer to the actual data
    }



    /// <summary>Represents a WPD list of values, each carrying its own native type tag.</summary>
    [ComImport]
    [Guid("89b2e422-4f1b-4316-bcef-a44afea83eb3")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDevicePropVariantCollection
    {
        /// <summary>Counts the property variants in this collection.</summary>
        /// <param name="pcElems">Receives the number of variants.</param>
        void GetCount(
            [Out] out uint pcElems
        );

        /// <summary>Retrieves a copy of the variant at the specified position.</summary>
        /// <param name="dwIndex">Zero-based variant index.</param>
        /// <param name="pValue">Receives the copied variant to clear after use.</param>
        void GetAt(
            [In] uint dwIndex,
            [Out] out PROPVARIANT pValue

        );

        // Adding a variant preserves its type tag. The caller still owns the original variant.
        /// <summary>Appends a copy of a native variant.</summary>
        /// <param name="pValue">Source variant retained by the caller.</param>
        void Add(
            [In] ref PROPVARIANT pValue
        );

        // VARTYPE is a 16-bit value. These slots precede Clear and RemoveAt.
        /// <summary>Queries the native type of the collection elements.</summary>
        /// <param name="type">Receives the VARTYPE code.</param>
        void GetType(out ushort type);

        /// <summary>Converts the collection elements to the requested native type.</summary>
        /// <param name="type">Target VARTYPE code.</param>
        void ChangeType(ushort type);

        /// <summary>Removes all variants from the collection.</summary>
        void Clear();

        /// <summary>Removes the variant at a given position.</summary>
        /// <param name="dwIndex">Zero-based index of the variant to remove.</param>
        void RemoveAt(
            [In] uint dwIndex
        );
    }

    /* example
    // Add a PROPVARIANT to the collection
    PROPVARIANT variant = new PROPVARIANT();
    variant.vt = 31; // For example, VT_LPWSTR (wide string type)
    // Set the data for the variant (e.g., a string or other type)
    collection.Add(ref variant);

    // Retrieve the count of elements
    uint count;
    collection.GetCount(out count);
    Console.WriteLine($"Number of elements: {count}");

    // Retrieve an element at index 0
    PROPVARIANT retrievedVariant;
    collection.GetAt(0, out retrievedVariant);
    Console.WriteLine($"Retrieved variant type: {retrievedVariant.vt}");

    // Remove the element
    collection.RemoveAt(0);

    // Clear the collection
    collection.Clear();
     */
}

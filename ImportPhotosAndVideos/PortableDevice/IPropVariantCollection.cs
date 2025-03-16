using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    [StructLayout(LayoutKind.Explicit)]
    public struct PROPVARIANT
    {
        [FieldOffset(0)] public short vt;  // Value type
        [FieldOffset(2)] public short wReserved1;
        [FieldOffset(4)] public short wReserved2;
        [FieldOffset(6)] public short wReserved3;
        [FieldOffset(8)] public IntPtr data;  // Pointer to the actual data
    }



    [ComImport]
    [Guid("89b2e422-4f1b-4316-bcef-a44afaea83eb")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDevicePropVariantCollection
    {
        void GetCount(
            [Out] out uint pcElems
        );

        void GetAt(
            [In] uint dwIndex,
            [Out] out PROPVARIANT pValue

        );

        void Add(
            [In] ref PROPVARIANT pValue
        );

        void Clear();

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

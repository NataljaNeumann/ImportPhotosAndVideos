using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{

    /// <summary>Stores typed WPD values indexed by a property set GUID and property identifier.</summary>
    [ComImport]
    [Guid("6848f6f2-3155-4f86-b6f5-263eeeab3143")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceValues
    {
        /// <summary>Counts the key and value pairs stored in this property bag.</summary>
        /// <param name="pcValues">Receives the number of entries.</param>
        void GetCount(
            [Out] out uint pcValues
        );

        // Enumeration yields both the key and its variant. Check the type tag before interpreting the payload.
        /// <summary>Retrieves a property and its native value by position.</summary>
        /// <param name="index">Zero-based entry index.</param>
        /// <param name="pKey">Receives the property key.</param>
        /// <param name="pValue">Receives the tagged value, which the caller must clear after use.</param>
        void GetAt(
            [In] uint index,
            [Out] out _tagpropertykey pKey,
            [Out] out PROPVARIANT pValue
        );

        /// <summary>Sets the native PROPVARIANT associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="value">New native PROPVARIANT to store.</param>
        void SetValue(
            [In] ref _tagpropertykey key,
            [In] ref PROPVARIANT value
        );

        /// <summary>Reads the native PROPVARIANT associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="pValue">Receives the native PROPVARIANT, which the caller must clear after use.</param>
        void GetValue(
            [In] ref _tagpropertykey key,
            [Out] out PROPVARIANT pValue
        );

        // Use the typed accessors when the property definition fixes the native value type.
        /// <summary>Sets the Unicode string associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="Value">New Unicode string to store.</param>
        void SetStringValue(
            [In] ref _tagpropertykey key,
            [In, MarshalAs(UnmanagedType.LPWStr)] string Value
        );

        /// <summary>Reads the Unicode string associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="pValue">Receives the Unicode string.</param>
        void GetStringValue(
            [In] ref _tagpropertykey key,
            [Out, MarshalAs(UnmanagedType.LPWStr)] out string pValue
        );

        // Keep the signed and unsigned 32-bit accessors in their native COM slot order.
        /// <summary>Sets the 32-bit unsigned integer associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="Value">New 32-bit unsigned integer to store.</param>
        void SetUnsignedIntegerValue(
            [In] ref _tagpropertykey key,
            [In] uint Value
        );

        /// <summary>Reads the 32-bit unsigned integer associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="pValue">Receives the 32-bit unsigned integer.</param>
        void GetUnsignedIntegerValue(
            [In] ref _tagpropertykey key,
            [Out] out uint pValue
        );

        /// <summary>Sets the 32-bit signed integer associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="Value">New 32-bit signed integer to store.</param>
        void SetSignedIntegerValue(
            [In] ref _tagpropertykey key,
            [In] int Value
        );

        /// <summary>Reads the 32-bit signed integer associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="pValue">Receives the 32-bit signed integer.</param>
        void GetSignedIntegerValue(
            [In] ref _tagpropertykey key,
            [Out] out int pValue
        );

        // Object sizes can exceed 4 GiB. Reading them through a 32-bit accessor would lose information.
        /// <summary>Sets the 64-bit unsigned integer associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="Value">New 64-bit unsigned integer to store.</param>
        void SetUnsignedLargeIntegerValue(
            [In] ref _tagpropertykey key,
            [In] ulong Value
        );

        /// <summary>Reads the 64-bit unsigned integer associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="pValue">Receives the 64-bit unsigned integer.</param>
        void GetUnsignedLargeIntegerValue(
            [In] ref _tagpropertykey key,
            [Out] out ulong pValue
        );

        /// <summary>Sets the 64-bit signed integer associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="value">New 64-bit signed integer to store.</param>
        void SetSignedLargeIntegerValue(
            [In] ref _tagpropertykey key,
            [In] long value);

        /// <summary>Reads the 64-bit signed integer associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="value">Receives the 64-bit signed integer.</param>
        void GetSignedLargeIntegerValue(
            [In] ref _tagpropertykey key,
            [Out] out long value);

        /// <summary>Sets the single-precision floating-point number associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="value">New single-precision floating-point number to store.</param>
        void SetFloatValue(
            [In] ref _tagpropertykey key,
            [In] float value);

        /// <summary>Reads the single-precision floating-point number associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="value">Receives the single-precision floating-point number.</param>
        void GetFloatValue(
            [In] ref _tagpropertykey key,
            [Out] out float value);

        // A property can carry its own error code even when the request for the value collection succeeded.
        /// <summary>Sets the HRESULT error code associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="Value">New HRESULT error code to store.</param>
        void SetErrorValue(
            [In] ref _tagpropertykey key,
            [In] int Value
        );

        /// <summary>Reads the HRESULT error code associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="pValue">Receives the HRESULT error code.</param>
        void GetErrorValue(
            [In] ref _tagpropertykey key,
            [Out] out int pValue
        );

        // The first key selects an entry. The second key is itself the value stored in that entry.
        /// <summary>Sets the WPD property key associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="Value">New WPD property key to store.</param>
        void SetKeyValue(
            [In] ref _tagpropertykey key,
            [In] ref _tagpropertykey Value
        );

        /// <summary>Reads the WPD property key associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="pValue">Receives the WPD property key.</param>
        void GetKeyValue(
            [In] ref _tagpropertykey key,
            [Out] out _tagpropertykey pValue
        );

        /// <summary>Sets the Boolean value associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="Value">New Boolean value to store.</param>
        void SetBoolValue(
            [In] ref _tagpropertykey key,
            [In, MarshalAs(UnmanagedType.Bool)] bool Value
        );

        /// <summary>Reads the Boolean value associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="pValue">Receives the Boolean value.</param>
        void GetBoolValue(
            [In] ref _tagpropertykey key,
            [Out, MarshalAs(UnmanagedType.Bool)] out bool pValue
        );

        // Interface values retain COM references. Account for them separately from scalar values.
        /// <summary>Sets the COM interface reference associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="pUnk">New COM interface reference to store.</param>
        void SetIUnknownValue(
            [In] ref _tagpropertykey key,
            [In, MarshalAs(UnmanagedType.IUnknown)] object pUnk
        );

        /// <summary>Reads the COM interface reference associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="ppUnk">Receives the COM interface reference.</param>
        void GetIUnknownValue(
            [In] ref _tagpropertykey key,
            [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppUnk
        );

        /// <summary>Sets the GUID associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="Value">New GUID to store.</param>
        void SetGuidValue(
            [In] ref _tagpropertykey key,
            [In] ref Guid Value
        );

        /// <summary>Reads the GUID associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="pValue">Receives the GUID.</param>
        void GetGuidValue(
            [In] ref _tagpropertykey key,
            [Out] out Guid pValue
        );

        /// <summary>Stores binary data under a property key.</summary>
        /// <param name="key">Key identifying the binary property.</param>
        /// <param name="buffer">Source bytes to copy into the property bag.</param>
        /// <param name="length">Number of bytes to copy.</param>
        void SetBufferValue(
            [In] ref _tagpropertykey key,
            [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] buffer,
            uint length);

        // The caller must release the returned buffer with Marshal.FreeCoTaskMem.
        /// <summary>Retrieves the binary data associated with a property key.</summary>
        /// <param name="key">Key identifying the binary property.</param>
        /// <param name="buffer">Receives a native buffer to release with Marshal.FreeCoTaskMem.</param>
        /// <param name="length">Receives the buffer size in bytes.</param>
        void GetBufferValue(
            [In] ref _tagpropertykey key,
            out IntPtr buffer,
            out uint length);

        /// <summary>Sets the nested property bag associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="value">New nested property bag to store.</param>
        void SetIPortableDeviceValuesValue(
            [In] ref _tagpropertykey key,
            [In] IPortableDeviceValues value);

        /// <summary>Reads the nested property bag associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="value">Receives the nested property bag.</param>
        void GetIPortableDeviceValuesValue(
            [In] ref _tagpropertykey key,
            [Out] out IPortableDeviceValues value);

        /// <summary>Sets the collection of property variants associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="value">New collection of property variants to store.</param>
        void SetIPortableDevicePropVariantCollectionValue(
            [In] ref _tagpropertykey key,
            [In] IPortableDevicePropVariantCollection value);

        /// <summary>Reads the collection of property variants associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="value">Receives the collection of property variants.</param>
        void GetIPortableDevicePropVariantCollectionValue(
            [In] ref _tagpropertykey key,
            [Out] out IPortableDevicePropVariantCollection value);

        /// <summary>Sets the collection of property keys associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="value">New collection of property keys to store.</param>
        void SetIPortableDeviceKeyCollectionValue(
            [In] ref _tagpropertykey key,
            [In] IPortableDeviceKeyCollection value);

        /// <summary>Reads the collection of property keys associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="value">Receives the collection of property keys.</param>
        void GetIPortableDeviceKeyCollectionValue(
            [In] ref _tagpropertykey key,
            [Out] out IPortableDeviceKeyCollection value);

        /// <summary>Sets the collection of property bags associated with a property key.</summary>
        /// <param name="key">Key identifying the property to update.</param>
        /// <param name="value">New collection of property bags to store.</param>
        void SetIPortableDeviceValuesCollectionValue(
            [In] ref _tagpropertykey key,
            [In] IPortableDeviceValuesCollection value);

        /// <summary>Reads the collection of property bags associated with a property key.</summary>
        /// <param name="key">Key identifying the property to read.</param>
        /// <param name="value">Receives the collection of property bags.</param>
        void GetIPortableDeviceValuesCollectionValue(
            [In] ref _tagpropertykey key,
            [Out] out IPortableDeviceValuesCollection value);

        /// <summary>Removes one property from the value collection.</summary>
        /// <param name="key">Key of the entry to remove.</param>
        void RemoveValue(
            [In] ref _tagpropertykey key
        );

        // The property store parameters are native interface pointers supplied by the caller.
        /// <summary>Imports properties from a Windows property store.</summary>
        /// <param name="pStore">Source property store.</param>
        void CopyValuesFromPropertyStore(
            [In] IntPtr pStore
        );

        /// <summary>Exports the current values to a Windows property store.</summary>
        /// <param name="pStore">Destination property store.</param>
        void CopyValuesToPropertyStore(
            [In] IntPtr pStore
        );

        /// <summary>Removes all properties from this value collection.</summary>
        void Clear();
    }

    /// <summary>Collection used by the final pair of typed accessors in IPortableDeviceValues.</summary>
    [ComImport, Guid("6E3F2D79-4E07-48C4-8208-D8C2E5AF4A99")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceValuesCollection
    {
        /// <summary>Counts the property bags in the collection.</summary>
        /// <param name="count">Receives the number of property bags.</param>
        void GetCount(out uint count);

        /// <summary>Retrieves a property bag by position.</summary>
        /// <param name="index">Zero-based collection index.</param>
        /// <param name="values">Receives the selected property bag.</param>
        void GetAt(
            uint index,
            out IPortableDeviceValues values);

        /// <summary>Appends a property bag to the collection.</summary>
        /// <param name="values">Property bag to append.</param>
        void Add(IPortableDeviceValues values);

        /// <summary>Removes all property bags from the collection.</summary>
        void Clear();

        /// <summary>Removes the property bag at a specified position.</summary>
        /// <param name="index">Zero-based index of the property bag to remove.</param>
        void RemoveAt(uint index);
    }
}

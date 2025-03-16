using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{

    [ComImport]
    [Guid("6848f6f2-3155-4f86-b6f5-263eeeab3143")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceValues
    {
        void GetCount(
            [Out] out uint pcValues
        );

        void GetAt(
            [In] uint index,
            [Out] out _tagpropertykey pKey,
            [Out, MarshalAs(UnmanagedType.Struct)] out object pValue
        );

        void SetValue(
            [In] ref _tagpropertykey key,
            [In, MarshalAs(UnmanagedType.Struct)] ref object value
        );

        void GetValue(
            [In] ref _tagpropertykey key,
            [Out, MarshalAs(UnmanagedType.Struct)] out object pValue
        );

        void SetStringValue(
            [In] ref _tagpropertykey key,
            [In, MarshalAs(UnmanagedType.LPWStr)] string Value
        );

        void GetStringValue(
            [In] ref _tagpropertykey key,
            [Out, MarshalAs(UnmanagedType.LPWStr)] out string pValue
        );

        void SetUnsignedIntegerValue(
            [In] ref _tagpropertykey key,
            [In] uint Value
        );

        void GetUnsignedIntegerValue(
            [In] ref _tagpropertykey key,
            [Out] out uint pValue
        );

        void SetSignedIntegerValue(
            [In] ref _tagpropertykey key,
            [In] int Value
        );

        void GetSignedIntegerValue(
            [In] ref _tagpropertykey key,
            [Out] out int pValue
        );

        void SetUnsignedLargeIntegerValue(
            [In] ref _tagpropertykey key,
            [In] ulong Value
        );

        void GetUnsignedLargeIntegerValue(
            [In] ref _tagpropertykey key,
            [Out] out ulong pValue
        );

        void SetGuidValue(
            [In] ref _tagpropertykey key,
            [In] ref Guid Value
        );

        void GetGuidValue(
            [In] ref _tagpropertykey key,
            [Out] out Guid pValue
        );

        void SetErrorValue(
            [In] ref _tagpropertykey key,
            [In] int Value
        );

        void GetErrorValue(
            [In] ref _tagpropertykey key,
            [Out] out int pValue
        );

        void SetKeyValue(
            [In] ref _tagpropertykey key,
            [In] ref _tagpropertykey Value
        );

        void GetKeyValue(
            [In] ref _tagpropertykey key,
            [Out] out _tagpropertykey pValue
        );

        void SetBoolValue(
            [In] ref _tagpropertykey key,
            [In, MarshalAs(UnmanagedType.Bool)] bool Value
        );

        void GetBoolValue(
            [In] ref _tagpropertykey key,
            [Out, MarshalAs(UnmanagedType.Bool)] out bool pValue
        );

        void SetIUnknownValue(
            [In] ref _tagpropertykey key,
            [In, MarshalAs(UnmanagedType.IUnknown)] object pUnk
        );

        void GetIUnknownValue(
            [In] ref _tagpropertykey key,
            [Out, MarshalAs(UnmanagedType.IUnknown)] out object ppUnk
        );

        void RemoveValue(
            [In] ref _tagpropertykey key
        );

        void CopyValuesFromPropertyStore(
            [In] IntPtr pStore
        );

        void CopyValuesToPropertyStore(
            [In] IntPtr pStore
        );

        void Clear();
    }
}

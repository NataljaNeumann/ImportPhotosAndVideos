using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{

    [ComImport]
    [Guid("DADA2357-E0AD-492E-98DB-DD61C53BA353")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceKeyCollection
    {
        void GetCount(
            [Out] out uint pcElems
        );

        void GetAt(
            [In] uint dwIndex,
            [Out] out _tagpropertykey pKey
        );

        void Add(
            [In] ref _tagpropertykey key
        );

        void Clear();

        void RemoveAt(
            [In] uint dwIndex
        );
    }
}

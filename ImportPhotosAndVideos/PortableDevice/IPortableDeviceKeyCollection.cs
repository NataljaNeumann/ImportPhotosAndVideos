using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{

    /// <summary>Collects WPD property keys for requests that need only a subset of object metadata.</summary>
    [ComImport]
    [Guid("DADA2357-E0AD-492E-98DB-DD61C53BA353")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceKeyCollection
    {
        /// <summary>Counts the property keys in the collection.</summary>
        /// <param name="pcElems">Receives the number of keys.</param>
        void GetCount(
            [Out] out uint pcElems
        );

        // Indices are zero-based. Read the count again after removing keys during enumeration.
        /// <summary>Retrieves a property key by position.</summary>
        /// <param name="dwIndex">Zero-based position in the collection.</param>
        /// <param name="pKey">Receives the selected property key.</param>
        void GetAt(
            [In] uint dwIndex,
            [Out] out _tagpropertykey pKey
        );

        /// <summary>Appends a property key to the request list.</summary>
        /// <param name="key">Key identifying the property to request.</param>
        void Add(
            [In] ref _tagpropertykey key
        );

        // Clearing the request list leaves the properties on the device unchanged.
        /// <summary>Removes all property keys from the collection.</summary>
        void Clear();

        /// <summary>Removes a property key by position.</summary>
        /// <param name="dwIndex">Zero-based index of the key to remove.</param>
        void RemoveAt(
            [In] uint dwIndex
        );
    }
}

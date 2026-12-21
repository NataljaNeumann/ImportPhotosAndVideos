using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{

    /// <summary>Reads or changes the properties of an object identified within a WPD session.</summary>
    [ComImport]
    [Guid("7F6D695C-03DF-4439-A809-59266BEEE3A6")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceProperties
    {
        /// <summary>Lists the properties supported by a device object.</summary>
        /// <param name="objectID">Session ID of the object to inspect.</param>
        /// <param name="ppKeys">Receives the available property keys.</param>
        void GetSupportedProperties(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [Out] out IPortableDeviceKeyCollection ppKeys);

        // Attributes describe the property's constraints. GetValues retrieves the current object data.
        /// <summary>Queries the attributes of one object property.</summary>
        /// <param name="objectID">Session ID of the object.</param>
        /// <param name="key">Property key to inspect.</param>
        /// <param name="ppAttributes">Receives attributes such as access restrictions and supported values.</param>
        void GetPropertyAttributes(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] ref _tagpropertykey key,
            [Out] out IPortableDeviceValues ppAttributes);

        /// <summary>Reads selected properties from a device object.</summary>
        /// <param name="objectID">Session ID of the object.</param>
        /// <param name="pKeys">Requested keys, or null for all supported properties.</param>
        /// <param name="ppValues">Receives the values and individual property errors.</param>
        void GetValues(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] IPortableDeviceKeyCollection pKeys,
            [Out] out IPortableDeviceValues ppValues);

        // Inspect the returned status for each key when the device accepts only part of an update.
        /// <summary>Updates properties on a device object.</summary>
        /// <param name="objectID">Session ID of the object to update.</param>
        /// <param name="pValues">Property keys and new values.</param>
        /// <param name="ppResults">Receives the status of each update.</param>
        void SetValues(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] IPortableDeviceValues pValues,
            [Out] out IPortableDeviceValues ppResults);

        /// <summary>Removes selected properties from a device object.</summary>
        /// <param name="objectID">Session ID of the object.</param>
        /// <param name="pKeys">Keys of the properties to delete.</param>
        void Delete(
            [In, MarshalAs(UnmanagedType.LPWStr)] string objectID,
            [In] IPortableDeviceKeyCollection pKeys);

        /// <summary>Cancels an outstanding property operation.</summary>
        void Cancel();
    }
}

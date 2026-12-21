using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    // Windows supplies these COM classes. Their CLSIDs are distinct from the interface IIDs.
    /// <summary>Activates the Windows PortableDeviceManager COM class.</summary>
    [ComImport, Guid("0AF10CEC-2ECD-4B92-9581-34F6AE0637F3")]
    internal class PortableDeviceManagerClass
    {
    }

    /// <summary>Activates the Windows PortableDeviceFTM COM class.</summary>
    [ComImport, Guid("F7C0039A-4762-488A-B4B3-760EF9A1BA9B")]
    internal class PortableDeviceFTMClass
    {
    }

    /// <summary>Activates the Windows PortableDeviceValues COM class.</summary>
    [ComImport, Guid("0C15D503-D017-47CE-9016-7B3F978721CC")]
    internal class PortableDeviceValuesClass
    {
    }

    /// <summary>Activates the Windows PortableDeviceKeyCollection COM class.</summary>
    [ComImport, Guid("DE2D022D-2480-43BE-97F0-D1FA2CF98F4F")]
    internal class PortableDeviceKeyCollectionClass
    {
    }

    /// <summary>Activates the Windows PortableDevicePropVariantCollection COM class.</summary>
    [ComImport, Guid("08A99E2F-6D6D-4B80-AF5A-BAF2BCBE4CB9")]
    internal class PortableDevicePropVariantCollectionClass
    {
    }
}

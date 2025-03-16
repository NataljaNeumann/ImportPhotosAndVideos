using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;


namespace ImportPhotosAndVideos.PortableDevice
{


    [ComImport]
    [Guid("2c8c6dbf-e3dc-4061-becc-8542e810d126")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceCapabilities
    {
        void GetSupportedCommands(
            [Out] out IPortableDeviceKeyCollection ppCommands
        );

        void GetCommandOptions(
            [In] ref _tagpropertykey Command,
            [Out] out IPortableDeviceValues ppOptions
        );

        void GetFunctionalCategories(
            [Out] out IPortableDevicePropVariantCollection ppCategories
        );

        void GetFunctionalObjects(
            [In] ref Guid Category,
            [Out] out IPortableDevicePropVariantCollection ppObjectIDs
        );

        void GetSupportedContentTypes(
            [In] ref Guid Category,
            [Out] out IPortableDevicePropVariantCollection ppContentTypes
        );

        void GetSupportedFormats(
            [In] ref Guid ContentType,
            [Out] out IPortableDevicePropVariantCollection ppFormats
        );

        void GetSupportedFormatProperties(
            [In] ref Guid Format,
            [Out] out IPortableDeviceKeyCollection ppKeys
        );

        void GetFixedPropertyAttributes(
            [In] ref _tagpropertykey Property,
            [Out] out IPortableDeviceValues ppAttributes
        );

        void Cancel();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;


namespace ImportPhotosAndVideos.PortableDevice
{


    /// <summary>Queries which commands, content types and formats the device advertises.</summary>
    [ComImport]
    [Guid("2c8c6dbf-e3dc-4061-becc-8542e810d126")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IPortableDeviceCapabilities
    {
        /// <summary>Lists commands implemented by the device.</summary>
        /// <param name="ppCommands">Receives the supported command keys.</param>
        void GetSupportedCommands(
            [Out] out IPortableDeviceKeyCollection ppCommands
        );

        // Command options apply to one property key returned by GetSupportedCommands.
        /// <summary>Queries the options available for a command.</summary>
        /// <param name="Command">Key identifying the command.</param>
        /// <param name="ppOptions">Receives the supported option values.</param>
        void GetCommandOptions(
            [In] ref _tagpropertykey Command,
            [Out] out IPortableDeviceValues ppOptions
        );

        /// <summary>Lists the functional categories advertised by the device.</summary>
        /// <param name="ppCategories">Receives the category GUIDs.</param>
        void GetFunctionalCategories(
            [Out] out IPortableDevicePropVariantCollection ppCategories
        );

        /// <summary>Lists device objects implementing a functional category.</summary>
        /// <param name="Category">Functional category GUID to query.</param>
        /// <param name="ppObjectIDs">Receives the matching functional object IDs.</param>
        void GetFunctionalObjects(
            [In] ref Guid Category,
            [Out] out IPortableDevicePropVariantCollection ppObjectIDs
        );

        // Follow the category to its content types, then query the formats for each type.
        /// <summary>Lists content types handled by a functional category.</summary>
        /// <param name="Category">GUID of the category to inspect.</param>
        /// <param name="ppContentTypes">Receives the supported content type GUIDs.</param>
        void GetSupportedContentTypes(
            [In] ref Guid Category,
            [Out] out IPortableDevicePropVariantCollection ppContentTypes
        );

        /// <summary>Lists the formats available for a content type.</summary>
        /// <param name="ContentType">Content type GUID to query.</param>
        /// <param name="ppFormats">Receives the supported format GUIDs.</param>
        void GetSupportedFormats(
            [In] ref Guid ContentType,
            [Out] out IPortableDevicePropVariantCollection ppFormats
        );

        // A format determines which metadata keys an object can expose.
        /// <summary>Lists the properties exposed for an object format.</summary>
        /// <param name="Format">GUID identifying the object format.</param>
        /// <param name="ppKeys">Receives the supported property keys.</param>
        void GetSupportedFormatProperties(
            [In] ref Guid Format,
            [Out] out IPortableDeviceKeyCollection ppKeys
        );

        /// <summary>Retrieves property attributes that are constant for an object format.</summary>
        /// <param name="format">Format GUID to inspect.</param>
        /// <param name="Property">Property key within that format.</param>
        /// <param name="ppAttributes">Receives the format-specific property attributes.</param>
        void GetFixedPropertyAttributes(
            [In] ref Guid format,
            [In] ref _tagpropertykey Property,
            [Out] out IPortableDeviceValues ppAttributes
        );

        /// <summary>Cancels a pending capability query.</summary>
        void Cancel();

        /// <summary>Lists events that the device can report.</summary>
        /// <param name="events">Receives the supported event GUIDs.</param>
        void GetSupportedEvents(out IPortableDevicePropVariantCollection events);

        /// <summary>Queries the options associated with a device event.</summary>
        /// <param name="eventID">GUID identifying the event.</param>
        /// <param name="options">Receives the event option values.</param>
        void GetEventOptions(
            [In] ref Guid eventID,
            out IPortableDeviceValues options);
    }
}

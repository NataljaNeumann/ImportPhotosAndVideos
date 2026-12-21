using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
using System.Text;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Discovers connected WPD sources and resolves their display names.
    /// </summary>
    //*******************************************************************************************************
    internal static class PortableDeviceManager
    {

        //===================================================================================================
        /// <summary>
        /// Enumerates the connected portable devices available for import.
        /// </summary>
        /// <returns>List of combo box items, representing the devices</returns>
        //===================================================================================================
        public static List<ComboBoxItem> Scan()
        {
            List<ComboBoxItem> oAvailableDevices = new List<ComboBoxItem>();

            // Discover mounted storage first so it can be offered through the file system.
            foreach (DriveInfo oDrive in DriveInfo.GetDrives())
            {
                try
                {
                    // Some USB disks report Fixed. Check their bus type
                    // before excluding them from the source list.
                    if ((oDrive.DriveType == DriveType.Removable ||
                        (oDrive.DriveType == DriveType.Fixed && IsExternal(oDrive.Name))) &&
                        oDrive.IsReady)
                    {
                        oAvailableDevices.Add(
                            new ComboBoxItem(
                                string.Format(
                                    Properties.Resources.DriveDisplayName,
                                    oDrive.Name,
                                    oDrive.VolumeLabel),
                                oDrive.Name,
                                DeviceKind.ExternalDrive));
                    }
                }
                catch (IOException)
                { 
                }
                catch (UnauthorizedAccessException) 
                { 
                }
            }

            // Keep the drives already found if the portable device service is unavailable.
            try
            {
                FindPortableDevices(oAvailableDevices);
            }
            catch (COMException) 
            {
                // WPD may be unavailable, e.g. on Windows N.
            } 

            return oAvailableDevices;
        }

        //===================================================================================================
        /// <summary>
        /// Creates or opens a file or device by name.
        /// </summary>
        /// <param name="path">The fully qualified path or device name.</param>
        /// <param name="access">The requested read, write, or execute access.</param>
        /// <param name="share">The sharing mode for the file.</param>
        /// <param name="security">A pointer to security attributes or IntPtr.Zero.</param>
        /// <param name="mode">The action to take when creating or opening the file.</param>
        /// <param name="flags">The file attributes and flags.</param>
        /// <param name="template">A handle with template attributes or IntPtr.Zero.</param>
        /// <returns>A SafeFileHandle for the created or opened file.</returns>
        //===================================================================================================
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern SafeFileHandle CreateFile(
            string path, 
            uint access,
            FileShare share,
            IntPtr security, 
            FileMode mode, 
            uint flags, 
            IntPtr template
            );

        //===================================================================================================
        /// <summary>
        /// Sends a control code directly to a specified device.
        /// </summary>
        /// <param name="device">The handle to the device.</param>
        /// <param name="control">The control code for the operation.</param>
        /// <param name="query">The input data buffer for the operation.</param>
        /// <param name="querySize">The size, in bytes, of the input data buffer.</param>
        /// <param name="result">The output data buffer for the operation.</param>
        /// <param name="resultSize">The size, in bytes, of the output data buffer.</param>
        /// <param name="returned">The number of bytes returned in the output buffer.</param>
        /// <param name="async">The handle to an asynchronous operation, or <see cref="T:System.IntPtr.Zero"/>
        /// for synchronous operation.</param>
        /// <returns><see langword="true"/> if the operation succeeds; otherwise, 
        /// <see langword="false"/>.</returns>
        //===================================================================================================
        [DllImport("kernel32.dll")]
        private static extern bool DeviceIoControl(
            SafeFileHandle device, 
            uint control,
            byte[] query, 
            int querySize,
            [Out] byte[] result,
            int resultSize,
            out int returned, 
            IntPtr async
            );

        //===================================================================================================
        /// <summary>
        /// Determines whether a volume is connected through an external storage bus.
        /// A USB disk may be DriveType.Fixed. Query the bus without requesting volume read/write access.
        /// </summary>
        /// <remarks>The method queries the storage device descriptor without requesting volume read or
        /// write access.</remarks>
        /// <param name="root">The root path of the volume.</param>
        /// <returns><see langword="true"/> if the volume uses USB, IEEE 1394, SD, or MMC; otherwise.
        /// <see langword="false"/>.</returns>
        //===================================================================================================
        private static bool IsExternal(string root)
        {
            const uint StorageQueryProperty = 0x002D1400;
            using (var volume = CreateFile(@"\\.\" + root.TrimEnd('\\'), 0, FileShare.ReadWrite,
                IntPtr.Zero, FileMode.Open, 0, IntPtr.Zero))
            {
                // The volume may have disappeared between drive enumeration and the bus query.
                if (volume.IsInvalid)
                    return false;

                byte[] query = new byte[12]; // StorageDeviceProperty, PropertyStandardQuery
                byte[] descriptor = new byte[1024];

                int nReturned;

                // The descriptor must contain all four bytes of the bus type at offset 28.
                if (!DeviceIoControl(volume, StorageQueryProperty, query, query.Length,
                    descriptor, descriptor.Length, out nReturned, IntPtr.Zero) || nReturned < 32)
                {
                    return false;
                }

                // STORAGE_DEVICE_DESCRIPTOR.BusType follows the four string offsets.
                int bus = BitConverter.ToInt32(descriptor, 28);
                return bus == 7 || bus == 4 || bus == 12 || bus == 13; // USB, IEEE 1394, SD, MMC
            }
        }

        //===================================================================================================
        /// <summary>
        /// Determines whether a Windows Portable Devices identifier represents a storage interface.
        /// Windows also publishes mounted storage through WPD. Only DriveInfo should supply these entries,
        /// even if the destination filter later hides the drive.
        /// </summary>
        /// <remarks>Mounted storage can also appear through Windows Portable Devices
        /// enumeration.</remarks>
        /// <param name="strId">The Windows Portable Devices interface identifier to evaluate.</param>
        /// <returns><see langword="true"/> if the identifier represents a storage interface; otherwise,
        /// <see langword="false"/>.</returns>
        //===================================================================================================
        internal static bool IsStorageInterface(
            string strId
            )
        {
            const string strPrefix = @"\\?\SWD#WPDBUSENUM#";

            if (!strId.StartsWith(strPrefix, StringComparison.OrdinalIgnoreCase))
                return false;

            string strInstance = strId.Substring(strPrefix.Length);

            if (strInstance.StartsWith("_??_STORAGE#Volume", StringComparison.OrdinalIgnoreCase) ||
                strInstance.StartsWith("_??_USBSTOR#Disk", StringComparison.OrdinalIgnoreCase) ||
                strInstance.StartsWith("_??_SCSI#Disk", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Some USB drives use {disk GUID}#<16-digit hexadecimal partition offset>.
            string[] aParts = strInstance.Split('#');

            return 
                aParts.Length >= 2 && 
                Guid.TryParseExact(aParts[0], "B", out _) &&
                aParts[1].Length == 16 && 
                ulong.TryParse(aParts[1], System.Globalization.NumberStyles.AllowHexSpecifier,
                    System.Globalization.CultureInfo.InvariantCulture, out _);
        }

        //===================================================================================================
        /// <summary>
        /// Finds portable devices and adds them to the supplied device list.
        /// </summary>
        /// <param name="oDevices">The list that receives the discovered portable devices.</param>
        //===================================================================================================
        private static void FindPortableDevices(
            List<ComboBoxItem> oDevices
            )
        {
            PortableDevice.IPortableDeviceManager iManager =
                (PortableDevice.IPortableDeviceManager)new PortableDevice.PortableDeviceManagerClass();

            try
            {
                iManager.RefreshDeviceList();
                uint uCount = 0;

                // Query the required array size before asking COM to populate the device IDs.
                iManager.GetDevices(null, ref uCount);

                if (uCount == 0) 
                    return;

                string[] astrIds = new string[uCount];

                iManager.GetDevices(astrIds, ref uCount);

                // A mounted disk may also appear in the WPD list under a different display name.
                foreach (string strId in astrIds)
                {
                    if (String.IsNullOrEmpty(strId) || IsStorageInterface(strId))
                        continue;

                    // Keep the device selectable by its ID if the driver supplies no friendly name.
                    string strName = strId;

                    try
                    {
                        uint uLength = 0;

                        iManager.GetDeviceFriendlyName(strId, null, ref uLength);

                        // A length of one represents only the null terminator. Keep the device ID as the fallback name.
                        if (uLength > 1)
                        {
                            StringBuilder oNameBuilder = new StringBuilder((int)uLength);
                            iManager.GetDeviceFriendlyName(strId, oNameBuilder, ref uLength);

                            strName = oNameBuilder.ToString();
                        }
                    }
                    catch (COMException) 
                    { 
                    }

                    oDevices.Add(new ComboBoxItem(strName, strId, DeviceKind.Portable));
                }
            }
            // Even an empty scan creates a COM manager that needs to be released.
            finally 
            {
                Marshal.ReleaseComObject(iManager);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Identifies the source category used to select the device icon.
    /// </summary>
    public enum DeviceKind { Portable, ExternalDrive }

    //*******************************************************************************************************
    /// <summary>
    /// Pairs a source identifier with its display name and device category.
    /// </summary>
    //*******************************************************************************************************
    public class ComboBoxItem
    {
        //===================================================================================================
        /// <summary>
        /// The display name of the device.
        /// </summary>
        public readonly string m_strName;
        //===================================================================================================
        /// <summary>
        /// The kind of device
        /// </summary>
        public readonly DeviceKind Kind;
        //===================================================================================================
        /// <summary>
        /// The unique identifier of the device (e.g., drive letter or WPD Device ID).
        /// </summary>
        public readonly string m_strDeviceId;

        //===================================================================================================
        /// <summary>
        /// Initializes a new instance of the ComboBoxItem class.
        /// </summary>
        /// <param name="strName">The display name of the device.</param>
        /// <param name="kind">The key for the associated icon.</param>
        /// <param name="strDeviceId">The unique identifier of the device.</param>
        //===================================================================================================
        public ComboBoxItem(
            string strName,
            string strDeviceId,
            DeviceKind kind
            )
        {
            m_strName = strName;
            m_strDeviceId = strDeviceId;
            Kind = kind;
        }


        //===================================================================================================
        /// <summary>
        /// Filters the available import sources to exclude the destination drive.
        /// </summary>
        /// <param name="oDevices">Discovered drives and portable devices.</param>
        /// <param name="strFolder">Selected destination path used to identify the drive to exclude.</param>
        /// <returns>List of devices</returns>
        //===================================================================================================
        internal static List<ComboBoxItem> SourcesFor(
            List<ComboBoxItem> oDevices,
            string strFolder
            )
        {
            // A drive is identified by its root, even when the selected destination is several folders deep.
            string root = null;
            if (!string.IsNullOrWhiteSpace(strFolder))
            {
                try 
                {
                    root = Path.GetPathRoot(Path.GetFullPath(strFolder.Trim()));
                }
                catch (Exception ex) when (
                    ex is ArgumentException || 
                    ex is NotSupportedException ||
                    ex is PathTooLongException || 
                    ex is System.Security.SecurityException)
                {
                    // A partially typed path may not have a valid drive yet, ignore it.
                }
            }

            // Filter a copy so changing the destination can bring the previous drive back immediately.
            return 
                oDevices.FindAll(
                    item => item.Kind != DeviceKind.ExternalDrive ||
                    !string.Equals(item.m_strDeviceId, root, StringComparison.OrdinalIgnoreCase));
        }

        //===================================================================================================
        /// <summary>
        /// Creates a file transfer for the device.
        /// </summary>
        /// <returns>An <see cref="IDeviceFileTransfer"/> configured for the device.</returns>
        //===================================================================================================
        public IDeviceFileTransfer CreateTransfer()
        {
            // Keep the displayed name independent of the identifier required to open the source.
            if (Kind == DeviceKind.ExternalDrive)
            {
                return new GeneralDriveFileTransfer(m_strDeviceId);
            }
            else
            {
                return new PortableDeviceFileTransfer(m_strDeviceId);
            }
        }

        //===================================================================================================
        /// <summary>
        /// Returns a string representation of the ComboBox item.
        /// </summary>
        /// <returns>The device name with its type in parentheses.</returns>
        //===================================================================================================
        public override string ToString()
        {
            // The owner-drawn icon conveys the device type alongside this label.
            return m_strName;
        }
    }
}

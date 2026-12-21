using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Key = ImportPhotosAndVideos.PortableDevice._tagpropertykey;
using Wpd = ImportPhotosAndVideos.PortableDevice;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Resolves the source stored in import history independently of the current WPD connection.
    /// </summary>
    //*******************************************************************************************************
    internal static class PortableSourceIdentity
    {
        private static readonly Key s_oDeviceSerial = new Key(new Guid("26D4979A-E643-4626-9E2B-736DC0C92FDC"), 9);
        private static readonly Key s_oFunctionalId = new Key(new Guid("463DD662-7FC4-4291-911C-7F4C9CCA9799"), 2);
        private static readonly Key s_oStorageSerial = new Key(new Guid("01A3057A-74D6-4E80-BEA7-DC4C212CE50A"), 8);
        private const string c_strConnection = "WPD:Connection:";

        //===================================================================================================
        /// <summary>
        /// Read identity properties once per device or functional object, never per file.
        /// </summary>
        /// <param name="iProperties">Properties of the open session.</param>
        /// <param name="strId">DEVICE or the session ID of a functional object.</param>
        /// <param name="strParent">The connection path at the root, otherwise the inherited source ID.</param>
        //===================================================================================================
        internal static string Resolve(
            Wpd.IPortableDeviceProperties iProperties,
            string strId,
            string strParent
            )
        {
            Wpd.IPortableDeviceValues iValues = null;
            try
            {
                // A null key collection requests all available properties of just this object.
                iProperties.GetValues(
                    strId,
                    null,
                    out iValues);
            }
            catch (COMException oError) 
            when (!PortableDeviceFileTransfer.IsDisconnect(oError))
            {
                // Some drivers allow enumeration but do not expose device-level properties.
            }
            catch (UnauthorizedAccessException) { }

            try
            {
                return strId.Equals("DEVICE") ? Device(iValues, strParent) : Storage(iValues, strParent);
            }
            finally
            {
                if (iValues != null)
                    Marshal.ReleaseComObject(iValues);
            }
        }

        //===================================================================================================
        /// <summary>
        /// Prefer a serial number, then the transport-independent 16-byte WPD functional ID.
        /// </summary>
        /// <param name="iValues">Properties of the DEVICE object, if available.</param>
        /// <param name="strConnection">PnP path used when device properties are unavailable.</param>
        //===================================================================================================
        internal static string Device(
            Wpd.IPortableDeviceValues iValues,
            string strConnection
            )
        {
            if (iValues != null)
            {
                string strSerial = Serial(iValues, s_oDeviceSerial);

                if (strSerial != null)
                    return "WPD:Device:" + strSerial;

                // A device without a usable serial can still expose a transport-independent functional ID.
                Key oKey = s_oFunctionalId;
                IntPtr pData = IntPtr.Zero;

                try
                {
                    uint uSize;
                    iValues.GetBufferValue(ref oKey, out pData, out uSize);

                    // Accept only a complete identifier and exclude common all-zero and all-one placeholders.
                    if (pData != IntPtr.Zero && uSize == 16)
                    {
                        byte[] aId = new byte[16];
                        Marshal.Copy(pData, aId, 0, aId.Length);

                        if (Array.Exists(aId, byValue => byValue != 0) &&
                            Array.Exists(aId, byValue => byValue != 255))
                        {
                            return "WPD:Id:" + BitConverter.ToString(aId).Replace("-", "");
                        }
                    }
                }
                catch (COMException oError) 
                when (!PortableDeviceFileTransfer.IsDisconnect(oError)) { }
                catch (UnauthorizedAccessException) { }
                finally
                {
                    Marshal.FreeCoTaskMem(pData);
                }
            }

            // Consult the USB instance only after exhausting the WPD properties.
            string strUsbSerial = UsbSerial(strConnection, ParentInstance);

            if (strUsbSerial != null)
                return "WPD:Device:" + strUsbSerial;

            // Do not merge unrelated phones just because they share a model or a display name.
            // This fallback still depends on the connection but does not publish the full path.
            using (SHA256 oHash = SHA256.Create())
            {
                byte[] aPath = Encoding.UTF8.GetBytes(strConnection.ToUpperInvariant());
                return c_strConnection + Convert.ToBase64String(oHash.ComputeHash(aPath));
            }
        }

        //===================================================================================================
        /// <summary>
        /// Identify removable storage independently of its host. Fixed storage belongs to its device.
        /// </summary>
        /// <param name="iValues">Functional object properties, if available.</param>
        /// <param name="strParent">Source inherited from the device or enclosing storage.</param>
        //===================================================================================================
        internal static string Storage(
            Wpd.IPortableDeviceValues iValues,
            string strParent)
        {
            if (iValues == null)
                return strParent;

            string strSerial = Serial(iValues, s_oStorageSerial);

            if (strSerial == null)
                return strParent;

            Key oType = new Key(s_oStorageSerial.fmtid, 2);
            try
            {
                uint uType;

                iValues.GetUnsignedIntegerValue(ref oType, out uType);

                // WPD_STORAGE_TYPE_FIXED_ROM and WPD_STORAGE_TYPE_FIXED_RAM.
                if ((uType == 1 || uType == 3) &&
                    !strParent.StartsWith(c_strConnection, StringComparison.Ordinal))
                {
                    return strParent;
                }
            }
            catch (COMException oError) 
            when (!PortableDeviceFileTransfer.IsDisconnect(oError)) { }
            catch (UnauthorizedAccessException) { }
            return "WPD:Storage:" + strSerial;
        }

        //===================================================================================================
        /// <summary>
        /// Locate the connected USB function by its instance ID.
        /// </summary>
        /// <param name="uNode">Receives the device node handle.</param>
        /// <param name="strInstance">Plug and Play instance identifier of the USB function.</param>
        /// <param name="uFlags">Configuration Manager lookup flags.</param>
        [DllImport("cfgmgr32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        //===================================================================================================
        private static extern uint CM_Locate_DevNodeW(
            out uint uNode,
            string strInstance,
            uint uFlags);

        //===================================================================================================
        /// <summary>
        /// Find the immediate parent of a composite USB function.
        /// </summary>
        /// <param name="uParent">Receives the parent device node handle.</param>
        /// <param name="uNode">Child node representing the USB function.</param>
        /// <param name="uFlags">Reserved flags, passed as zero.</param>
        //===================================================================================================
        [DllImport("cfgmgr32.dll", ExactSpelling = true)]
        private static extern uint CM_Get_Parent(
            out uint uParent,
            uint uNode,
            uint uFlags);

        //===================================================================================================
        /// <summary>
        /// Read a device instance ID from the live Windows device tree.
        /// </summary>
        /// <param name="uNode">Device node to query.</param>
        /// <param name="oBuffer">Receives the instance identifier.</param>
        /// <param name="uCapacity">Buffer capacity in characters.</param>
        /// <param name="uFlags">Reserved flags, passed as zero.</param>
        //===================================================================================================
        [DllImport("cfgmgr32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        private static extern uint CM_Get_Device_IDW(
            uint uNode,
            StringBuilder oBuffer,
            uint uCapacity,
            uint uFlags);

        //===================================================================================================
        /// <summary>
        /// Return null if the device has disappeared or the parent cannot be queried.
        /// </summary>
        /// <param name="strInstance">USB function instance ID.</param>
        //===================================================================================================
        private static string ParentInstance(
            string strInstance
            )
        {
            if (CM_Locate_DevNodeW(out uint uNode, strInstance, 0) != 0 ||
                CM_Get_Parent(out uint uParent, uNode, 0) != 0)
            {
                return null;
            }

            StringBuilder oBuffer = new StringBuilder(200); // MAX_DEVICE_ID_LEN

            return CM_Get_Device_IDW(
                uParent,
                oBuffer,
                (uint)oBuffer.Capacity,
                0) == 0 ? oBuffer.ToString() : null;
        }

        //===================================================================================================
        /// <summary>
        /// Recover a serial only from a recognized USB path, never from a hub or port number.
        /// </summary>
        /// <param name="strConnection">WPD device interface path.</param>
        /// <param name="dParent">Looks up the physical parent of a composite USB function.</param>
        //===================================================================================================
        internal static string UsbSerial(
            string strConnection,
            Func<string, string> dParent
            )
        {
            // Separate the hardware description, instance and shared interface class before selecting a serial.
            string[] astrParts = strConnection.ToUpperInvariant().Split('#');

            if (astrParts.Length != 4 || astrParts[0] != @"\\?\USB" ||
                !Guid.TryParseExact(astrParts[3], "B", out _) ||
                !Regex.IsMatch(astrParts[2], @"\A[A-Z0-9._&-]+\z"))
            {
                return null;
            }

            Match oHardware = Regex.Match(astrParts[1],
                @"\A(VID_[0-9A-F]{4}&PID_[0-9A-F]{4})(?:&(?:MS_COMP_|MI_)[A-Z0-9_&-]+)?\z");

            if (!oHardware.Success)
                return null;

            string strInstance = astrParts[2];
            string strModel = oHardware.Groups[1].Value;

            if (strModel != astrParts[1])
            {
                // A composite function may have a generated location ID even when its parent has a serial.
                string strParent = dParent(@"USB\" + astrParts[1] + @"\" + strInstance);
                string strPrefix = @"USB\" + strModel + @"\";

                if (strParent == null || !strParent.StartsWith(strPrefix, StringComparison.OrdinalIgnoreCase))
                    return null;

                strInstance = strParent.Substring(strPrefix.Length);
            }

            return Regex.IsMatch(strInstance, @"\A[A-Za-z0-9._-]+\z") ? NormalizeSerial(strInstance) : null;
        }

        //===================================================================================================
        /// <summary>
        /// Reject empty and common placeholder serials before assigning a shared identity.
        /// </summary>
        /// <param name="strValue">Serial provided by WPD or the USB device instance.</param>
        //===================================================================================================
        private static string NormalizeSerial(
            string strValue
            )
        {
            if (string.IsNullOrWhiteSpace(strValue))
                return null;

            string strSerial = strValue.Trim().ToUpperInvariant();

            // Reject driver placeholders and generated location IDs that can change with the USB port.
            if (strSerial.Trim('0', '-', ' ', '{', '}').Length == 0 ||
                strSerial.Trim('F', '-', ' ', '{', '}').Length == 0 ||
                Regex.IsMatch(strSerial, @"\A[0-9A-F]+&[0-9A-F]+&[0-9A-F]+&[0-9A-F]+\z") ||
                strSerial.Equals("UNKNOWN") || strSerial.Equals("N/A") ||
                strSerial.Equals("0123456789ABCDEF") || strSerial.Equals("1234567890") ||
                strSerial.StartsWith(@"\\?\", StringComparison.Ordinal))
            {
                return null;
            }

            // Validate the identifier before it can become part of a persistent XML device entry.
            return XmlConvert.VerifyXmlChars(strSerial);
        }

        //===================================================================================================
        /// <summary>
        /// Read and validate a WPD serial number.
        /// </summary>
        /// <param name="iValues">Device or storage property bag.</param>
        /// <param name="oKey">Serial number property for the corresponding object type.</param>
        //===================================================================================================
        private static string Serial(
            Wpd.IPortableDeviceValues iValues,
            Key oKey
            )
        {
            try
            {
                string strValue;
                iValues.GetStringValue(ref oKey, out strValue);
                return NormalizeSerial(strValue);
            }
            catch (COMException oError) 
            when (!PortableDeviceFileTransfer.IsDisconnect(oError)) { }
            catch (UnauthorizedAccessException) { }
            catch (XmlException) { }

            return null;
        }
    }
}

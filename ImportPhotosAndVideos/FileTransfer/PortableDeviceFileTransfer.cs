using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Key = ImportPhotosAndVideos.PortableDevice._tagpropertykey;
using Wpd = ImportPhotosAndVideos.PortableDevice;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Provides file transfer operations for portable devices that support the Windows Portable Devices API.
    /// </summary>
    /// <remarks>The device is connected before import or read operations and can disconnect after use.
    /// Original files can be deleted only when deletion is enabled.</remarks>
    //*******************************************************************************************************
    public class PortableDeviceFileTransfer : IDeviceFileTransfer
    {
        //===================================================================================================
        /// <summary>
        /// Identifies the portable device folder object.
        /// </summary>
        private static readonly Guid Folder = new Guid("27E2E392-A111-48E0-AB0C-E17705A05F85");
        //===================================================================================================
        /// <summary>
        /// Identifies the functional object used by the portable device file transfer implementation.
        /// </summary>
        private static readonly Guid FunctionalObject = new Guid("99ED0160-17FF-4C44-9D98-1D7A6F941921");


        //===================================================================================================
        /// <summary>
        /// Creates a property key for the specified property identifier.
        /// </summary>
        /// <param name="uId">The property identifier.</param>
        /// <returns>A property key associated with the specified identifier.</returns>
        private static Key ObjectKey(uint uId)
        {
            return new Key { fmtid = new Guid("EF6B490D-5CD8-437A-AFFC-DA8B60EE4A3C"), pid = (int)uId };
        }

        //===================================================================================================
        /// <summary>
        /// The Id of the device
        /// </summary>
        private readonly string m_strConnectionId;

        //===================================================================================================
        /// <summary>
        /// Only a live session can authorize a matching source/object pair for optional deletion.
        /// </summary>
        private readonly Dictionary<string, string> m_oDeletionSources =
            new Dictionary<string, string>(StringComparer.Ordinal);

        //===================================================================================================
        /// <summary>
        /// The device
        /// </summary>
        private Wpd.IPortableDevice m_oDevice;

        //===================================================================================================
        /// <summary>
        /// A locked phone can expose its storage container while hiding all user content.
        /// </summary>
        private bool m_bHasVisibleContent;

        //===================================================================================================
        /// <summary>
        /// Records visibility before filtering folders, extensions and duplicate files.
        /// </summary>
        /// <param name="guidType">WPD content type of the enumerated object.</param>
        //===================================================================================================
        internal void ObserveContent(Guid guidType)
        {
            if (guidType != FunctionalObject)
                m_bHasVisibleContent = true;
        }

        //===================================================================================================
        /// <summary>
        /// Recognizes loss of a WPD session without hiding unrelated COM failures.
        /// </summary>
        /// <param name="oError">Error returned by the portable device session or stream.</param>
        //===================================================================================================
        internal static bool IsDisconnect(
            COMException oError
            )
        {
            switch (unchecked((uint)oError.ErrorCode))
            {
                // Some phone drivers report a generic device failure on removal during IStream.Read.
                case 0x8007001F: // ERROR_GEN_FAILURE
                case 0x800701B1: // ERROR_NO_SUCH_DEVICE
                case 0x8007048F: // ERROR_DEVICE_NOT_CONNECTED
                case 0x80070037: // ERROR_DEV_NOT_EXIST
                case 0x80010108: // RPC_E_DISCONNECTED
                case 0x800401FD: // CO_E_OBJNOTCONNECTED
                    return true;
                default:
                    return false;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Distinguishes hidden device contents from a completed scan with no eligible files.
        /// </summary>
        /// <param name="nImported">Number of files already committed to the destination.</param>
        /// <param name="bDisconnected">Whether the source disappeared during import.</param>
        //===================================================================================================
        internal string CompletionMessage(
            int nImported,
            bool bDisconnected)
        {
            if (bDisconnected)
                return string.Format(Properties.Resources.DeviceDisconnected, nImported);

            if (!m_bHasVisibleContent && nImported == 0)
                return Properties.Resources.NoDeviceContent;

            return string.Format(Properties.Resources.ImportedCount, nImported);
        }

        //===================================================================================================
        /// <summary>
        /// The buffer
        /// </summary>
        private readonly byte[] m_aBuffer = new byte[128 * 1024];

        //===================================================================================================
        /// <summary>
        /// Constructs a new portable device file transfer object
        /// </summary>
        /// <param name="strId">Plug and Play identifier used to open the WPD session.</param>
        //===================================================================================================
        public PortableDeviceFileTransfer(string strId) 
        {
            m_strConnectionId = strId;
        }

        //===================================================================================================
        /// <summary>
        /// Opens a WPD session for the selected device.
        /// </summary>
        /// <returns>true iff success</returns>
        //===================================================================================================
        public bool Connect()
        {
            Wpd.IPortableDeviceValues iClient =
                (Wpd.IPortableDeviceValues)new Wpd.PortableDeviceValuesClass();

            try
            {
                Key oAccessKey = new Key { fmtid = new Guid("204D9F0C-2292-4080-9F42-40664E70F859"), pid = 9 };
                iClient.SetUnsignedIntegerValue(ref oAccessKey, 0x80000000); // GENERIC_READ
                
                /* TODO: Override read-only access only when deletion was selected.
                if (AllowDeletion) iClient.SetUnsignedIntegerValue(ref oAccessKey, 0xC0000000);
                */

                // Use the free-threaded WPD implementation for the background worker's device session.
                m_oDevice = (Wpd.IPortableDevice)new Wpd.PortableDeviceFTMClass();
                m_oDevice.Open(m_strConnectionId, iClient);

                return true;
            }
            catch (COMException)
            {
                Release(m_oDevice);
                m_oDevice = null;
                return false;
            }
            finally 
            { 
                Release(iClient);
            }
        }

        //===================================================================================================
        /// <summary>
        /// Releases a COM reference acquired during device access.
        /// </summary>
        /// <param name="oComObject">COM wrapper to release, or null if acquisition failed.</param>
        //===================================================================================================
        private static void Release(
            object oComObject
            )
        {
            if (oComObject != null)
            {
                Marshal.ReleaseComObject(oComObject);
            }
        }

        //===================================================================================================
        /// <summary>
        /// Closes the WPD session and releases the device reference.
        /// </summary>
        //===================================================================================================
        public void Disconnect()
        {
            m_oDeletionSources.Clear();
            if (m_oDevice == null)
                return;

            try 
            { 
                m_oDevice.Close();
            }
            catch (COMException oError) when (IsDisconnect(oError))
            {
                // A disconnected session is already closed. Preserve the original transfer outcome.
            }
            finally
            {
                Release(m_oDevice);
                m_oDevice = null;
            }
        }

        //===================================================================================================
        /// <summary>
        /// WPD may list an object under several parents. Keep IDs after 
        /// popping so that back-references cannot rescan a folder or the device root.
        /// </summary>
        //===================================================================================================
        internal sealed class FolderStack
        {
            //===============================================================================================
            /// <summary>
            /// The scheduled folders
            /// </summary>
            private readonly HashSet<string> m_oScheduled = new HashSet<string>(StringComparer.Ordinal);
            //===============================================================================================
            /// <summary>
            /// The pending folders
            /// </summary>
            private readonly Stack<(string Id, string Path, string SourceId)> m_oPending =
                new Stack<(string Id, string Path, string SourceId)>();

            //===============================================================================================
            /// <summary>
            /// Tracks pending device folders and prevents repeated visits to the same object.
            /// </summary>
            /// <param name="strSourceId">Persistent identity of the phone or camera.</param>
            internal FolderStack(string strSourceId)
            {
                Schedule(
                    "DEVICE",
                    "",
                    strSourceId);
            }
            //===============================================================================================
            /// <summary>
            /// Gets the count of pending folders
            /// </summary>
            internal int Count => m_oPending.Count;
            //===============================================================================================
            /// <summary>
            /// Removes and returns the next folder awaiting enumeration.
            /// </summary>
            /// <returns>The popped folder</returns>
            internal (string Id, string Path, string SourceId) Pop() => m_oPending.Pop();

            //===============================================================================================
            /// <summary>
            /// Queues a folder only if its device object ID has not already been scheduled.
            /// </summary>
            /// <param name="strId">The Id of the folder</param>
            /// <param name="strPath">The path of the folder</param>
            /// <param name="strSourceId">Identity inherited by every file below this folder.</param>
            //===============================================================================================
            internal void Schedule(
                string strId,
                string strPath,
                string strSourceId
                )
            {
                // Keep IDs in the set after popping so a child pointing back to an ancestor cannot restart the scan.
                if (m_oScheduled.Add(strId))
                    m_oPending.Push((strId, strPath, strSourceId));
            }
        }

        //===================================================================================================
        /// <summary>
        /// Starts import, sequentially for portable devices
        /// </summary>
        /// <param name="oDestination">The import destination</param>
        //===================================================================================================
        public void StartImport(IImportDestination oDestination)
        {
            m_bHasVisibleContent = false;
            m_oDeletionSources.Clear();

            Wpd.IPortableDeviceContent oContent = null;
            Wpd.IPortableDeviceProperties oProperties = null;
            Wpd.IPortableDeviceResources oResources = null;

            Wpd.IPortableDeviceKeyCollection oKeys =
                (Wpd.IPortableDeviceKeyCollection)new Wpd.PortableDeviceKeyCollectionClass();

            try
            {
                m_oDevice.Content(out oContent);
                oContent.Properties(out oProperties);
                oContent.Transfer(out oResources);

                // Reuse a single property request across the scan to avoid a device round trip per field.
                foreach (uint pid in new uint[] { 4, 7, 11, 12, 18, 19, 20 })
                {
                    Key key = ObjectKey(pid);
                    oKeys.Add(ref key);
                }

                string strDevice = PortableSourceIdentity.Resolve(
                    oProperties,
                    "DEVICE",
                    m_strConnectionId);

                FolderStack oParents = new FolderStack(strDevice);

                while (oParents.Count != 0 && !oDestination.CancellationPending)
                {
                    Wpd.IEnumPortableDeviceObjectIDs oObjectIds;

                    // The ID drives enumeration. The relative path supplies the display name and source history.
                    (string Id, string Path, string SourceId) oParent = oParents.Pop();

                    IFolderScanProgress iScan = oDestination as IFolderScanProgress;
                    IEnumerable<MediaGroup> oGroups;

                    if (iScan != null) 
                        iScan.ScanningFolder = oParent.Path;

                    try
                    {
                        List<MediaFile> oFiles = new List<MediaFile>();
                        oContent.EnumObjects(
                            0,
                            oParent.Id,
                            null,
                            out oObjectIds);

                        // Next returns an array of COM-allocated strings. The marshaler owns the native copies.
                        string[] astrIds = new string[1];

                        try
                        {
                            while (!oDestination.CancellationPending)
                            {
                                uint uFetched;

                                oObjectIds.Next(
                                    1,
                                    astrIds,
                                    out uFetched);

                                // The returned count determines whether there is an object to query.
                                if (uFetched == 0)
                                    break;

                                string strId = astrIds[0];
                                Wpd.IPortableDeviceValues iValues;

                                oProperties.GetValues(strId, oKeys, out iValues);

                                MediaFile file;

                                try
                                {
                                    Guid guidType;
                                    Key oTypeKey = ObjectKey(7);
                                    iValues.GetGuidValue(ref oTypeKey, out guidType);

                                    ObserveContent(guidType);

                                    // Storage objects and folders both have children. Only leaf objects enter the media groups.
                                    if (guidType == Folder || guidType == FunctionalObject)
                                    {
                                        string strName = ReadObjectName(iValues);

                                        if (String.IsNullOrEmpty(strName)) 
                                            strName = strId;

                                        if (SourceFolderFilter.ShouldSkip(oParent.Path, strName))
                                            continue;

                                        string strPath = oParent.Path.Length == 0 ? strName : oParent.Path + "\\" + strName;

                                        // Storage can have an identity independent of its host phone.
                                        string strSourceId = guidType == FunctionalObject
                                            ? PortableSourceIdentity.Resolve(
                                                oProperties,
                                                strId,
                                                oParent.SourceId)
                                            : oParent.SourceId;

                                        oParents.Schedule(
                                            strId,
                                            strPath,
                                            strSourceId);

                                        continue;
                                    }

                                    // Files inherit the identity of the enclosing storage, which may be a removable card.
                                    file = ReadMetadata(
                                        iValues,
                                        strId,
                                        oParent.SourceId,
                                        oParent.Path);

                                    // Retain the source identity for a later deletion check only when deletion is allowed.
                                    if (AllowDeletion)
                                        m_oDeletionSources[strId] = oParent.SourceId;
                                }

                                // The folder branch also passes through this finally block when it continues the loop.
                                finally { Release(iValues); }

                                oFiles.Add(file);
                            }
                        }
                        finally { Release(oObjectIds); }

                        if (oDestination.CancellationPending) return;
                        oGroups = MediaGroup.ForImport(oFiles);
                    }
                    finally
                    {
                        if (iScan != null) 
                            iScan.ScanningFolder = null;
                    }

                    // Keep device reads sequential. Each download releases its stream before the next group starts.
                    foreach (var group in oGroups)
                    {
                        if (oDestination.CancellationPending) return;
                        oDestination.ImportGroup(group, (file, output) =>
                            Download(oResources, file.Location, output, oDestination));
                    }
                }
            }
            finally
            {
                Release(oKeys);
                Release(oResources);
                Release(oProperties);
                Release(oContent);
            }
        }


        //===================================================================================================
        /// <summary>
        /// Indicates, if deletion of files is allowed
        /// </summary>
        public bool AllowDeletion
        {
            get;
            set;
        }

        //===================================================================================================
        /// <summary>
        /// Streams the original device resource into the requested output.
        /// </summary>
        /// <param name="oFile">File to read</param>
        /// <param name="oOutput">Stream receiving the original file contents.</param>
        /// <param name="iDestination">The import destination</param>
        //===================================================================================================
        public void ReadOriginal(
            MediaFile oFile, 
            Stream oOutput, 
            IImportDestination iDestination)
        {
            Wpd.IPortableDeviceContent iContent = null;
            Wpd.IPortableDeviceResources iResources = null;

            try
            {
                m_oDevice.Content(out iContent);
                iContent.Transfer(out iResources);

                // Reuse the current session because the stored location is a session-specific object ID.
                Download(iResources, oFile.Location, oOutput, iDestination);
            }
            finally
            {
                Release(iResources);
                Release(iContent);
            }
        }

        //===================================================================================================
        /// <summary>
        /// Validates the session and source object before requesting deletion from the device.
        /// </summary>
        /// <param name="oFile">The media file to delete</param>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="IOException"></exception>
        //===================================================================================================
        public void DeleteOriginal(MediaFile oFile)
        {
            // Reject the device root and identifiers from another source before constructing a delete request.
            string strSourceId;

            if (!AllowDeletion ||
                String.IsNullOrEmpty(oFile.Location) ||
                oFile.Location.Equals("DEVICE") ||
                !m_oDeletionSources.TryGetValue(oFile.Location, out strSourceId) ||
                !strSourceId.Equals(oFile.SourceDeviceId, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(Properties.Resources.InvalidDeletionSource);
            }

            Wpd.IPortableDeviceContent iContent = null;
            Wpd.IPortableDevicePropVariantCollection iResults = null;

            Wpd.IPortableDevicePropVariantCollection ids =
                (Wpd.IPortableDevicePropVariantCollection)new Wpd.PortableDevicePropVariantCollectionClass();

            try
            {
                // The WPD deletion API takes a collection even when only one object is selected.
                m_oDevice.Content(out iContent);
                Wpd.PROPVARIANT id = new Wpd.PROPVARIANT
                {
                    vt = (short)VarEnum.VT_LPWSTR,
                    data = Marshal.StringToCoTaskMemUni(oFile.Location)
                };

                try
                { 
                    ids.Add(ref id);
                }
                finally
                {
                    Wpd.PROPVARIANT.PropVariantClear(ref id);
                }

                // WPD_DELETE_NO_RECURSION. Never delete a folder tree.
                // A successful call can still report an individual failure in the returned status collection.
                iContent.Delete(
                    0,
                    ids,
                    out iResults);

                if (iResults != null)
                {
                    // Inspect the per-object result before accepting the deletion as confirmed.
                    Wpd.PROPVARIANT status;
                    iResults.GetAt(0, out status);

                    try
                    {
                        if (status.vt != (short)VarEnum.VT_ERROR || status.error != 0)
                            throw new IOException(string.Format(Properties.Resources.DeletionNotConfirmed, oFile.FileName));
                    }
                    finally
                    {
                        Wpd.PROPVARIANT.PropVariantClear(ref status);
                    }
                }
            }
            finally
            {
                Release(iResults);
                Release(ids);
                Release(iContent);
            }
        }


        //===================================================================================================
        /// <summary>
        /// Reads the display name associated with a device object.
        /// </summary>
        /// <param name="iValues">The values of a media file</param>
        /// <returns>The name</returns>
        //===================================================================================================
        private static string ReadObjectName(
            Wpd.IPortableDeviceValues iValues
            )
        {
            string strName = null;

            Key oOriginal = ObjectKey(12), 
                oDisplay = ObjectKey(4);

            try
            {
                iValues.GetStringValue(ref oOriginal, out strName);
            }
            catch (COMException oError) 
            when (!IsDisconnect(oError))
            {
            }

            // Some drivers expose only the display name when the original filename is unavailable.
            if (String.IsNullOrEmpty(strName))
            {
                try
                {
                    iValues.GetStringValue(ref oDisplay, out strName);
                }
                catch (COMException oError) 
                when (!IsDisconnect(oError))
                {
                }
            }

            return strName;
        }

        //===================================================================================================
        /// <summary>
        /// Reads metadata of a file and constructs a media file object
        /// </summary>
        /// <param name="iValues">The values of media file</param>
        /// <param name="strId">Session object identifier of the source file.</param>
        /// <param name="strSourceId">Persistent device or storage identity for the history.</param>
        /// <param name="strSourceDirectory">Original folder path reported by the portable device.</param>
        /// <returns>The media file</returns>
        //===================================================================================================
        internal MediaFile ReadMetadata(
            Wpd.IPortableDeviceValues iValues,
            string strId, 
            string strSourceId,
            string strSourceDirectory = ""
            )
        {
            string strName = ReadObjectName(iValues);
            Key oSizeKey = ObjectKey(11);

            // Keep unknown length distinct from a genuinely empty file so analysis can use the local copy.
            long lLength = -1;

            try
            {
                ulong lBytes;
                iValues.GetUnsignedLargeIntegerValue(ref oSizeKey, out lBytes);
                lLength = checked((long)lBytes);
            }
            catch (COMException oError) 
            when (!IsDisconnect(oError))
            {
                // ignore, size is optional on some devices.
            } 

            // Keep the modification time separate from the date used to name the group.
            DateTime? dtmAuthored = ReadDate(iValues, 20);
            DateTime? dtmCreated = ReadDate(iValues, 18);
            DateTime? dtmModified = ReadDate(iValues, 19);

            return new MediaFile(
                strName,
                lLength,
                dtmModified ?? dtmCreated ?? dtmAuthored ?? DateTime.MinValue,
                strSourceId,
                strId,
                strSourceDirectory,
                dtmAuthored ?? dtmCreated);
        }

        //===================================================================================================
        /// <summary>
        /// Reads one optional WPD date without substituting the import date.
        /// </summary>
        /// <param name="iValues">Properties returned for this object.</param>
        /// <param name="uId">WPD object property identifier.</param>
        //===================================================================================================
        private static DateTime? ReadDate(
            Wpd.IPortableDeviceValues iValues,
            uint uId
            )
        {
            Key oKey = ObjectKey(uId);
            try
            {
                // Use the explicit native union so both WPD timestamp representations work.
                Wpd.PROPVARIANT oValue;
                iValues.GetValue(ref oKey, out oValue);
                try
                {
                    DateTime dtmValue;

                    // Drivers expose timestamps as either OLE dates or Windows file times.
                    if (oValue.vt == (short)VarEnum.VT_DATE && oValue.date != 0)
                        dtmValue = DateTime.FromOADate(oValue.date);
                    else if (oValue.vt == (short)VarEnum.VT_FILETIME && oValue.fileTime > 0)
                        dtmValue = DateTime.FromFileTime(oValue.fileTime);
                    else
                        return null;

                    // Exclude the Windows file-time epoch used by some drivers for unknown dates.
                    if (dtmValue.Year > 1601)
                        return dtmValue;
                }
                finally
                {
                    Wpd.PROPVARIANT.PropVariantClear(ref oValue);
                }
            }
            catch (COMException oError) 
            when (!IsDisconnect(oError)) { } // Optional property missing.
            catch (ArgumentException) { } // Out of range timestamp.
            return null;
        }

        //===================================================================================================
        /// <summary>
        /// Opens the default resource of a WPD object and copies its bytes to the destination.
        /// </summary>
        /// <param name="iResources">Resource interface of the connected device.</param>
        /// <param name="strId">Session object identifier of the source file.</param>
        /// <param name="oOutputStream">Stream receiving the original file contents.</param>
        /// <param name="iDestination">The import destination</param>
        //===================================================================================================
        private void Download(
            Wpd.IPortableDeviceResources iResources,
            string strId,
            Stream oOutputStream,
            IImportDestination iDestination
            )
        {
            // Request the default resource of the media object so the copy contains the original data.
            Key oResource = new Key { fmtid = new Guid("E81E79BE-34F0-41BF-B53F-F1A06AE87842"), pid = 0 };

            uint uOptimal;

            System.Runtime.InteropServices.ComTypes.IStream iStream;

            iResources.GetStream(
                strId,
                ref oResource,
                0,
                out uOptimal,
                out iStream);

            try
            {
                // Respect smaller driver requests while keeping every read within the reusable buffer.
                int iChunk = 
                    uOptimal > 0 && uOptimal < m_aBuffer.Length ? 
                    (int)uOptimal : m_aBuffer.Length;

                CopyStream(
                    iStream,
                    oOutputStream,
                    m_aBuffer, 
                    iChunk, 
                    iDestination
                );
            }
            finally
            {
                Release(iStream);
            }
        }


        //===================================================================================================
        /// <summary>
        /// Copies the device stream until the end of the resource or a cancellation request.
        /// </summary>
        /// <param name="iInputStream">COM stream opened on the device resource.</param>
        /// <param name="oOutputStream">Destination stream that receives the downloaded bytes.</param>
        /// <param name="aBuffer">Reusable byte array for COM reads.</param>
        /// <param name="nBufferSize">Maximum bytes to request per read, bounded by the buffer length.</param>
        /// <param name="iDestination">Import session queried for cancellation between reads.</param>
        /// <remarks>Unsafe because plain pointer is used for read</remarks>
        //===================================================================================================
        internal static unsafe void CopyStream(
            System.Runtime.InteropServices.ComTypes.IStream iInputStream,
            Stream oOutputStream, 
            byte[] aBuffer,
            int nBufferSize,
            IImportDestination iDestination)
        {
            while (!iDestination.CancellationPending)
            {
                int nRead = 0;

                // COM writes the actual byte count through this pointer. A short read can still contain valid data.
                iInputStream.Read(aBuffer, nBufferSize, (IntPtr)(&nRead));

                if (nRead == 0) 
                    break;

                oOutputStream.Write(aBuffer, 0, nRead);
            }
        }
    }
}

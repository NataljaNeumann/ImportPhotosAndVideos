using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PortableDeviceApiLib;
using System.Runtime.InteropServices;
using System.IO;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// This class maybe will transfer files from portable devices, like smartphones
    /// </summary>
    //*******************************************************************************************************
    public class PortableDeviceFileTransfer : IDeviceFileTransfer
    {
        //===================================================================================================
        /// <summary>
        /// Id of the device
        /// </summary>
        string m_strDeviceId;

        //===================================================================================================
        /// <summary>
        /// Portble device
        /// </summary>
        PortableDeviceApiLib.PortableDevice oDevice = new PortableDeviceApiLib.PortableDevice();

        //===================================================================================================
        /// <summary>
        /// Content of the device
        /// </summary>
        PortableDeviceApiLib.IPortableDeviceContent m_iContent;

        //===================================================================================================
        /// <summary>
        /// Constructs a new portable device transfer object
        /// </summary>
        /// <param name="strDeviceId">Device id of portable device</param>
        //===================================================================================================
        public PortableDeviceFileTransfer(string strDeviceId)
        {
            m_strDeviceId = strDeviceId;
        }

        //===================================================================================================
        /// <summary>
        /// Connect the device
        /// </summary>
        /// <returns>true iff the operation succeeded</returns>
        //===================================================================================================
        public bool Connect()
        {
            try
            {
                // Create an instance of IPortableDeviceValues
                var clientInfo = (PortableDeviceApiLib.IPortableDeviceValues)Activator.CreateInstance(
                    Type.GetTypeFromCLSID(new Guid("0C15D503-D017-47CE-9016-7B3F978721CC")));

                // Open the device and connect to it
                oDevice.Open(m_strDeviceId, clientInfo);                
                oDevice.Content(out m_iContent);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Disconnect the device
        /// </summary>
        //===================================================================================================
        public void Disconnect()
        {
            oDevice.Close();
        }

        //===================================================================================================
        /// <summary>
        /// Starts import of files from the device
        /// </summary>
        /// <param name="iDest">Import destination</param>
        //===================================================================================================
        public void StartImport(
            IImportDestination iDest
            )
        {
            TraverseRecursive(WPD_DEVICE_OBJECT_ID, m_iContent, iDest);
        }


        public static readonly Guid WPD_CONTENT_TYPE_ALL = new Guid("80E170D2-1055-4A3E-B952-82CC4F8A8689"); // Represents all object types
        public static readonly Guid WPD_CONTENT_TYPE_FOLDER = new Guid("27E2E392-A111-48E0-AB0C-E17705A05F85"); // Represents a folder
        public static readonly Guid WPD_CONTENT_TYPE_IMAGE = new Guid("EF2107D5-A52A-4243-A26B-62D4176D760E"); // Represents an image
        public static readonly Guid WPD_CONTENT_TYPE_VIDEO = new Guid("9261B03C-3D78-4519-85E3-02C5E1DD2305"); // Represents a video
        public static readonly Guid WPD_CONTENT_TYPE_AUDIO = new Guid("4AD2C85E-5E2D-45E5-8830-4565ACB732EC"); // Represents an audio file
        public static readonly Guid WPD_CONTENT_TYPE_DOCUMENT = new Guid("680ADF52-950A-4041-9B41-65E393648155"); // Represents a document
        public static readonly Guid WPD_CONTENT_TYPE_GENERIC_FILE = new Guid("0085E0A6-8D34-45D7-BC5C-4A8EFB4755E9"); // Represents a generic file
        public static readonly Guid WPD_CONTENT_TYPE_PLAYLIST = new Guid("1A33F7E4-AF13-48F5-994E-77B5E7F31739"); // Represents a playlist
        public static readonly Guid WPD_CONTENT_TYPE_IMAGE_ALBUM = new Guid("75793148-15F5-4A30-A813-54ED8A37E226"); // Represents an image album
        public static readonly Guid WPD_CONTENT_TYPE_AUDIO_ALBUM = new Guid("AA18737E-5009-48FA-AE21-85F24383B4E6"); // Represents an audio album
        public static readonly Guid WPD_CONTENT_TYPE_VIDEO_ALBUM = new Guid("012B0DB7-D4C1-45D6-B081-94B87779614F"); // Represents a video album
        public static readonly Guid WPD_CONTENT_TYPE_MEMO = new Guid("9CD20ECF-3B50-414F-A641-E473FFE45751"); // Represents a memo
        public static readonly Guid WPD_CONTENT_TYPE_CALENDAR = new Guid("A1FD5967-6023-49A0-9DF1-F66D780484A3"); // Represents a calendar
        public static readonly Guid WPD_CONTENT_TYPE_CONTACT = new Guid("EABA8313-4525-4707-9F0E-87C6808E9435"); // Represents a contact
        public static readonly Guid WPD_CONTENT_TYPE_TASK = new Guid("63252F2C-887F-4CB6-B1AC-D29855DCEF6C"); // Represents a task
        public static readonly Guid WPD_CONTENT_TYPE_EMAIL = new Guid("8038044A-7E51-4F8F-883D-1D0623D14533"); // Represents an email
        public static readonly Guid WPD_CONTENT_TYPE_CERTIFICATE = new Guid("DC3876E8-A948-4060-9050-CBD7B7E5E759"); // Represents a certificate
        public static readonly Guid WPD_CONTENT_TYPE_MEDIA_CAST = new Guid("9B174B35-40FF-4393-8D3B-2FC6F8E2FE3E"); // Represents a media cast
        public static readonly Guid WPD_CONTENT_TYPE_TELEVISION = new Guid("60A169CF-F2AE-4E21-9375-9677F11C1C6E"); // Represents a television recording
        public static readonly Guid WPD_CONTENT_TYPE_PROGRAM = new Guid("4D545C32-BFD9-4E0F-911D-1721A8219AEB"); // Represents a program
        public static readonly Guid WPD_CONTENT_TYPE_NETWORK_ASSOCIATION = new Guid("031DA7EE-18C8-4205-847E-89A117F45D39"); // Represents a network association
        public static readonly Guid WPD_CONTENT_TYPE_WIRELESS_PROFILE = new Guid("0BAC070A-9F5F-4DA4-A8F6-3DFE4B305A47"); // Represents a wireless profile
        public static readonly Guid WPD_CONTENT_TYPE_FUNCTIONAL_OBJECT = new Guid("99ED0160-17FF-4C44-9D98-ABB1B551C09E"); // Represents a functional object
        public static readonly Guid WPD_CONTENT_TYPE_INTERNAL_STORAGE_ROOT = new Guid("99ED0160-17FF-4C44-9D98-1D7A6F941921");

        // The ID of the device root object.
        public const string WPD_DEVICE_OBJECT_ID = "DEVICE";

        // GUIDs used for PortableDeviceApiLib properties
        public static readonly Guid WPD_CATEGORY_OBJECT_PROPERTIES = new Guid("3F8A2B70-7A8D-4E42-B27E-2EBAE897382E");
        public static readonly Guid WPD_CATEGORY_OBJECT_RESOURCES = new Guid("E81E79BE-34F0-41BF-B53F-F1A06A95926C");

        public static _tagpropertykey WPD_RESOURCE_DEFAULT = new _tagpropertykey
        {
            fmtid = new Guid("C8F604A2-5F9B-48D8-8675-924893C6BA2D"),
            pid = 0
        };

        public static _tagpropertykey WPD_OBJECT_ID = new _tagpropertykey
        {
            fmtid = new Guid("EF6B490D-5CD8-437A-AFFC-DA8B60EE4A3C"),
            pid = 2
        };

        public static _tagpropertykey WPD_OBJECT_PARENT_ID = new _tagpropertykey
        {
            fmtid = new Guid("EF6B490D-5CD8-437A-AFFC-DA8B60EE4A3C"),
            pid = 3
        };

        public static _tagpropertykey WPD_OBJECT_NAME = new _tagpropertykey
        {
            fmtid = new Guid("EF6B490D-5CD8-437A-AFFC-DA8B60EE4A3C"),
            pid = 4
        };

        public static _tagpropertykey WPD_OBJECT_CONTENT_TYPE = new _tagpropertykey
        {
            fmtid = new Guid("EF6B490D-5CD8-437A-AFFC-DA8B60EE4A3C"),
            pid = 7
        };

        public static _tagpropertykey WPD_OBJECT_DATE_MODIFIED = new _tagpropertykey
        {
            fmtid = new Guid("F0422A9C-5DC8-4440-B5BD-5DF28835658A"),
            pid = 8
        };

        public static _tagpropertykey WPD_OBJECT_SIZE = new _tagpropertykey
        {
            fmtid = new Guid("EF6B490D-5CD8-437A-AFFC-DA8B60EE4A3C"),
            pid = 11
        };

        public static _tagpropertykey WPD_OBJECT_ORIGINAL_FILE_NAME = new _tagpropertykey
        {
            fmtid = new Guid("EF6B490D-5CD8-437A-AFFC-DA8B60EE4A3C"),
            pid = 12
        };



        void DownloadFile(IPortableDeviceResources resources, string objectId, IImportDestination iDest, string strName, DateTime dtmLastWriteTime, long lSize)
        {
            IStream deviceStream = null;
            uint optimalBufferSize = 0;

            try
            {
                try
                {
                    // Get the file stream from the device
                    resources.GetStream(objectId, ref WPD_RESOURCE_DEFAULT, 0, ref optimalBufferSize, out deviceStream);
                }
                catch (COMException ex)
                {
                    Console.WriteLine("Error accessing resource: " + ex.Message + " (HRESULT: " + ex.ErrorCode + ")");
                    return;
                }

                bool bSucceeded = false;
                try
                {
                    if (iDest.StartImport(strName, dtmLastWriteTime, lSize, m_strDeviceId))
                    {

                        byte[] buffer = new byte[optimalBufferSize]; // Allocate a managed byte array

                        unsafe
                        {
                            fixed (byte* pBuffer = buffer) // Pin the managed buffer in memory
                            {
                                while (true)
                                {
                                    uint bytesRead = 0;

                                    // Use the pointer to pass the buffer to RemoteRead
                                    deviceStream.RemoteRead(out *pBuffer, (uint)buffer.Length, out bytesRead);

                                    if (bytesRead == 0) // End of stream
                                    {
                                        break;
                                    }

                                    // Write the data to the local file
                                    iDest.Write(buffer, 0, (int)bytesRead);
                                }
                            }
                        }
                        bSucceeded = true;
                    }

                }
                finally
                {
                    iDest.EndImport(bSucceeded);
                }
            }
            finally
            {
                if (deviceStream != null)
                {
                    Marshal.ReleaseComObject(deviceStream);
                }
            }
        }

        void TraverseRecursive(string parentObjectID, PortableDeviceApiLib.IPortableDeviceContent iContent, IImportDestination iDest)
        {
            PortableDeviceApiLib.IEnumPortableDeviceObjectIDs objectIds;
            iContent.EnumObjects(0u, parentObjectID, null, out objectIds);

            string objectId;
            uint fetched = 0;
            while (true)
            {
                objectIds.Next(1, out objectId, ref fetched);
                if (fetched == 0)
                    return;

                // Get properties of the object
                IPortableDeviceProperties properties;
                iContent.Properties(out properties);


                var keys = (IPortableDeviceKeyCollection)new PortableDeviceTypesLib.PortableDeviceKeyCollection();


                keys.Add(ref WPD_OBJECT_NAME);
                keys.Add(ref WPD_OBJECT_CONTENT_TYPE);


                IPortableDeviceValues values;
                properties.GetValues(objectId, keys, out values);

                // Retrieve file name
                string name;
                values.GetStringValue(ref WPD_OBJECT_NAME, out name);

                Console.WriteLine("Found object: " + name);

                // Get the object's content type
                Guid contentType;
                values.GetGuidValue(ref WPD_OBJECT_CONTENT_TYPE, out contentType);

                if (contentType == WPD_CONTENT_TYPE_FOLDER || contentType == WPD_CONTENT_TYPE_INTERNAL_STORAGE_ROOT)
                {
                    // Recurse into folder
                    Console.WriteLine("Entering folder: " + name);
                    TraverseRecursive(objectId, iContent, iDest); // Recursive call
                }
                else if (contentType == WPD_CONTENT_TYPE_IMAGE)
                {
                    // Handle file (e.g., download the image)
                    Console.WriteLine("Found file: " + name);
                }

                // Logic to download the file (e.g., check extension and use IPortableDeviceResources)
                if (name.EndsWith(".jpg", StringComparison.InvariantCultureIgnoreCase))
                {
                    Console.WriteLine("JPEG file found: " + name);

                    if (iDest.IsFileInteresting(name, new DateTime(), 0, m_strDeviceId))
                    {
                        IPortableDeviceResources resources;
                        iContent.Transfer(out resources);

                        DownloadFile(resources, objectId, iDest, name, new DateTime(), 0);
                    }

                    // Use IPortableDeviceResources to download
                }

            }

        }

    }


    /*
public class PortableDeviceFileTransfer : IDeviceFileTransfer
{
    private PortableDeviceManager _deviceManager;
    private IPortableDevice _device;
    private IPortableDeviceContent _deviceContent;
    //private IPortableDeviceProperties _deviceProperties;

    public string DeviceName { get; private set; }

    public PortableDeviceFileTransfer()
    {
        _deviceManager = (IPortableDeviceManager)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("A1567595-4C2F-4574-A6FA-ECEF917B9A40")));
    }

    public bool Connect()
    {
        try
        {
            uint deviceCount = 0;
            _deviceManager.GetDevices(null, ref deviceCount);

            if (deviceCount == 0)
            {
                Console.WriteLine("No devices connected.");
                return false;
            }

            string[] deviceIds = new string[deviceCount];
            IntPtr deviceIdsPtr = Marshal.AllocHGlobal((int)(deviceCount * Marshal.SizeOf(typeof(IntPtr))));

            _deviceManager.GetDevices(deviceIdsPtr, ref deviceCount);
            Marshal.Copy(deviceIdsPtr, deviceIds, 0, (int)deviceCount);

            // Connect to the first device
            string deviceId = Marshal.PtrToStringUni(deviceIds[0]);
            DeviceName = deviceId;

            _device = (IPortableDevice)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("728A21C5-3D9E-48D7-9810-864848F0F404")));
            PortableDeviceApiLib.PortableDeviceValues clientValues = new PortableDeviceApiLib.PortableDeviceValues();
            _device.Open(deviceId, clientValues);

            _device.Content(out _deviceContent);
            _deviceContent.Properties(out _deviceProperties);

            Marshal.FreeHGlobal(deviceIdsPtr);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error connecting to device: "+ex.Message);
            return false;
        }
    }

    public void Disconnect()
    {
        if (_device != null)
        {
            _device.Close();
            Console.WriteLine("Disconnected from device: "+DeviceName);
        }
    }

    public List<IMediaFile> ListMediaFiles()
    {
        List<IMediaFile> mediaFiles = new List<IMediaFile>();

        try
        {
            // Get all objects (files/folders) on the device
            IEnumPortableDeviceObjectIDs objectEnum;
            _deviceContent.EnumObjects(0, PortableDeviceApiLib.WPD_DEVICE_OBJECT_ID, null, out objectEnum);

            string objectId;
            while (objectEnum.Next(1, out objectId, null) == 0)
            {
                // Retrieve properties for the object
                IPortableDeviceValues properties;
                _deviceProperties.GetValues(objectId, null, out properties);

                // Extract file metadata
                string fileName;
                properties.GetStringValue(PortableDeviceApiLib.WPD_OBJECT_NAME, out fileName);

                ulong fileSize;
                properties.GetUnsignedLargeIntegerValue(PortableDeviceApiLib.WPD_OBJECT_SIZE, out fileSize);

                string fileType;
                properties.GetStringValue(PortableDeviceApiLib.WPD_OBJECT_FORMAT, out fileType);

                mediaFiles.Add(new MediaFile(fileName, (long)fileSize, fileType));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error listing media files: "+ex.Message);
        }

        return mediaFiles;
    }

    public bool TransferFile(IMediaFile mediaFile, string destinationPath)
    {
        try
        {
            // Get the file resource
            IPortableDeviceResources resources;
            _deviceContent.Transfer(out resources);

            PortableDeviceApiLib.IStream sourceStream;
            uint optimalBufferSize;
            resources.GetStream(mediaFile.FileName, PortableDeviceApiLib.WPD_RESOURCE_DEFAULT, 0, out sourceStream, out optimalBufferSize);

            // Save the file to the destination
            using (FileStream destinationStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write))
            {
                byte[] buffer = new byte[optimalBufferSize];
                int bytesRead;
                do
                {
                    sourceStream.Read(buffer, 0, buffer.Length);
                    destinationStream.Write(buffer, 0, buffer.Length);
                } while (bytesRead > 0);
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error transferring file: "+ex.Message);
            return false;
        }
    }
}*/
}

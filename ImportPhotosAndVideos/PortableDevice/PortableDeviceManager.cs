using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Objects of this class scan for portable devices
    /// </summary>
    //*******************************************************************************************************
    class PortableDeviceManager
    {
        [DllImport("ole32.dll")]
        private static extern int CoCreateInstance(
            [In] ref Guid rclsid,
            [In, MarshalAs(UnmanagedType.IUnknown)] object pUnkOuter,
            uint dwClsContext,
            [In] ref Guid riid,
            [Out, MarshalAs(UnmanagedType.Interface)] out object ppv);

        //===================================================================================================
        /// <summary>
        /// Contains a com object, that 
        /// </summary>
        private IPortableDeviceManager m_iPortableDeviceManager;

        //===================================================================================================
        /// <summary>
        /// Creates a new portable device manager object
        /// </summary>
        public PortableDeviceManager()
        {
            Guid CLSID_PortableDeviceManager = new Guid("0AF10CEC-2ECD-4B92-9581-34F6AE0637F3");
            Guid IID_IPortableDeviceManager = new Guid("A1567595-4C2F-4574-A6FA-ECEF917B9A40");


            object rawObject = null;

            int hr = CoCreateInstance(
                ref CLSID_PortableDeviceManager,
                null,
                1, // CLSCTX_INPROC_SERVER
                ref IID_IPortableDeviceManager,
                out rawObject);

            if (hr >= 0 && rawObject != null)
            {
                m_iPortableDeviceManager = (IPortableDeviceManager)rawObject;
            }
        }
 
        //===================================================================================================
        /// <summary>
        /// Returns the ids of attached devices
        /// </summary>
        /// <returns>An array with device IDs</returns>
        //===================================================================================================
        public string[] GetDevices()
        {
            // Example usage of the device manager
            uint uCount = 0;
            m_iPortableDeviceManager.GetDevices(null, ref uCount);

            if (uCount > 0)
            {
                string[] aDeviceIds = new string[uCount];
                m_iPortableDeviceManager.GetDevices(aDeviceIds, ref uCount);

                for (int i = 0; i < uCount; i++)
                {
                    Console.WriteLine("Device "+(i + 1)+": "+(aDeviceIds[i]));
                }

                return aDeviceIds;
            }

            return new string[] { };
        }

        //===================================================================================================
        /// <summary>
        /// Refreshes list of devices
        /// </summary>
        //===================================================================================================
        public void RefreshDeviceList()
        {
            m_iPortableDeviceManager.RefreshDeviceList();
        }

        //===================================================================================================
        /// <summary>
        /// Gets friendly name for a device
        /// </summary>
        /// <param name="strPnPDeviceID">Id of the device</param>
        /// <returns>Friendly name of the device</returns>
        //===================================================================================================
        public string GetDeviceFriendlyName(
            string strPnPDeviceID
            )
        {
            uint cchDeviceFriendlyName = 0;
            m_iPortableDeviceManager.GetDeviceFriendlyName(strPnPDeviceID, null, ref cchDeviceFriendlyName);
            StringBuilder oResult = new StringBuilder((int)cchDeviceFriendlyName);
 
            m_iPortableDeviceManager.GetDeviceFriendlyName(strPnPDeviceID, oResult, ref cchDeviceFriendlyName);
            return oResult.ToString();
        }


        //===================================================================================================
        /// <summary>
        /// Gets description for a portable device
        /// </summary>
        /// <param name="strPnpDeviceID">Id of the device</param>
        /// <returns>Description of the device</returns>
        //===================================================================================================
        public string GetDeviceDescription(
            string strPnpDeviceID
            )
        {
            uint cchDeviceDescription = 0;
            m_iPortableDeviceManager.GetDeviceDescription(strPnpDeviceID, null, ref cchDeviceDescription);
            StringBuilder oResult = new StringBuilder((int)cchDeviceDescription);

            m_iPortableDeviceManager.GetDeviceDescription(strPnpDeviceID, oResult, ref cchDeviceDescription);
            return oResult.ToString();
        }

        //===================================================================================================
        /// <summary>
        /// Gets manufacturer of the device
        /// </summary>
        /// <param name="strPnpDeviceID">Id of the device</param>
        /// <returns>Manufacturer of the device</returns>
        //===================================================================================================
        public string GetDeviceManufacturer(
            string strPnpDeviceID
            )
        {
            uint cchDeviceManufacturer = 0;
            m_iPortableDeviceManager.GetDeviceManufacturer(strPnpDeviceID, null, ref cchDeviceManufacturer);
            StringBuilder oResult = new StringBuilder((int)cchDeviceManufacturer);

            m_iPortableDeviceManager.GetDeviceManufacturer(strPnpDeviceID, oResult, ref cchDeviceManufacturer);
            return oResult.ToString();
        }

        //===================================================================================================
        /// <summary>
        /// Gets a property of the device, if supported by the device driver
        /// </summary>
        /// <param name="strPnpDeviceID">Id of the device</param>
        /// <param name="strDevicePropertyName">Name of the property</param>
        /// <returns>Value of the property</returns>
        //===================================================================================================
        public string GetDeviceProperty(string strPnpDeviceID, string strDevicePropertyName)
        {
            uint cchDeviceProperty = 0;
            m_iPortableDeviceManager.GetDeviceProperty(strPnpDeviceID, strDevicePropertyName, null, ref cchDeviceProperty);
            StringBuilder oResult = new StringBuilder((int)cchDeviceProperty);

            m_iPortableDeviceManager.GetDeviceProperty(strPnpDeviceID, strDevicePropertyName, oResult, ref cchDeviceProperty);
            return oResult.ToString();
        }

        //===================================================================================================
        /// <summary>
        /// Returns a list of private devices
        /// </summary>
        /// <returns></returns>
        //===================================================================================================
        public string[] GetPrivateDevices()
        {
            // Example usage of the device manager
            uint uCount = 0;
            m_iPortableDeviceManager.GetPrivateDevices(null, ref uCount);

            if (uCount > 0)
            {
                string[] aDeviceIds = new string[uCount];
                m_iPortableDeviceManager.GetPrivateDevices(aDeviceIds, ref uCount);

                for (int i = 0; i < uCount; i++)
                {
                    Console.WriteLine("Device " + (i + 1) + ": " + (aDeviceIds[i]));
                }

                return aDeviceIds;
            }

            return new string[] { };
        }
    }
}

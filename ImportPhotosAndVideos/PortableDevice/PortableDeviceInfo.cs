using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Represents information about a portable device detected via the WPD API.
    /// </summary>
    //*******************************************************************************************************
    public class PortableDeviceInfo
    {
        //===================================================================================================
        /// <summary>
        /// Gets the unique identifier of the portable device.
        /// Use this value to distinguish devices that share a friendly name.
        /// </summary>
        public readonly string m_strDeviceId;

        //===================================================================================================
        /// <summary>
        /// Gets the friendly name of the portable device.
        /// </summary>
        public readonly string m_strFriendlyName;

        //===================================================================================================
        /// <summary>
        /// Gets the type of the portable device (e.g., Smartphone, Camera, Tablet).
        /// This label is for presentation. Use the device ID when opening a session.
        /// </summary>
        public readonly string m_strDeviceType;

        //===================================================================================================
        /// <summary>
        /// Initializes a new instance of the PortableDeviceInfo class.
        /// </summary>
        /// <param name="strDeviceId">The unique identifier of the portable device.</param>
        /// <param name="strFriendlyName">The friendly name of the portable device.</param>
        /// <param name="strDeviceType">The type of the portable device.</param>
        //===================================================================================================
        public PortableDeviceInfo(string strDeviceId, string strFriendlyName, string strDeviceType)
        {
            m_strDeviceId = strDeviceId;
            m_strFriendlyName = strFriendlyName;
            m_strDeviceType = strDeviceType;
        }
    }
}

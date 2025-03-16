using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImportPhotosAndVideos
{
    /// <summary>
    /// Represents an item in the ComboBox, containing the device name, icon key, ID, and type.
    /// </summary>
    public class ComboBoxItem
    {
        /// <summary>The display name of the device.</summary>
        public readonly string m_strName;
        /// <summary>The key for the associated icon in the ImageList.</summary>
        public readonly string m_strIconKey; 

        /// <summary>The unique identifier of the device (e.g., drive letter or WPD Device ID).</summary>
        public readonly string m_strDeviceId; 

        /// <summary>The type of the device (e.g., Smartphone, USB Drive, Camera).</summary>
        public readonly string m_strDeviceType;

        /// <summary>
        /// Initializes a new instance of the ComboBoxItem class.
        /// </summary>
        /// <param name="strName">The display name of the device.</param>
        /// <param name="strIconKey">The key for the associated icon.</param>
        /// <param name="strDeviceId">The unique identifier of the device.</param>
        /// <param name="strDeviceType">The type of the device.</param>
        public ComboBoxItem(string strName, string strIconKey, string strDeviceId, string strDeviceType)
        {
            m_strName = strName;
            m_strIconKey = strIconKey;
            m_strDeviceId = strDeviceId;
            m_strDeviceType = strDeviceType;
        }

        /// <summary>
        /// Returns a string representation of the ComboBox item.
        /// </summary>
        /// <returns>The device name with its type in parentheses.</returns>
        public override string ToString()
        {
            return m_strName + " (" + m_strDeviceType + ")";
        }
    }
}

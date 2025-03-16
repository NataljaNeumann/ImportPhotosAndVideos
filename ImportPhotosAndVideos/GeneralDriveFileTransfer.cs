using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace ImportPhotosAndVideos
{
/*
    public class GeneralDriveFileTransfer : IDeviceFileTransfer
    {
        string m_strDeviceName;
        public string DeviceName 
        {
            get
            {
                return m_strDeviceName;
            }
            private set
            {
                m_strDeviceName = value;
            }
        }

        public GeneralDriveFileTransfer(string deviceName)
        {
            DeviceName = deviceName;
        }

        public bool Connect()
        {
            // Check if the device/drive exists
            return Directory.Exists(DeviceName);
        }

        public void Disconnect()
        {
            // Any specific cleanup logic if needed
        }

        public bool TransferFile(string sourcePath, string destinationPath)
        {
            try
            {
                File.Copy(sourcePath, Path.Combine(DeviceName, destinationPath));
                return true;
            }
            catch
            {
                return false;
            }
        }
    }*/
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text;
using System.Management;
using PortableDeviceApiLib;
using System.IO;
//using PortableDeviceTypesLib;
//using PortableDeviceTypesLib;

namespace ImportPhotosAndVideos
{

    static class Program
    {

        //***************************************************************************************************
        /// <summary>
        /// The main entry point for the application
        /// </summary>
        //***************************************************************************************************
        [STAThread]
        static void Main()
        {
            PortableDeviceManager oManager = new PortableDeviceManager();
            foreach (string strDeviceId in oManager.GetDevices())
            {
                string strFriendlyName = oManager.GetDeviceFriendlyName(strDeviceId);
                System.Console.WriteLine(strFriendlyName);
            }

            /* Doesn't work, it seems
            try
            {
                // Using WMI to query Win32_PnPEntity for connected devices
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE PNPClass='USB' ");

                foreach (ManagementObject device in searcher.Get())
                {
                    object oDeviceId = device["DeviceID"];
                    // Getting Device ID
                    string deviceId = oDeviceId != null? oDeviceId.ToString() : null;
                    
                    // Getting Friendly Name
                    object oFreiendlyName = device["Name"];
                    string friendlyName = oFreiendlyName != null? oFreiendlyName.ToString() : null;

                    // Getting Device Type (Class)
                    object oDeviceType = device["PNPClass"];
                    string deviceType = oDeviceType != null? oDeviceType.ToString() : null;


                    // Cross-referencing with Logical Disks
                    ManagementObjectCollection partitions = device.GetRelated("Win32_DiskPartition");
                    foreach (ManagementObject partition in partitions)
                    {
                        ManagementObjectCollection logicalDisks = partition.GetRelated("Win32_LogicalDisk");
                        foreach (ManagementObject disk in logicalDisks)
                        {
                            object oDriveLetter = disk["DeviceID"];
                            string driveLetter = oDriveLetter == null? null: oDriveLetter.ToString();

                            Console.WriteLine("ID: "+deviceId);
                            Console.WriteLine("Name: "+friendlyName);
                            Console.WriteLine("Drive Letter: "+driveLetter);
                        }
                    }

                    Console.WriteLine("ID: " + deviceId);
                    Console.WriteLine("Name: " + friendlyName);
                    Console.WriteLine("Type: " + deviceType);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: "+ ex.Message);
            }

            Console.WriteLine("Finished scanning devices.");
         * */

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ImportPhotosAndVideosForm());
        }

        static void PortableDeviceKeyToString(ref PortableDeviceApiLib._tagpropertykey key, out string keyName)
        {
            // Convert PROPERTYKEY to a readable string (pseudo-code: expand as needed)
            keyName = key.fmtid+"-"+key.pid;
        }
    }
}

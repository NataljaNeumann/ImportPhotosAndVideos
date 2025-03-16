using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Management;
using PortableDeviceApiLib;
using PortableDeviceTypesLib;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos
{
    public partial class ImportPhotosAndVideosForm : Form
    {
        const int WM_DEVICECHANGE = 0x0219;
        const int DBT_DEVICEARRIVAL = 0x8000;
        const int DBT_DEVICEREMOVECOMPLETE = 0x8004;

        private Timer oDeviceScanTimer; // Timer to periodically scan devices
        private ImageList oDeviceIcons; // ImageList for storing icons
        private List<string> aCurrentDeviceList; // Tracks the current list of device IDs


        public ImportPhotosAndVideosForm()
        {
            InitializeComponent();
            InitializeDeviceScanner();
        }


        /// <summary>
        /// Initializes the device scanner, including icons, ComboBox setup, and timer for periodic scans.
        /// </summary>
        private void InitializeDeviceScanner()
        {
            // Initialize ImageList
            oDeviceIcons = new ImageList();
            oDeviceIcons.Images.Add("smartphone", Icon.ExtractAssociatedIcon("smartphone.ico")); // Icon for smartphones
            oDeviceIcons.Images.Add("usb", Icon.ExtractAssociatedIcon("usb.ico")); // Icon for USB drives
            oDeviceIcons.Images.Add("camera", Icon.ExtractAssociatedIcon("camera.ico")); // Icon for cameras

            // Initialize ComboBox
            comboBoxDevices.DrawMode = DrawMode.OwnerDrawFixed;
            comboBoxDevices.DrawItem += ComboBoxDevices_DrawItem;

            // Initialize the device list tracker
            aCurrentDeviceList = new List<string>();

            // Initialize Timer
            oDeviceScanTimer = new Timer();
            oDeviceScanTimer.Interval = 5000; // Scan every 5 seconds
            oDeviceScanTimer.Tick += DeviceScanTimer_Tick;
            oDeviceScanTimer.Start();
        }

        /// <summary>
        /// Event handler for the Timer's Tick event, which updates the device list.
        /// </summary>
        /// <param name="oSender">The source of the event.</param>
        /// <param name="oEventArgs">The event data.</param>
        private void DeviceScanTimer_Tick(object oSender, EventArgs oEventArgs)
        {
            
        }



        /// <summary>
        /// Handles the custom drawing of the ComboBox items, including icons and device names.
        /// </summary>
        /// <param name="oSender">The ComboBox control.</param>
        /// <param name="e">The DrawItemEventArgs containing drawing information.</param>
        private void ComboBoxDevices_DrawItem(object oSender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            ComboBoxItem oItem = (ComboBoxItem)comboBoxDevices.Items[e.Index];
            e.DrawBackground();

            // Draw icon
            Image oIcon = oDeviceIcons.Images[oItem.m_strIconKey];
            if (oIcon != null) e.Graphics.DrawImage(oIcon, e.Bounds.Left, e.Bounds.Top);

            // Draw device name
            e.Graphics.DrawString(oItem.m_strName, comboBoxDevices.Font, Brushes.Black, e.Bounds.Left + 20, e.Bounds.Top);
            e.DrawFocusRectangle();
        }


        //===================================================================================================
        /// <summary>
        /// This is executed when user clicks on select destination folder dialog
        /// </summary>
        /// <param name="oSender">Sender object</param>
        /// <param name="oEventArgs">Event args</param>
        //===================================================================================================
        private void m_btnSelectDestFolder_Click(object oSender, EventArgs oEventArgs)
        {
            if (m_dlgChooseDestinationFolder.ShowDialog() == DialogResult.OK)
            {
                m_tbxDestinationFolder.Text = m_dlgChooseDestinationFolder.SelectedPath;
            }
        }

        private IntPtr deviceNotificationHandle;

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            RegisterForDeviceNotifications();
        }


        protected override void WndProc(ref Message m)
        {

            base.WndProc(ref m);

            if (m.Msg == WM_DEVICECHANGE)
            {
                switch ((int)m.WParam)
                {
                    case DBT_DEVICEARRIVAL:
                        Console.WriteLine("Device attached.");
                        break;

                    case DBT_DEVICEREMOVECOMPLETE:
                        Console.WriteLine("Device detached.");
                        break;
                }
            }
        }

        private void RegisterForDeviceNotifications()
        {
            Guid interfaceGuid = new Guid("eec5ad98-8080-425f-922a-dabf3de3f69a"); // GUID_DEVINTERFACE_USB_DEVICE

            DEV_BROADCAST_DEVICEINTERFACE deviceInterface = new DEV_BROADCAST_DEVICEINTERFACE();
            deviceInterface.dbcc_size = Marshal.SizeOf(deviceInterface);
            deviceInterface.dbcc_devicetype = DBT_DEVTYP_DEVICEINTERFACE;
            deviceInterface.dbcc_classguid = interfaceGuid;

            IntPtr buffer = Marshal.AllocHGlobal(deviceInterface.dbcc_size);
            Marshal.StructureToPtr(deviceInterface, buffer, true);

            deviceNotificationHandle = RegisterDeviceNotification(this.Handle, buffer, DEVICE_NOTIFY_WINDOW_HANDLE);

            if (deviceNotificationHandle == IntPtr.Zero)
            {
                throw new ApplicationException("Failed to register for device notifications.");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            if (deviceNotificationHandle != IntPtr.Zero)
            {
                UnregisterDeviceNotification(deviceNotificationHandle);
            }

            base.Dispose(disposing);
        }

        // Struct for device interface notifications
        [StructLayout(LayoutKind.Sequential)]
        private struct DEV_BROADCAST_DEVICEINTERFACE
        {
            public int dbcc_size;
            public int dbcc_devicetype;
            public int dbcc_reserved;
            public Guid dbcc_classguid;
            public short dbcc_name;
        }

        private const int DBT_DEVTYP_DEVICEINTERFACE = 0x00000005;
        private const int DEVICE_NOTIFY_WINDOW_HANDLE = 0x00000000;

        // P/Invoke declarations
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr RegisterDeviceNotification(IntPtr hRecipient, IntPtr NotificationFilter, uint Flags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool UnregisterDeviceNotification(IntPtr Handle);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    class PortableDevice
    {
        // Pinvoke for CoCreateInstance
        [DllImport("ole32.dll")]
        private static extern int CoCreateInstance(
            ref Guid clsid,
            IntPtr pUnkOuter,
            uint dwClsContext,
            ref Guid riid,
            [MarshalAs(UnmanagedType.Interface)] out IPortableDevice ppv
        );


        public PortableDevice()
        {
            Guid clsid = new Guid("728A21C5-3D9E-48D7-9810-864848F0F404");
            Guid iid = new Guid("625E2DF8-6392-4CF0-9AD1-3CFA5F17775C");

            // Declare the interface pointer
            IPortableDevice comObject = null;

            // Call CoCreateInstance to instantiate the COM object
            int result = CoCreateInstance(
                ref clsid,
                IntPtr.Zero,
                1, // CLSCTX_INPROC_SERVER
                ref iid,
                out comObject
            );

        }

    }
}

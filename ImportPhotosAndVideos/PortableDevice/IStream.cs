using System;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    [ComImport]
    [Guid("0000000c-0000-0000-C000-000000000046")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IStream
    {
        /*
        void Read(
            [Out] IntPtr pv,
            [In] uint cb,
            [Out] out uint pcbRead
        );

        void Write(
            [In] IntPtr pv,
            [In] uint cb,
            [Out] out uint pcbWritten
        );
        */

        // Read method
        [PreserveSig]
        int Read(
            [Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv,
            int cb,
            out int pcbRead);

        // Write method
        [PreserveSig]
        int Write(
            [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv,
            int cb,
            out int pcbWritten);

        void Seek(
            [In] long dlibMove,
            [In] uint dwOrigin,
            [Out] out ulong plibNewPosition
        );

        void SetSize(
            [In] ulong libNewSize
        );

        void CopyTo(
            [In] IStream pstm,
            [In] ulong cb,
            [Out] out ulong pcbRead,
            [Out] out ulong pcbWritten
        );

        void Commit(
            [In] uint grfCommitFlags
        );

        void Revert();

        void LockRegion(
            [In] ulong libOffset,
            [In] ulong cb,
            [In] uint dwLockType
        );

        void UnlockRegion(
            [In] ulong libOffset,
            [In] ulong cb,
            [In] uint dwLockType
        );

        void Stat(
            [Out] out System.Runtime.InteropServices.ComTypes.STATSTG pstatstg,
            [In] uint grfStatFlag
        );

        void Clone(
            [Out] out IStream ppstm
        );
    }
}

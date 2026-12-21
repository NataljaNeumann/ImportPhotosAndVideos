using System;
using System.Runtime.InteropServices;

namespace ImportPhotosAndVideos.PortableDevice
{
    /// <summary>Declares the native stream operations available for a device resource.</summary>
    [ComImport]
    [Guid("0000000c-0000-0000-C000-000000000046")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IStream
    {


        // Read method
        // PreserveSig exposes the HRESULT separately from the byte count, including short reads at EOF.
        /// <summary>Reads bytes starting at the current stream position.</summary>
        /// <param name="pv">Destination buffer for the bytes read.</param>
        /// <param name="cb">Maximum number of bytes to read.</param>
        /// <param name="pcbRead">Receives the actual number of bytes read.</param>
        [PreserveSig]
        int Read(
            [Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv,
            int cb,
            out int pcbRead);

        // Write method
        /// <summary>Writes bytes at the current stream position.</summary>
        /// <param name="pv">Source buffer containing the bytes to write.</param>
        /// <param name="cb">Requested number of bytes to write.</param>
        /// <param name="pcbWritten">Receives the number of bytes accepted.</param>
        [PreserveSig]
        int Write(
            [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv,
            int cb,
            out int pcbWritten);

        // Seek offsets are signed so a caller can move backwards relative to the current position.
        /// <summary>Changes the stream position relative to the selected origin.</summary>
        /// <param name="dlibMove">Signed displacement in bytes.</param>
        /// <param name="dwOrigin">Reference point for the displacement.</param>
        /// <param name="plibNewPosition">Receives the resulting absolute byte position.</param>
        void Seek(
            [In] long dlibMove,
            [In] uint dwOrigin,
            [Out] out ulong plibNewPosition
        );

        /// <summary>Extends or truncates the stream.</summary>
        /// <param name="libNewSize">Requested length in bytes.</param>
        void SetSize(
            [In] ulong libNewSize
        );

        // CopyTo reports both counts because the destination can accept fewer bytes than the source supplied.
        /// <summary>Transfers bytes from the current position to another COM stream.</summary>
        /// <param name="pstm">Receiving stream.</param>
        /// <param name="cb">Maximum number of bytes to transfer.</param>
        /// <param name="pcbRead">Receives the number of source bytes consumed.</param>
        /// <param name="pcbWritten">Receives the number of bytes accepted by the destination.</param>
        void CopyTo(
            [In] IStream pstm,
            [In] ulong cb,
            [Out] out ulong pcbRead,
            [Out] out ulong pcbWritten
        );

        /// <summary>Flushes pending changes to the underlying storage.</summary>
        /// <param name="grfCommitFlags">Commit options controlling how changes are published.</param>
        void Commit(
            [In] uint grfCommitFlags
        );

        /// <summary>Discards uncommitted changes on a transacted stream.</summary>
        void Revert();

        // An unlock request must identify the same byte range and lock type as the original request.
        /// <summary>Restricts access to a range of stream bytes.</summary>
        /// <param name="libOffset">Absolute offset of the first byte.</param>
        /// <param name="cb">Length of the range in bytes.</param>
        /// <param name="dwLockType">Requested access restrictions.</param>
        void LockRegion(
            [In] ulong libOffset,
            [In] ulong cb,
            [In] uint dwLockType
        );

        /// <summary>Releases an existing lock on a range of bytes.</summary>
        /// <param name="libOffset">Starting byte offset used for the lock.</param>
        /// <param name="cb">Length in bytes of the locked range.</param>
        /// <param name="dwLockType">Lock type used in the original request.</param>
        void UnlockRegion(
            [In] ulong libOffset,
            [In] ulong cb,
            [In] uint dwLockType
        );

        /// <summary>Reads the stream size and other storage attributes.</summary>
        /// <param name="pstatstg">Receives the stream statistics.</param>
        /// <param name="grfStatFlag">Options controlling which statistics to return.</param>
        void Stat(
            [Out] out System.Runtime.InteropServices.ComTypes.STATSTG pstatstg,
            [In] uint grfStatFlag
        );

        // A clone shares the underlying data but maintains its own seek position.
        /// <summary>Creates a stream sharing the data with an independent seek position.</summary>
        /// <param name="ppstm">Receives the new stream at the current position.</param>
        void Clone(
            [Out] out IStream ppstm
        );
    }
}

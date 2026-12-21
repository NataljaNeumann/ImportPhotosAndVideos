# Determining the media date

## Order of checks during import

1. `ImportPlanner` checks the name of the main file. If it finds a date, it skips the metadata lookup.
2. `MediaMetadata` looks for a date embedded in the file. For drives, the importer reads directly from the source. For WPD devices, it downloads the main file once to a temporary file in the import root, plans the destinations for the entire group, and moves that same temporary file into place. If the importer is set to skip a previously imported main file, it uses the date stored in the import history when available.
3. If the embedded metadata provides no usable date, the importer checks `DateAuthored`, then `DateCreated`, and finally the modification date for WPD devices. For drives, it uses the modification date.
4. If no date is available, the importer keeps the camera prefix and the original base name. It places the group in the import root or in the original subfolder if that option is selected. If a name conflict occurs, all files in the group receive the same numeric suffix.

The date of the main file determines the names and date-based folder placement of all files in the group.
The modification date remains separate.
The XML attribute `a` can store the content date used to name the file.
The `t` attribute retains the source timestamp.
A computer in a different time zone may display a different local time for the same UTC value.

## Supported formats and metadata

| File in the ImportDestinaion folder | Supported formats and variants |
| --- | --- |
| MediaMetadata.Images.cs | JPEG APP1, PNG eXIf, WebP EXIF, classic TIFF in both byte orders, TIFF-based CR2, NEF, ARW and DNG, and RAF with an embedded JPEG. `DateTimeOriginal` takes precedence over `DateTimeDigitized`. AVI dates come from `IDIT` or `ICRD`. |
| MediaMetadata.Iso.cs | MOV, MP4, M4V and 3GP via the Apple `creationdate` key, `©day`, `mvhd` and `mdhd`. HEIC and HEIF via a contiguous Exif item in the file or in an `idat` box. CR3 via the Canon UUID and `CMT2`. |
| MediaMetadata.Video.cs | MTS and M2TS via AVCHD MDPM records `0x18` and `0x19` in the first video stream detected. MKV and WebM via `Segment/Info/DateUTC`. |

For explicit camera timestamps, the importer uses the calendar date recorded by the camera.
It interprets numeric QuickTime and Matroska timestamps as UTC and converts them to local time to determine the destination folder.
Container timestamps may indicate when the file was exported or re-encoded.
The importer does not read other vendor-specific variants, fragmented HEIF items or separate XMP files.

## Read limits and adding new formats

The shared read helpers limit metadata requests to 4 MiB of data and 32,768 read operations per file.
The AVCHD reader examines only the first MiB.
These limits apply only to metadata lookup.
The importer transfers the entire file.
The metadata readers use the declared sizes of large data blocks to skip over them.
If a reader encounters a malformed or unsupported structure, the importer moves on to the next date source.

To add a format, first add two tests to `TransferTests.cs`.
One should use a file whose modification date differs from its embedded date, and the other should cover truncated data.
Then check that `MediaGroup` recognizes the file extension, map it in `MediaMetadata.Identify`, and call the appropriate reader from `Read`.
Also list any new source files in the classic project file.
The tests use small synthetic examples and do not cover the full range of files produced by real cameras.

## Format references

- [ExifTool – H.264 / AVCHD MDPM](https://exiftool.sourceforge.net/TagNames/H264.html)
- [ExifTool – QuickTime](https://exiftool.sourceforge.net/TagNames/QuickTime.html)
- [Canon CR3 – Structure and CMT2](https://github.com/lclevy/canon_cr3/blob/master/readme.md)
- [RFC 9559 – Matroska DateUTC](https://www.rfc-editor.org/rfc/rfc9559.html#section-5.1.2.11)

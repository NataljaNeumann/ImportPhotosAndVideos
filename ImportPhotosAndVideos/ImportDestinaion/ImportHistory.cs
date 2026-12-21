using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// This class provides means to work with the history of imports for the folder
    /// </summary>
    //*******************************************************************************************************
    internal sealed class ImportHistory
    {
        //===================================================================================================
        /// <summary>
        /// The name of the file that contains the information
        /// </summary>
        internal const string FileName = "ImportedPhotosAndVideos.xml";
        //===================================================================================================
        /// <summary>
        /// The format for the date field
        /// </summary>
        private const string TimestampFormat = "yyyyMMddHHmmssfff";
        //===================================================================================================
        /// <summary>
        /// The path of the file
        /// </summary>
        private readonly string m_strPath;
        //===================================================================================================
        /// <summary>
        /// The list of media files
        /// </summary>
        private readonly List<MediaFile> m_aFiles = new List<MediaFile>();
        //===================================================================================================
        /// <summary>
        /// The time of last write
        /// </summary>
        private DateTime? m_dtmLastWriteTimeUtc;
        //===================================================================================================
        /// <summary>
        /// The count of saved files
        /// </summary>
        private int m_nSavedFilesCount;
        //===================================================================================================
        /// <summary>
        /// The saved referenced devices
        /// </summary>
        private ReferenceTable m_oSavedDevices = new ReferenceTable();
        //===================================================================================================
        /// <summary>
        /// The saved referenced folders
        /// </summary>
        private ReferenceTable m_oFolders = new ReferenceTable();
        //===================================================================================================
        /// <summary>
        /// The used encoding
        /// </summary>
        private static readonly Encoding m_oUtf8Encoding = new UTF8Encoding(false, true);
        //===================================================================================================
        /// <summary>
        /// The end tag
        /// </summary>
        private const string c_strEndTag = "</i>";
        //===================================================================================================
        /// <summary>
        /// The end tag as byte sequence
        /// </summary>
        private static readonly byte[] c_aClosingTag = m_oUtf8Encoding.GetBytes(c_strEndTag);

#if DEBUG
        //===================================================================================================
        /// <summary>
        /// A line break for better debugging of content, in DEBUG configuration
        /// </summary>
        private const string c_strDebugLineBreak = "\n";
#else
        //===================================================================================================
        /// <summary>
        /// No line break in release configuration
        /// </summary>
        private const string c_strDebugLineBreak = "";
#endif
        //===================================================================================================
        /// <summary>
        /// Gets the list of imported media files
        /// </summary>
        internal IEnumerable<MediaFile> Files 
        { 
            get 
            { 
                return m_aFiles; 
            } 
        }

        //===================================================================================================
        /// <summary>
        /// Initializes the in-memory records for a destination history file.
        /// </summary>
        /// <param name="strFolderPath">The folder, which history is cosidered</param>
        //===================================================================================================
        private ImportHistory(
            string strFolderPath
            )
        {
            m_strPath = Path.GetFullPath(Path.Combine(strFolderPath, FileName));
        }

        //===================================================================================================
        /// <summary>
        /// Queues source metadata for inclusion in the next history update.
        /// </summary>
        /// <param name="oFile">The file to add</param>
        /// <exception cref="InvalidDataException">In case the file has no name</exception>
        //===================================================================================================
        internal void Add(
            MediaFile oFile
            )
        {
            if (String.IsNullOrEmpty(oFile.FileName))
            {
                throw new InvalidDataException(Properties.Resources.MissingHistoryFileName);
            }

            // The transfer location is a source path or WPD object ID, never part of the history.
            // A live path or device object ID is session-specific.
            // The history needs only the source identity.
            m_aFiles.Add(
                oFile.Location == null ? oFile : 
                new MediaFile(oFile.FileName, oFile.Size, oFile.LastWriteTime, oFile.SourceDeviceId, null, 
                    oFile.SourceDirectory, oFile.ContentDate)
                );
        }

        //===================================================================================================
        /// <summary>
        /// Checks whether the cached history still belongs to the folder and matches the file on disk.
        /// </summary>
        /// <param name="strFolderPath">Destination folder whose history path and modification time should be checked.</param>
        /// <returns>true iff up to date</returns>
        //===================================================================================================
        internal bool IsCurrent(
            string strFolderPath
            )
        {
            string strTargetFilePath = Path.GetFullPath(Path.Combine(strFolderPath, FileName));

            if (!String.Equals(strTargetFilePath, m_strPath, StringComparison.OrdinalIgnoreCase))
                return false;

            if (m_dtmLastWriteTimeUtc.HasValue) 
                return File.GetLastWriteTimeUtc(m_strPath) == m_dtmLastWriteTimeUtc.Value;

            return !File.Exists(m_strPath);
        }

        //===================================================================================================
        /// <summary>
        /// Loads the UTF-8 import history or initializes an empty history for a new destination.
        /// </summary>
        /// <param name="strFolderPath">Destination folder containing the import history XML file.</param>
        /// <returns>The source records associated with the selected destination.</returns>
        /// <exception cref="InvalidDataException">In case there is a problem with the XML document
        /// </exception>
        //===================================================================================================
        internal static ImportHistory Load(
            string strFolderPath
            )
        {
            ImportHistory oHistory = new ImportHistory(strFolderPath);
            if (!File.Exists(oHistory.m_strPath))
                return oHistory;

            oHistory.m_dtmLastWriteTimeUtc = File.GetLastWriteTimeUtc(oHistory.m_strPath);
            using (FileStream oInputStream = File.OpenRead(oHistory.m_strPath))
            using (XmlTextReader oReader = new XmlTextReader(oInputStream))
            {
                oReader.DtdProcessing = DtdProcessing.Prohibit;
                oReader.XmlResolver = null;
                oReader.MoveToContent();

                // Appending requires a separate closing tag and UTF-8 byte offsets.
                if (oReader.Name != "i" || oReader.NamespaceURI.Length != 0 ||
                    oReader.IsEmptyElement || oReader.Encoding.CodePage != m_oUtf8Encoding.CodePage)
                    throw new InvalidDataException(string.Format(Properties.Resources.UnknownHistoryFormat, oHistory.m_strPath));

                oHistory.ReadEntries(oReader);
            }

            oHistory.m_nSavedFilesCount = oHistory.m_aFiles.Count;

            return oHistory;
        }

        //===================================================================================================
        /// <summary>
        /// Resolves device and directory references while reading the file records.
        /// </summary>
        /// <param name="oReader">Reader to read from</param>
        //===================================================================================================
        private void ReadEntries(XmlReader oReader)
        {
            oReader.ReadStartElement();

            // Definitions precede the files that refer to them in each appended batch.
            while (oReader.MoveToContent() == XmlNodeType.Element)
            {
                XElement oItem = (XElement)XNode.ReadFrom(oReader);
                if (oItem.HasElements)
                    throw new InvalidDataException(Properties.Resources.NestedHistoryEntry);

                // Device and folder definitions take effect in document order as the file is read.
                if (oItem.Name == "d")
                    m_oSavedDevices.Add(oItem.Value);
                else if (oItem.Name == "p")
                    m_oFolders.Add(oItem.Value);
                else if (oItem.Name == "f")
                {
                    string strDevice = Lookup(m_oSavedDevices.m_oValues, XmlConvert.ToInt32(Required(oItem, "d")));

                    // Resolve both source references before adding the file to the in-memory history.
                    string strFolder = Lookup(m_oFolders.m_oValues, XmlConvert.ToInt32(Required(oItem, "p")));

                    Add(new MediaFile(
                        oItem.Value,
                        XmlConvert.ToInt64(Required(oItem, "s")),
                        oItem.Attribute("t") == null ? DateTime.MinValue : ReadTimestamp(Required(oItem, "t")),
                        strDevice,
                        null,
                        strFolder,
                        oItem.Attribute("a") == null ? (DateTime?)null : ReadTimestamp(Required(oItem, "a"))));
                }
                else
                {
                    throw new InvalidDataException(string.Format(Properties.Resources.UnknownHistoryEntry, oItem.Name));
                }
            }

            oReader.ReadEndElement();

            // Reject trailing data before the next import attempts to replace the closing tag.
            if (oReader.MoveToContent() != XmlNodeType.None)
                throw new InvalidDataException(Properties.Resources.UnexpectedHistoryContent);
        }

        //===================================================================================================
        /// <summary>
        /// Parses the invariant UTC modification timestamp stored in a history record.
        /// </summary>
        /// <param name="strValue">The value as string</param>
        /// <returns>Date and time</returns>
        //===================================================================================================
        private static DateTime ReadTimestamp(
            string strValue
            )
        {
            // The compact timestamp has no zone suffix. Interpret the digits as UTC on every machine.
            return DateTime.ParseExact(strValue, TimestampFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
        }


        //===================================================================================================
        /// <summary>
        /// Checks availability of a required attribute
        /// </summary>
        /// <param name="oItem">Element to check</param>
        /// <param name="strAttributeName">The attribute name</param>
        /// <returns>The value of the attribute</returns>
        /// <exception cref="InvalidDataException">If attibute is not present</exception>
        //===================================================================================================
        private static string Required(
            XElement oItem, 
            string strAttributeName
            )
        {
            XAttribute oAttribute = oItem.Attribute(strAttributeName);

            if (oAttribute == null) 
                throw new InvalidDataException(string.Format(Properties.Resources.MissingHistoryField, strAttributeName));

            return oAttribute.Value;
        }

        //===================================================================================================
        /// <summary>
        /// Searches for element with a particular index
        /// </summary>
        /// <param name="oReferences">The list of elements to search</param>
        /// <param name="nIndex">The index of the element</param>
        /// <returns>The value</returns>
        /// <exception cref="InvalidDataException">If no such element is in the list</exception>
        //===================================================================================================
        private static string Lookup(
            List<string> oReferences, 
            int nIndex
            )
        {
            if (nIndex < 0 || nIndex >= oReferences.Count)
                throw new InvalidDataException(Properties.Resources.UnknownHistoryReference);

            return oReferences[nIndex];
        }

        //***************************************************************************************************
        /// <summary>
        /// Preserve the exact ordinal order read from XML, including unused entries.
        /// </summary>
        //***************************************************************************************************
        private sealed class ReferenceTable
        {
            //===============================================================================================
            /// <summary>
            /// The collected values
            /// </summary>
            internal readonly List<string> m_oValues = new List<string>();

            //===============================================================================================
            /// <summary>
            /// The dictionary from values to indexes for efficient search
            /// </summary>
            private readonly Dictionary<string, int> m_oIndices = new Dictionary<string, int>();

            //===============================================================================================
            /// <summary>
            /// Adds a new value to the reference table and assigns its index.
            /// </summary>
            /// <param name="strValue">The value</param>
            //===============================================================================================
            internal void Add(
                string strValue
                )
            {
                // Preserve insertion order because an index is the position of a definition in the document.
                m_oIndices[strValue] = m_oValues.Count;
                m_oValues.Add(strValue);
            }


            //===============================================================================================
            /// <summary>
            /// Adds a reference both to the XML string builder and to inner collection, if value is missing,
            /// or returns an alredy present reference
            /// </summary>
            /// <param name="oXmlStringBuilder">The string builder that contains the build XML</param>
            /// <param name="cTag">The tag that needs to be added to XML (it is always a single letter,
            /// for efficiency) </param>
            /// <param name="strValue">The reference value to add</param>
            /// <returns>The index of the new value</returns>
            //===============================================================================================
            internal int Reference(
                StringBuilder oXmlStringBuilder, 
                char cTag, 
                string strValue
                )
            {
                int nIndex;

                // Reuse an existing index without emitting a duplicate definition.
                if (m_oIndices.TryGetValue(strValue, out nIndex)) 
                    return nIndex;

                nIndex = m_oValues.Count;

                oXmlStringBuilder
                    .Append('<').Append(cTag).Append('>')
                    .Append(TransformToXml(strValue))
                    .Append("</").Append(cTag).Append('>')
                    .Append(c_strDebugLineBreak);

                Add(strValue);

                return nIndex;
            }

            //===============================================================================================
            /// <summary>
            /// Removed last references at the end of the list until the numer equals nCount
            /// </summary>
            /// <param name="nCount">The previous number of references</param>
            //===============================================================================================
            internal void Rollback(
                int nCount
                )
            {
                // Only new, unique references are added while building an append.
                for (int i = m_oValues.Count - 1; i >= nCount; --i)
                {
                    m_oIndices.Remove(m_oValues[i]);
                    m_oValues.RemoveAt(i);
                }
            }
        }

        //===================================================================================================
        /// <summary>
        /// Escapes source text for inclusion in a manually assembled XML entry.
        /// </summary>
        /// <param name="strValue">Value or text to transform</param>
        /// <returns>Text as XML</returns>
        //===================================================================================================
        private static string TransformToXml(
            string strValue
            )
        {
            // Escape ampersands first so the entity references added below survive decoding.
            return XmlConvert.VerifyXmlChars(strValue)
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&apos;")
                .Replace("\r", "&#xD;")
                .Replace("\n", "&#xA;")
                .Replace("\t", "&#x9;");
        }


        //===================================================================================================
        /// <summary>
        /// Appends a file element and any new device or directory definitions to the XML buffer.
        /// </summary>
        /// <param name="oXmlStringBuilder">The string builder that contains the results</param>
        /// <param name="oFile">The media file that needs an entry</param>
        /// <param name="oDevices">The references of devices</param>
        /// <param name="oPaths">The references of paths</param>
        private static void BuildEntry(
            StringBuilder oXmlStringBuilder, 
            MediaFile oFile, 
            ReferenceTable oDevices,
            ReferenceTable oPaths
            )
        {
            // Write any new definitions into this same buffer before the first file that refers to them.
            int nDeviceIndex = oDevices.Reference(oXmlStringBuilder, 'd', oFile.SourceDeviceId);

            int nFolderIndex = oPaths.Reference(oXmlStringBuilder, 'p', oFile.SourceDirectory);
            oXmlStringBuilder
                .Append("<f d=\"").Append(XmlConvert.ToString(nDeviceIndex))
                .Append("\" p=\"").Append(XmlConvert.ToString(nFolderIndex))
                .Append("\" s=\"").Append(XmlConvert.ToString(oFile.Size));

            // Keep the source timestamp and optional naming date independent. Missing dates stay absent.
            if (oFile.LastWriteTime != DateTime.MinValue)
                oXmlStringBuilder.Append("\" t=\"").Append(oFile.LastWriteTime.ToUniversalTime()
                    .ToString(TimestampFormat, CultureInfo.InvariantCulture));
            if (oFile.ContentDate.HasValue)
                oXmlStringBuilder.Append("\" a=\"").Append(oFile.ContentDate.Value.ToUniversalTime()
                    .ToString(TimestampFormat, CultureInfo.InvariantCulture));
            oXmlStringBuilder
                .Append("\">").Append(TransformToXml(oFile.FileName)).Append("</f>")
                .Append(c_strDebugLineBreak);
        }

        //===================================================================================================
        /// <summary>
        /// Creates the history on the first save and appends new records on subsequent saves.
        /// If nothing changed skips saving.
        /// </summary>
        //===================================================================================================
        internal void Save()
        {
            // Only the suffix after the last successful save still needs to reach disk.
            if (m_nSavedFilesCount == m_aFiles.Count)
                return;

            if (m_dtmLastWriteTimeUtc.HasValue)
                Append();
            else
                WriteDocument();

            m_nSavedFilesCount = m_aFiles.Count;
        }

        //===================================================================================================
        /// <summary>
        /// Creates the initial history file. Later saves append only new entries.
        /// </summary>
        //===================================================================================================
        private void WriteDocument()
        {
            // Build fresh reference tables in the same order as the records in the new document.
            var oDeviceIds = new ReferenceTable();
            var oPaths = new ReferenceTable();

            string strTempXmlPath = TemporaryFilesCleanup.NewPath(Path.GetDirectoryName(m_strPath));

            try
            {
                using (FileStream oOutputStream = 
                    new FileStream(strTempXmlPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    // Leave the file stream open so the encoded XML can be flushed to disk after the writer closes.
                    using (var oWriter = new StreamWriter(oOutputStream, m_oUtf8Encoding, 4096, true))
                    {
                        oWriter.Write("<i>" + c_strDebugLineBreak);
                        var oEntryStringBuilder = new StringBuilder(256);

                        foreach (MediaFile oFile in m_aFiles)
                        {
                            BuildEntry(oEntryStringBuilder, oFile, oDeviceIds, oPaths);
                            oWriter.Write(oEntryStringBuilder.ToString());
                            oEntryStringBuilder.Clear();
                        }
                        oWriter.Write(c_strEndTag);
                    }
                    oOutputStream.Flush(true);
                }

                // Publish the XML already hidden, preserving the archive flag.
                File.SetAttributes(strTempXmlPath, File.GetAttributes(strTempXmlPath) | FileAttributes.Hidden);

                File.Move(strTempXmlPath, m_strPath);

                // Publish the rebuilt indices only after the new document is in place.
                m_oSavedDevices = oDeviceIds;
                m_oFolders = oPaths;

                m_dtmLastWriteTimeUtc = File.GetLastWriteTimeUtc(m_strPath);
            }
            finally 
            { 
                File.Delete(strTempXmlPath); 
            }
        }

        //===================================================================================================
        /// <summary>
        /// Checks, if the original XML file is unchanged, throws exception in other case
        /// </summary>
        /// <exception cref="IOException">If the original file on the disk changed</exception>
        //===================================================================================================
        private void CheckUnchanged()
        {
            if (File.GetLastWriteTimeUtc(m_strPath) != m_dtmLastWriteTimeUtc.Value)
                throw new IOException(Properties.Resources.HistoryChanged);
        }

        //===================================================================================================
        /// <summary>
        /// Seeks the closing tag at the end of the file for appending the new entry
        /// </summary>
        /// <param name="oStream">The file stream for operation</param>
        /// <returns>The starting position of the closing tag</returns>
        //===================================================================================================
        private static long FindClosingTag(
            FileStream oStream
            )
        {
            // Only XML whitespace may follow the exact closing tag. Refuse to
            // overwrite a damaged tail even when the file timestamp is unchanged.
            long lEnd = oStream.Length;
            while (lEnd > 0)
            {
                // Walk back over XML whitespace without decoding or rewriting the preceding records.
                oStream.Position = lEnd - 1;

                int nByte = oStream.ReadByte();

                if (nByte != ' ' && nByte != '\t' && nByte != '\r' && nByte != '\n')
                    break;

                --lEnd;
            }

            long lStart = lEnd - c_aClosingTag.Length;

            if (lStart < 0)
                throw new InvalidDataException();

            // Verify every byte of the closing tag before allowing an append at this position.
            oStream.Position = lStart;

            foreach (byte byExpected in c_aClosingTag)
                if (oStream.ReadByte() != byExpected)
                    throw new InvalidDataException();

            return lStart;
        }

        //===================================================================================================
        /// <summary>
        /// Appends recently added entries to the history
        /// </summary>
        //===================================================================================================
        private void Append()
        {
            // Save the previous counts of references for rollback 
            int nPrevCountOfDevices = m_oSavedDevices.m_oValues.Count;
            int nPrevCountOfFolders = m_oFolders.m_oValues.Count;

            try
            {
                // Encode and validate only the pending entries before opening the file for writing.
                var oXmlStringBuilder = new StringBuilder();

                for (int i = m_nSavedFilesCount; i < m_aFiles.Count; ++i)
                {
                    BuildEntry(oXmlStringBuilder, m_aFiles[i], m_oSavedDevices, m_oFolders);
                }

                // Add the end tag
                oXmlStringBuilder.Append(c_strEndTag);

                // calculate the end bytes in UTF-8 encoding
                byte[] aTailBytes = m_oUtf8Encoding.GetBytes(oXmlStringBuilder.ToString());

                // Hold the exclusive handle across both the timestamp check and the write.
                using (var oStream =
                    new FileStream(m_strPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    CheckUnchanged();
                    ReplaceTail(oStream, aTailBytes);
                }
            }
            catch
            {
                // Rollback the changes of the stored references and forward the exception
                m_oSavedDevices.Rollback(nPrevCountOfDevices);
                m_oFolders.Rollback(nPrevCountOfFolders);
                throw;
            }
            m_dtmLastWriteTimeUtc = File.GetLastWriteTimeUtc(m_strPath);
        }

        //===================================================================================================
        /// <summary>
        /// Replaces the tail of the file with newly added entries
        /// </summary>
        /// <param name="oStream">The stream for operations</param>
        /// <param name="aTailBytes">The tail bytes to write at the end including the end tag</param>
        //===================================================================================================
        internal static void ReplaceTail(
            FileStream oStream, 
            byte[] aTailBytes
            )
        {
            // The replacement starts at a byte offset. UTF-8 character counts cannot be used for seeking.
            long lStartOfTail = FindClosingTag(oStream);

            oStream.Position = lStartOfTail;

            // The original content of tail for rollback
            byte[] aOriginal;

            // Keep the original suffix in memory so a failed write can be rolled back without copying the prefix.
            using (var oTailReader = new BinaryReader(oStream, m_oUtf8Encoding, true))
                aOriginal = oTailReader.ReadBytes(checked((int)(oStream.Length - lStartOfTail)));

            try
            {
                oStream.Position = lStartOfTail;
                oStream.Write(aTailBytes, 0, aTailBytes.Length);

                // A shorter replacement must remove any remaining bytes from the previous suffix.
                oStream.SetLength(oStream.Position);
                oStream.Flush(true);
            }
            catch
            {
                // in case of errors roll back
                oStream.Position = lStartOfTail;
                oStream.Write(aOriginal, 0, aOriginal.Length);
                oStream.SetLength(oStream.Position);
                oStream.Flush(true);
                throw;
            }
        }
    }
}

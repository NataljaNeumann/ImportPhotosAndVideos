using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Drawing;

namespace ImportPhotosAndVideos
{

    //*******************************************************************************************************
    /// <summary>
    /// Type of distribution of imported files
    /// </summary>
    //*******************************************************************************************************
    enum SubfolderDistributionType
    {
        //===================================================================================================
        /// <summary>
        /// Subfolders will not be created
        /// </summary>
        NoSubfolders,

        //===================================================================================================
        /// <summary>
        /// Subfolder, based on import date
        /// </summary>
        ImportDateFolder,

        //===================================================================================================
        /// <summary>
        /// Subfolder, based on date of the files
        /// </summary>
        FileDateFolder
    };


    //*******************************************************************************************************
    /// <summary>
    /// This class provides possibility to store 
    /// </summary>
    //*******************************************************************************************************
    class ImportFolderDestination : IImportDestination
    {

        //===================================================================================================
        /// <summary>
        /// File name with prefix, e.g. Screenshot20010101_124951.jpg
        /// </summary>
        static System.Text.RegularExpressions.Regex s_oRegex1 =
            new System.Text.RegularExpressions.Regex(@"(.*)(20\d\d)(\d\d)(\d\d)[\s_-](.*)");
        //===================================================================================================
        /// <summary>
        /// File name already in target format, e.g 2001-01-01 124951.jpg
        /// </summary>
        static System.Text.RegularExpressions.Regex s_oRegex2 =
            new System.Text.RegularExpressions.Regex(@"\d\d\d\d-\d\d-\d\d\D(.*)");

        //===================================================================================================
        /// <summary>
        /// File name with all data concatenadted, e.g. 20010101124951.jpg
        /// </summary>
        static System.Text.RegularExpressions.Regex s_oRegex3 =
            new System.Text.RegularExpressions.Regex(@"^(20\d\d)(\d\d)(\d\d)(\d\d\d\d\d\d)(\s?\(\d+\))?[\.](.*)");

        //===================================================================================================
        /// <summary>
        /// Regex for replacement metadata string
        /// </summary>
        static System.Text.RegularExpressions.Regex s_oRegex4 = new System.Text.RegularExpressions.Regex(":");

        //===================================================================================================
        /// <summary>
        /// Holds thee path of the XML file, containing all the importer files
        /// </summary>
        string m_strXmlFilePath;

        //===================================================================================================
        /// <summary>
        /// The files that have been loaded in the past
        /// </summary>
        Dictionary<MediaFile, MediaFile> m_oFiles = new Dictionary<MediaFile, MediaFile>();

        //===================================================================================================
        /// <summary>
        /// The files from source device
        /// </summary>
        Dictionary<MediaFile, MediaFile> m_oSourceFiles = new Dictionary<MediaFile, MediaFile>();

        //===================================================================================================
        /// <summary>
        /// Path of the foleder
        /// </summary>
        string m_strFolderPath;

        //===================================================================================================
        /// <summary>
        /// Indicates if imported and still present files shall be imported
        /// </summary>
        bool m_bSkipImportedPresent;

        //===================================================================================================
        /// <summary>
        /// Indicates, if imported and already deleted files shall be imported
        /// </summary>
        bool m_bSkipImportedDeleted;

        //===================================================================================================
        /// <summary>
        /// Type of distribution of the files
        /// </summary>
        SubfolderDistributionType m_eDistributionType;

        //===================================================================================================
        /// <summary>
        /// Indicates, if found duplicates shall be skipped during copy, even if other options
        /// indicate that already imported files shall be skipped, or there is no information about
        /// previous import.
        /// </summary>
        bool m_bSkipDuplicates;

        //===================================================================================================
        /// <summary>
        /// Constructs a new import source destination
        /// </summary>
        /// <param name="strFolderPath">Path of the import folder</param>
        /// <param name="bSkipImportedPresent">Information, if already imported and still present
        /// files shall be ignored</param>
        /// <param name="bSkipImportedDeleted">Information, if imported, but deleted files shall
        /// <param name="eDistributionType">Type of distribution of imported files</param>
        /// <param name="bSkipDuplicates">Indicates, if duplicates shall be skipped</param>
        /// be imported</param>
        //===================================================================================================
        public ImportFolderDestination(
            string strFolderPath, 
            bool bSkipImportedPresent, 
            bool bSkipImportedDeleted,
            SubfolderDistributionType eDistributionType,
            bool bSkipDuplicates
            )
        {
            // save given parameters
            m_strFolderPath = strFolderPath;
            m_bSkipImportedPresent = bSkipImportedPresent;
            m_bSkipImportedDeleted = bSkipImportedDeleted;
            m_eDistributionType = eDistributionType;
            m_bSkipDuplicates = bSkipDuplicates;

            // decide, where the information about the imported files will be stored
            m_strXmlFilePath = Path.Combine(strFolderPath, "ImportPhotosAndVideos.xml");
            // if  the metadata file exists
            if (File.Exists(m_strXmlFilePath))
            {
                try
                {
                    // then load it
                    System.Xml.XmlDocument oDoc = new System.Xml.XmlDocument();
                    oDoc.Load(m_strXmlFilePath);

                    // and all the metadata information about the files
                    foreach (System.Xml.XmlNode oFileMetadata in oDoc.SelectNodes("/imported/file-info"))
                    {
                        try
                        {
                            MediaFile oMediaFile = new MediaFile(
                                oFileMetadata.Attributes["strName"].Value,
                                long.Parse(oFileMetadata.Attributes["lSize"].Value),
                                DateTime.Parse(oFileMetadata.Attributes["dtmModified"].Value),
                                oFileMetadata.Attributes["strDeviceId"].Value,
                                oFileMetadata.Attributes["strRelativeLocation"].Value);
                            m_oFiles[oMediaFile] = oMediaFile;
                        }
                        catch (Exception)
                        {
                            // ignore
                        }
                    }
                } catch (System.IO.IOException oEx)
                {
                    // IO exception? Think user needs to know about it!
                    System.Windows.Forms.MessageBox.Show(oEx.Message);
                }
                catch 
                {
                    // ignore
                }
            }
        }

        //===================================================================================================
        /// <summary>
        /// Provides inforamation about all files that are present in the source for analysis
        /// </summary>
        /// <param name="strFileName">The name of the file</param>
        /// <param name="dtmLastWriteTime">Last write time</param>
        /// <param name="lLength">Length of the file</param>
        /// <param name="strDeviceId">Device, from which the import has been done</param>
        /// <returns>true iff the destination would like to import the file</returns>
        //===================================================================================================
        public void DeviceFilePresent(
            string strFileName,
            DateTime dtmLastWriteTime,
            long lLength,
            string strDeviceId
            )
        {
            // if user wants to import in any case then all files are interesting
            if (!m_bSkipImportedDeleted && !m_bSkipImportedPresent)
                return;

            // MediaFile for searching
            MediaFile oMediaFile = new MediaFile(strFileName, lLength, dtmLastWriteTime, strDeviceId, "");

            // collect all the files for a later decision, if they can be interesting
            if (!m_oSourceFiles.ContainsKey(oMediaFile))
                m_oSourceFiles[oMediaFile] = oMediaFile;
        }

        //===================================================================================================
        /// <summary>
        /// Provides indication, if destination folder finds it interesting, to import a particular file
        /// </summary>
        /// <param name="strFileName">The name of the file</param>
        /// <param name="dtmLastWriteTime">Last write time</param>
        /// <param name="lLength">Length of the file</param>
        /// <param name="strDeviceId">Device, from which the import has been done</param>
        /// <returns>true iff the destination would like to import the file</returns>
        //===================================================================================================
        public bool IsFileInteresting(
            string strFileName,
            DateTime dtmLastWriteTime,
            long lLength,
            string strDeviceId
            )
        {
            bool bStandardMedia = false;
            bool bRawFile = false;
            bool bSupplemental = false;
            string strExtension = Path.GetExtension(strFileName).ToLower();
            switch (strExtension)
            {
                case ".jpg":
                case ".jpeg":
                case ".heic":
                case ".heif":
                case ".mts":
                case ".m2ts":
                case ".mp4":
                case ".mov":
                    bStandardMedia = true;
                    break;
                case ".cr2":
                case ".raf":
                    bRawFile = true;
                    break;
                case ".modd":
                    bSupplemental = true;
                    break;
            }

            // for standard media and raw files
            if (bStandardMedia || bRawFile)
            {
                // if user wants to import in any case then all files are interesting
                if (!m_bSkipImportedDeleted && !m_bSkipImportedPresent)
                    return true;

                // MediaFile for searching
                MediaFile oMediaFile = new MediaFile(strFileName, lLength, dtmLastWriteTime, strDeviceId, "");

                // if file is not present then it is interesting
                if (!m_oFiles.ContainsKey(oMediaFile))
                    return true;

                // if uuser doesn't want to reimport - skip all already immported
                if (m_bSkipImportedDeleted && m_bSkipImportedPresent)
                    return false;

                // file alread has been imported, let's see the options
                oMediaFile = m_oFiles[oMediaFile];

                if (File.Exists(Path.Combine(m_strFolderPath, oMediaFile.Location)))
                {
                    return !m_bSkipImportedPresent;
                }
                else
                {
                    return !m_bSkipImportedDeleted;
                }
            }
            // We will handle other files later
            return false;
        }


        //===================================================================================================
        /// <summary>
        /// The new name for currently imported file
        /// </summary>
        string m_strNewName;

        //===================================================================================================
        /// <summary>
        /// Output stream for writing contents of the file
        /// </summary>
        FileStream m_oStream;

        //===================================================================================================
        /// <summary>
        /// Searche new name for the file after it has been written to the target device
        /// </summary>
        bool m_bFindNewNameAfterCompletion;


        //===================================================================================================
        /// <summary>
        /// Find a unique file name, given a wished file name
        /// </summary>
        /// <param name="strFilePath">The calculated destination path</param>
        /// <param name="bSkipDuplicates">Indicates, if duplicates shall be skipped</param>
        /// <param name="lFileSize">The size of the file</param>
        /// <param name="dtmLastWriteTime">The modification date of the file</param>
        /// <param name="strUniqueFilePath">Out: the unique path</param>
        /// <returns>true, iff the file can be copied (e.g. no duplicates, or duplicates allowed)</returns>
        //===================================================================================================
        static bool GetUniqueFilePath(
            string strFilePath, 
            bool bSkipDuplicates, 
            long lFileSize, 
            DateTime dtmLastWriteTime, 
            out string strUniqueFilePath
            )
        {
            strUniqueFilePath = strFilePath;

            if (string.IsNullOrEmpty(strFilePath))
            {
                throw new ArgumentException("File path cannot be null or empty.","strFilePath");
            }

            string strDirectory = Path.GetDirectoryName(strFilePath);
            string strFileNameWithoutExtension = Path.GetFileNameWithoutExtension(strFilePath);
            string strExtension = Path.GetExtension(strFilePath);
            int nCounter = 1;

            if (string.IsNullOrEmpty(strDirectory))
            {
                strDirectory = Directory.GetCurrentDirectory(); // Default to current directory
            }

            while (File.Exists(strUniqueFilePath))
            {
                if (bSkipDuplicates)
                {
                    FileInfo fi = new FileInfo(strUniqueFilePath);

                    if (fi.Length == lFileSize &&
                        fi.LastWriteTime == dtmLastWriteTime)
                    {
                        return false;
                    }
                }

                strUniqueFilePath = Path.Combine(strDirectory, 
                    strFileNameWithoutExtension+" ("+nCounter+")"+strExtension);
                nCounter++;
            }

            return true;
        }


        //===================================================================================================
        /// <summary>
        /// Starts import of a file
        /// </summary>
        /// <param name="strFileName">The name of the file</param>
        /// <param name="dtmLastWriteTime">Last write time</param>
        /// <param name="lLength">Length of the file</param>
        /// <param name="strDeviceId">Device, from which the import has been done</param>
        /// <returns>true iff the import shall be done. false iff the import shall be aborted</returns>
        //===================================================================================================
        public bool StartImport(
            string strFileName,
            DateTime dtmLastWriteTime,
            long lLength,
            string strDeviceId)
        {
            string strNewName;
            bool bGotNewName = NewName(
                new MediaFile(strFileName, lLength, dtmLastWriteTime, strDeviceId, null), out strNewName);
            m_bFindNewNameAfterCompletion = false;
            if (bGotNewName)
            {
                if (GetUniqueFilePath(
                    strNewName, m_bSkipDuplicates, lLength, dtmLastWriteTime, out m_strNewName))
                {
                    m_oStream = new FileStream(
                        m_strNewName,  FileMode.Create, FileAccess.Write, FileShare.None, 1024*1024);
                    return true;
                } else
                {
                    // no need to import - abort
                    m_oStream = null;
                    return false;
                }
            }
            else
            {
                strNewName = System.IO.Path.Combine(m_strFolderPath, strFileName);
                if (GetUniqueFilePath(
                    strNewName, m_bSkipDuplicates, lLength, dtmLastWriteTime, out m_strNewName))
                {
                    m_oStream = new FileStream(
                        m_strNewName,  FileMode.Create, FileAccess.Write, FileShare.None, 1024*1024);
                    m_bFindNewNameAfterCompletion = true;
                    return true;
                }
                else
                {
                    // no need to import - abort
                    m_oStream = null;
                    return false;
                }
            }
        }


        //===================================================================================================
        /// <summary>
        /// Write bytes that were read from source
        /// </summary>
        /// <param name="aBuffer">Buffer with data from sourc</param>
        /// <param name="nPosInBuffer">From which postition in the buffer to write</param>
        /// <param name="nBytesToWrite">Number of bytes to write</param>
        //===================================================================================================
        public void Write(
            byte[] aBuffer,
            int nPosInBuffer,
            int nBytesToWrite
            )
        {
            if (m_oStream != null)
            {
                m_oStream.Write(aBuffer, nPosInBuffer, nBytesToWrite);
            }
        }

        //===================================================================================================
        /// <summary>
        /// The import ended
        /// </summary>
        /// <param name="bSuccess">Indicates if the souce has been read to end, 
        /// or if there was an error</param>
        //===================================================================================================
        public void EndImport(
            bool bSuccess
            )
        {
            if (m_oStream != null)
            {
                m_oStream.Close();
                m_oStream.Dispose();

                if (!bSuccess)
                {
                    File.Delete(m_strFolderPath + ".tmp");
                }
                else
                {
                    if (m_bFindNewNameAfterCompletion)
                    {

                    }
                    else
                    {
                        File.Move(m_strFolderPath + ".tmp", m_strFolderPath);
                    }
                }
            }
        }


        //===================================================================================================
        /// <summary>
        /// Calculates a new target name and path for the file
        /// </summary>
        /// <param name="oMediaFileInfo">Info about the media file</param>
        /// <param name="strNewName">New name</param>
        /// <returns>true iff the name could be calculated, false iff the name needs to be calculated
        /// after the file has been transferred to destination drive</returns>
        //===================================================================================================
        bool NewName(
            MediaFile oMediaFileInfo, 
            out string strNewName
            )
        {
            if (s_oRegex1.IsMatch(oMediaFileInfo.FileName))
            {
                // date with prefix matched - move prefix to the time
                strNewName = System.IO.Path.Combine(m_strFolderPath,
                    s_oRegex1.Replace(oMediaFileInfo.FileName, "$2-$3-$4 $1$5"));

                //System.IO.FileInfo fi2 = new System.IO.FileInfo(fi.FullName + ".modd");
                //string newModd = strNewName + ".modd";

                /*
                if (!fi2.Exists && fi2.Name.ToLower().Contains(".m2ts"))
                {
                    fi2 = new System.IO.FileInfo(fi.FullName.Replace(".m2ts", ".modd"));
                    newModd = strNewName.Replace(".m2ts", ".modd");
                }
                if (!fi2.Exists && fi2.Name.ToLower().Contains(".mpg"))
                {
                    fi2 = new System.IO.FileInfo(fi.FullName.Replace(".mpg", ".modd"));
                    newModd = strNewName.Replace(".mpg", ".modd");
                }
                 */

                /*
                if (fi2.Exists)
                    fi2.MoveTo(newModd);
                 */
                return true;
            }
            else
            {
                if (s_oRegex3.IsMatch(oMediaFileInfo.FileName))
                {
                    // date and time, all concatenated together - 
                    // split the information and make it human readable
                    strNewName = System.IO.Path.Combine(m_strFolderPath, 
                        s_oRegex3.Replace(oMediaFileInfo.FileName, "$1-$2-$3 $4$5.$6"));

                    /*
                    System.IO.FileInfo fi2 = new System.IO.FileInfo(fi.FullName + ".modd");
                    string newModd = strNewName + ".modd";

                    System.IO.FileInfo fi3 = new System.IO.FileInfo(
                        System.IO.Path.Combine(System.IO.Path.Combine(
                        fi.DirectoryName, "RestoreInfo"), fi.Name + ".chk"));

                    if (!fi2.Exists && fi2.Name.ToLower().Contains(".m2ts"))
                    {
                        fi2 = new System.IO.FileInfo(fi.FullName.Replace(".m2ts", ".modd"));
                        newModd = strNewName.Replace(".m2ts", ".modd");
                    }

                    if (!fi2.Exists && fi2.Name.ToLower().Contains(".mpg"))
                    {
                        fi2 = new System.IO.FileInfo(fi.FullName.Replace(".mpg", ".modd"));
                        newModd = strNewName.Replace(".mpg", ".modd");
                    }
                     */



                    /*
                    fi.MoveTo(strNewName);
                    if (fi2.Exists)
                        fi2.MoveTo(newModd);
                     */

                    return true;
                }
                else
                {
                    // maybe it is already correctly formatted?
                    if (s_oRegex2.IsMatch(oMediaFileInfo.FileName))
                    {
                        strNewName = Path.Combine(m_strFolderPath, oMediaFileInfo.FileName);
                        return true;
                    } else
                    {
                        // has it already been downloaded?
                        if (string.IsNullOrEmpty(oMediaFileInfo.Location))
                        {
                            // if not we can't decide, which name to choose
                            strNewName = null;
                            return false;
                        } else
                        {
                            // the file has already been downloaded? let's see, if we can get
                            // metadata


                            // if not - try to get metadata
                            strNewName = null;
                            try
                            {
                                using (System.IO.FileStream fs = new System.IO.FileStream(
                                    oMediaFileInfo.FileName, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                                using (Image myImage = Image.FromStream(fs, false, false))
                                {
                                    try
                                    {
                                        System.Drawing.Imaging.PropertyItem propItem = myImage.GetPropertyItem(36867);
                                        if (propItem != null && propItem.Value != null)
                                        {
                                            string dateTaken = s_oRegex4.Replace(Encoding.UTF8.GetString(propItem.Value), "-", 2);
                                            DateTime t;
                                            if (DateTime.TryParse(dateTaken, out t))
                                            {
                                                strNewName = System.IO.Path.Combine(m_strFolderPath,
                                                    string.Format("{0:D4}-{1:D2}-{2:D2} {3}",
                                                    t.Year, t.Month, t.Day,
                                                    oMediaFileInfo.FileName.Replace("DSC_", "").Replace("DSC ", "").Trim()));
                                            }
                                            else
                                            {
                                                // if we couldn't get any meaningful date default to file modification date
                                                strNewName = System.IO.Path.Combine(m_strFolderPath,
                                                    string.Format("{0:D4}-{1:D2}-{2:D2} {3}",
                                                    oMediaFileInfo.LastWriteTime.Year, 
                                                    oMediaFileInfo.LastWriteTime.Month,
                                                    oMediaFileInfo.LastWriteTime.Day, oMediaFileInfo.FileName));
                                            }
                                        }
                                        else
                                        {

                                            // if we couldn't get any meaningful date default to file modification date
                                            strNewName = System.IO.Path.Combine(m_strFolderPath,
                                                string.Format("{0:D4}-{1:D2}-{2:D2} {3}",
                                                oMediaFileInfo.LastWriteTime.Year, oMediaFileInfo.LastWriteTime.Month,
                                                oMediaFileInfo.LastWriteTime.Day, oMediaFileInfo.FileName));
                                        }
                                    }
                                    catch (ArgumentException)
                                    {
                                        // if we couldn't get any meaningful date default to file modification date
                                        strNewName = System.IO.Path.Combine(m_strFolderPath,
                                            string.Format("{0:D4}-{1:D2}-{2:D2} {3}",
                                            oMediaFileInfo.LastWriteTime.Year, oMediaFileInfo.LastWriteTime.Month,
                                            oMediaFileInfo.LastWriteTime.Day, oMediaFileInfo.FileName));
                                    }
                                }
                            }
                            catch (ArgumentException)
                            {
                                // if we couldn't get any meaningful date default to file modification date
                                strNewName = System.IO.Path.Combine(m_strFolderPath,
                                    string.Format("{0:D4}-{1:D2}-{2:D2} {3}",
                                    oMediaFileInfo.LastWriteTime.Year, oMediaFileInfo.LastWriteTime.Month,
                                    oMediaFileInfo.LastWriteTime.Day, oMediaFileInfo.FileName));
                            }


                            if (strNewName != null)
                            {
                                return true;

                                /*
                                System.IO.FileInfo fi2 = new System.IO.FileInfo(fi.FullName + ".modd");
                                string newModd = strNewName + ".modd";
                                 */

                                /*
                                if (!fi2.Exists && fi2.Name.ToLower().Contains(".m2ts"))
                                {
                                    fi2 = new System.IO.FileInfo(fi.FullName.Replace(".m2ts", ".modd"));
                                    newModd = strNewName.Replace(".m2ts", ".modd");
                                }

                                if (!fi2.Exists && fi2.Name.ToLower().Contains(".mpg"))
                                {
                                    fi2 = new System.IO.FileInfo(fi.FullName.Replace(".mpg", ".modd"));
                                    newModd = strNewName.Replace(".mpg", ".modd");
                                }

                                fi.MoveTo(strNewName);
                                 */

                                /*
                                if (fi2.Exists)
                                    fi2.MoveTo(newModd);
                                 */

                                /*
                                if (fi3.Exists)
                                {
                                    // Files, created by SaveMyFiles and SyncFolders
                                    string newName3 = System.IO.Path.Combine(
                                        System.IO.Path.Combine(di.FullName, "RestoreInfo"),
                                        strNewName.Substring(strNewName.LastIndexOf('\\') + 1) + ".chk");

                                    fi3.MoveTo(newName3);
                                }*/
                            }
                            else
                            {
                                return false;
                            }
                        }
                    }
                }
            }
        }
    }
}

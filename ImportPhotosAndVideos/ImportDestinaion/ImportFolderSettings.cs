using System;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace ImportPhotosAndVideos
{
    //*******************************************************************************************************
    /// <summary>
    /// Objects of this class handle settings for import
    /// </summary>
    //*******************************************************************************************************
    internal static class ImportFolderSettings
    {
        //===================================================================================================
        /// <summary>
        /// The name of the file that contains the settings
        /// </summary>
        internal const string c_strFileName = "ImportPhotosAndVideosFolderSettings.xml";
        //===================================================================================================
        /// <summary>
        /// The root element name of the XML
        /// </summary>
        private const string c_strRootElementName = "ImportPhotosAndVideosFolderSettings";
        //===================================================================================================
        /// <summary>
        /// The setting for distribution of files among the subfolders (or just plain in the folder)
        /// </summary>
        private const string Distribution = "SubfolderDistribution";

        //===================================================================================================
        /// <summary>
        /// Reads the folder-specific placement rule when a settings file exists.
        /// </summary>
        /// <param name="strFolderPath">The path of the folder</param>
        /// <returns>The information about the distribution of files in the folder</returns>
        /// <exception cref="InvalidDataException">If the file contains invalid data</exception>
        //===================================================================================================
        internal static SubfolderDistributionType? Load(
            string strFolderPath
            )
        {
            string strSettingsPath = Path.Combine(strFolderPath, c_strFileName);

            try
            {
                using (FileStream oStream = File.OpenRead(strSettingsPath))
                {
                    using (XmlReader oReader = XmlReader.Create(oStream))
                    {
                        XElement oRoot = XElement.Load(oReader);

                        string strValue = (string)oRoot.Element(Distribution);

                        // Require the exact persisted enum name. TryParse alone also accepts numeric values.
                        if (oRoot.Name == c_strRootElementName &&
                            Enum.TryParse(strValue, out SubfolderDistributionType ePlacement) &&
                            ePlacement.ToString().Equals(strValue) &&
                            Enum.IsDefined(typeof(SubfolderDistributionType), ePlacement))
                        {
                            return ePlacement;
                        }

                        throw new InvalidDataException(string.Format(Properties.Resources.InvalidDistribution, c_strFileName));
                    }
                }
            }

            // Missing settings are expected on first use. Other errors reach the form for reporting.
            catch (FileNotFoundException)
            {
                return null; 
            }
            catch (DirectoryNotFoundException) 
            {
                return null; 
            }
        }

        //===================================================================================================
        /// <summary>
        /// Saves the import settings that concern the folder into it
        /// </summary>
        /// <param name="strFolder">Folder to save to</param>
        /// <param name="ePlacement">The placement</param>
        //===================================================================================================
        internal static void Save(
            string strFolder,
            SubfolderDistributionType ePlacement)
        {
            // The path of the file
            string strPath = Path.Combine(strFolder, c_strFileName);

            // The temporary path for saving, so there is no problems with overwriting
            string strTempPath = TemporaryFilesCleanup.NewPath(strFolder);

            // The document to save
            var oDocument = new XElement(c_strRootElementName, new XElement(Distribution, ePlacement.ToString()));

            // The output stream
            var oOutputStream = new FileStream(strTempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);

            try
            {
                using (oOutputStream) 
                { 
                    oDocument.Save(oOutputStream); 
                }

                // Publish the XML already hidden, preserving the archive flag.
                File.SetAttributes(strTempPath, File.GetAttributes(strTempPath) | FileAttributes.Hidden);

                // Close the writer first. Replace needs an existing target, whereas the first save uses Move.
                if (File.Exists(strPath))
                {
                    File.Replace(strTempPath, strPath, null);
                }
                else
                {
                    File.Move(strTempPath, strPath);
                }
            }
            finally
            {
                File.Delete(strTempPath);
            }
        }
    }
}

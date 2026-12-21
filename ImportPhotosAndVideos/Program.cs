using System;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace ImportPhotosAndVideos
{

    //*******************************************************************************************************
    /// <summary>
    /// Starts the Windows Forms application and its main message loop.
    /// </summary>
    static class Program
    {

        //===================================================================================================
        /// <summary>
        /// The main entry point for the application
        /// The folder picker uses shell services that expect a single-threaded apartment.
        /// </summary>
        //===================================================================================================
        [STAThread]
        static void Main()
        {
#if DEBUG
            // string strSetCulture =
            // "af-ZA";
            // "ar-SA";
            // "as";
            // "az-Latn-AZ";
            // "be-BY";
            // "bg-BG";
            // "bn";
            // "bs-Latn-BA";
            // "cs-CZ";
            // "da-DK";
            // "de-DE";
            // "dz";
            // "el-GR";
            // "en-US";
            // "eo";
            // "es-ES";
            // "et-EE";
            // "fa-IR";
            // "fi-FI";
            // "fil";
            // "fr-FR";
            // "he-IL";
            // "hi-IN";
            // "hr";
            // "hu-HU";
            // "hy-AM";
            // "id-ID";
            // "is-IS";
            // "it-IT";
            // "ja-JP";
            // "ka-GE";
            // "kk-KZ";
            // "kn";
            // "km-KH";
            // "ko-KR";
            // "ky-KG";
            // "la";
            // "lo";
            // "lt-LT";
            // "lv-LV";
            // "mi";
            // "mk-MK";
            // "ml";
            // "mn-MN";
            // "mr";
            // "ms-MY";
            // "my";
            // "ne-NP";
            // "nl-NL";
            // "no-NO";
            // "or";
            // "pa-Arab-PK";
            // "pa-IN";
            // "pl-PL";
            // "fa-AF";
            // "ps-AF";
            // "pt-PT";
            // "quz";
            // "ro-RO";
            // "ru-RU";
            // "sa-IN";
            // "sd-Arab";
            // "sk-SK";
            // "sl-SL";
            // "sq";
            // "sr"; 
            // "sv-SE";
            // "sw";
            // "ta";
            // "tg-Cyrl-TJ";
            // "th-TH";
            // "tk";
            // "tr-TR";
            // "uk-UA";
            // "ur-PK";
            // "uz-Latn-UZ";
            // "vi-VN";
            // "zh-TW";
            // "zh-CN";

            // "ga-IE";
            // "ku-Arab-IQ";
            // "ti-ER";
            // "ti-ET";
            // "am-ET";
            // "ig-NG";
            // "yo-NG";
            // "wo-SN";
            // "so-SO";
            // "rw-RW";
            // System.Threading.Thread.CurrentThread.CurrentCulture = new CultureInfo(strSetCulture);
            // System.Threading.Thread.CurrentThread.CurrentUICulture = new CultureInfo(strSetCulture);

            // we need gregorian calender, so the dates are parsed correctly across all cultures
            // System.Threading.Thread.CurrentThread.CurrentCulture.DateTimeFormat.Calendar = new GregorianCalendar();
            // System.Threading.Thread.CurrentThread.CurrentUICulture.DateTimeFormat.Calendar = new GregorianCalendar();
#endif


            string strCultureName = System.Threading.Thread.CurrentThread.CurrentUICulture.Name;

            string strSetCulture = Properties.Settings.Default.ChosenCulture;
            if (!string.IsNullOrEmpty(strSetCulture) &&
                !System.Threading.Thread.CurrentThread.CurrentUICulture.IetfLanguageTag.StartsWith(strSetCulture + "-"))
            {
                try
                {
                    System.Threading.Thread.CurrentThread.CurrentCulture = new CultureInfo(strSetCulture);
                    System.Threading.Thread.CurrentThread.CurrentUICulture = new CultureInfo(strSetCulture);
                }
                catch (Exception oEx)
                {
                    strSetCulture = string.Empty;
                }
            }

            if (string.IsNullOrEmpty(strSetCulture)
                || Properties.Settings.Default.StartsSinceCultureChange == 1
                || Properties.Settings.Default.StartsSinceCultureChange == 20)
            {
                using (Forms.CultureSelectionForm oCultureDialog =
                    new Forms.CultureSelectionForm(GetAvailableLocalizations()))
                {
                    if (oCultureDialog.ShowDialog() == DialogResult.OK &&
                        !string.IsNullOrEmpty(oCultureDialog.SelectedLanguage))
                    {
                        if (string.IsNullOrEmpty(strSetCulture) || !strSetCulture.Equals(oCultureDialog.SelectedLanguage))
                        {
                            Properties.Settings.Default.ChosenCulture = oCultureDialog.SelectedLanguage;
                            Properties.Settings.Default.StartsSinceCultureChange = 0;
                            Properties.Settings.Default.Save();

                            System.Diagnostics.Process.Start(
                                System.Reflection.Assembly.GetExecutingAssembly().GetName().Name);

                            return;
                        }
                    }

                    // continue counting for asking another time
                    if (Properties.Settings.Default.StartsSinceCultureChange <= 20)
                    {
                        Properties.Settings.Default.StartsSinceCultureChange++;
                        Properties.Settings.Default.Save();
                    }

                    System.Diagnostics.Process.Start(
                        System.Reflection.Assembly.GetExecutingAssembly().GetName().Name);
                    return;
                }
            }

            // continue counting for asking another time
            if (Properties.Settings.Default.StartsSinceCultureChange <= 20)
            {
                Properties.Settings.Default.StartsSinceCultureChange++;
                Properties.Settings.Default.Save();
            }


            Application.EnableVisualStyles();
            try
            {
                Application.SetCompatibleTextRenderingDefault(false);
            }
            catch (Exception oEx)
            {
                // ignore
            }
            Application.Run(new ImportPhotosAndVideosForm());
        }

        //===================================================================================================
        /// <summary>
        /// Scans the application's base directory for satellite localization assemblies and
        /// returns a dictionary of available localization cultures.
        /// Key: culture name string suitable for `new CultureInfo(key)` (lowercase).
        /// Value: culture native name (self-name), e.g. "Deutsch (Deutschland)".
        /// </summary>
        /// <returns>
        /// Dictionary of available localizations where the key is the culture code
        /// and the value is the culture native name.
        /// </returns>
        //===================================================================================================
        public static System.Collections.Generic.SortedDictionary<string, string> GetAvailableLocalizations()
        {
            // dictionary to return: keys are culture codes (lowercase), values are native names
            System.Collections.Generic.SortedDictionary<string, string> oCultureCodes =
                new System.Collections.Generic.SortedDictionary<string, string>(
                    System.StringComparer.InvariantCultureIgnoreCase);

            // base directory of the running application
            string strBaseDir = AppDomain.CurrentDomain.BaseDirectory;

            // assembly name used to compute satellite resource file name (e.g. "VokabelTrainer.resources.dll")
            string strAssemblyName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
            string strResourceFileName = strAssemblyName + ".resources.dll";

            // get all cultures known to .NET
            System.Globalization.CultureInfo[] aCultures =
                System.Globalization.CultureInfo.GetCultures(System.Globalization.CultureTypes.AllCultures);

            StringBuilder oAllCultures = new StringBuilder();
            // iterate through cultures and check for corresponding satellite assembly
            foreach (System.Globalization.CultureInfo oCulture in aCultures)
            {
                // safety: skip null cultures (shouldn't happen) and invariant culture (empty Name)
                if (oCulture == null)
                {
                    continue;
                }

                string strCultureName = oCulture.Name; // e.g. "de-DE"
                if (string.IsNullOrEmpty(strCultureName))
                {
                    // invariant culture has empty Name -> no subdirectory expected
                    if (!oCultureCodes.ContainsKey("en"))
                    {
                        oCultureCodes.Add("en", "English");
                    }
                    continue;
                }

                // expected directory for satellite assemblies
                string strCultureDir = System.IO.Path.Combine(strBaseDir, strCultureName);

                // if culture directory does not exist, skip
                if (!System.IO.Directory.Exists(strCultureDir))
                {
                    continue;
                }

                // expected path to satellite resource assembly
                string strResourcePath = System.IO.Path.Combine(strCultureDir, strResourceFileName);

                // if resources assembly not present, skip
                if (!System.IO.File.Exists(strResourcePath))
                {
                    continue;
                }

                // use the culture's native name as the display value (self-name)
                string strNativeName = oCulture.NativeName; // e.g. "Deutsch (Deutschland)"

                // add to dictionary if not already present
                if (!oCultureCodes.ContainsKey(strCultureName))
                {
                    oCultureCodes.Add(strCultureName,
                        char.ToUpper(strNativeName[0], oCulture) + strNativeName.Substring(1));

                    oAllCultures.Append(oCulture.Name + "\t" + oCulture.NativeName + "\t" + oCulture.DisplayName + Environment.NewLine);
                }
            }

            string strAllCultures = oAllCultures.ToString();
            return oCultureCodes;
        }

    }
}

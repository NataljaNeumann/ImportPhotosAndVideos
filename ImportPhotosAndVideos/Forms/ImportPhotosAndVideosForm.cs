using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImportPhotosAndVideos.Forms;

namespace ImportPhotosAndVideos
{
    /// <summary>Coordinates device discovery, destination preferences and one active import.</summary>
    public partial class ImportPhotosAndVideosForm : Form
    {
        // Device enumeration and saved-volume lookup can finish in either order.
        private readonly BackgroundWorker m_oScanner = new BackgroundWorker();
        private readonly BackgroundWorker m_oDestinationScanner = new BackgroundWorker();
        private readonly SavedDestination m_oSavedDestination = new SavedDestination();
        private readonly BackgroundWorker m_oImporter = new BackgroundWorker { WorkerSupportsCancellation = true };
        private readonly Timer m_oTimer;
        private readonly Timer m_oProgressTimer;
        private ImportFolderDestination m_oCurrentImport;
        private readonly Dictionary<SubfolderDistributionType, RadioButton> m_oFolderOptions;
        private List<ComboBoxItem> m_oScannedDevices = new List<ComboBoxItem>();

        // The pending read belongs to the current text box value and is invalidated on every edit.
        private Task<ImportHistory> m_oPendingHistory;
        private SubfolderDistributionType? m_oLoadedPlacement;
        private bool m_bClosing;
        private Action m_dRestoreImportControls;

        //===================================================================================================
        /// <summary>
        /// Connects the controls to the background workers before the first device scan.
        /// </summary>
        //===================================================================================================
        public ImportPhotosAndVideosForm()
        {
            InitializeComponent();

            // set the folder dialog to LTR also for RTL cultures
            m_tbxDestinationFolder.RightToLeft = RightToLeft.No;
            // inherit RTL setting for the group box
            groupBox1.RightToLeft = RightToLeft.Inherit;

            // The same mapping restores a saved option and translates the selected button back to a rule.
            m_oFolderOptions = new Dictionary<SubfolderDistributionType, RadioButton>
            {
                { SubfolderDistributionType.NoSubfolders, m_rbDirectlyInFolder },
                { SubfolderDistributionType.OriginalSubfolder, m_rbOriginalSubfolder },
                { SubfolderDistributionType.ImportDateFolder, m_rbImportDate },
                { SubfolderDistributionType.FileDateFolder, m_rbPhotoDate },
                { SubfolderDistributionType.FileYearMonthFolder, m_rbPhotoYearMonth },
                { SubfolderDistributionType.FileYearFolder, m_rbPhotoYear }
            };

            LoadImportOptions();

            if (System.Globalization.CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
            {
                // Mirror control positions and let child controls inherit the UI reading direction.
                RightToLeft = RightToLeft.Yes;
                RightToLeftLayout = true;
            }

            // Owner drawing lets the device kind be shown without adding a suffix to the display name.
            m_cbDevices.DrawMode = DrawMode.OwnerDrawFixed;
            m_cbDevices.ItemHeight = m_cbDevices.Font.Height + 2;
            components = components ?? new Container();

            DeviceItemRenderer oRenderer = new DeviceItemRenderer();
            components.Add(oRenderer);
            m_cbDevices.DrawItem += oRenderer.DrawItem;

            // Poll device availability slowly and sample copy counters more often for a responsive display.
            m_oTimer = new Timer(components) { Interval = 5000 };
            m_oTimer.Tick += delegate { Scan(); };

            m_oProgressTimer = new Timer(components) { Interval = 150 };
            m_oProgressTimer.Tick += UpdateImportProgress;

            m_oImporter.WorkerReportsProgress = true;
            m_oImporter.ProgressChanged += (sender, args) =>
            {
                if (IsDisposed || m_bClosing) 
                    return;

                // The worker sends the destination while copying and a null state when cleanup begins.
                m_oCurrentImport = args.UserState as ImportFolderDestination;

                if (m_oCurrentImport == null)
                {
                    m_oProgressTimer.Stop();
                    m_ctlProgressBar.Style = ProgressBarStyle.Marquee;
                    Text = Properties.Resources.CleaningTemporaryFiles;
                }
                else 
                    m_oProgressTimer.Start();
            };

            // Defer the initial volume lookup until the form can display its results.
            Shown += delegate
            {
                Scan(bInitial: true);
                m_oTimer.Start();
            };

            m_oDestinationScanner.DoWork += delegate(object sender, DoWorkEventArgs e)
            {
                e.Result = m_oSavedDestination.Resolve(bUsePicturesIfUnset: (bool)e.Argument);
            };

            m_oDestinationScanner.RunWorkerCompleted += RestoreDestination;
            m_tbxDestinationFolder.Validated += SaveTypedDestination;

            // Drop the old history immediately so Start cannot use records from the previous destination.
            m_tbxDestinationFolder.TextChanged += delegate
            {
                m_oPendingHistory = null;
                ApplyPlacement(null);
                RefreshSources();
            };

            m_oScanner.DoWork += delegate(object sender, DoWorkEventArgs e) { e.Result = PortableDeviceManager.Scan(); };
            m_oScanner.RunWorkerCompleted += ShowDevices;

            // The click handler captures the settings on the UI thread before handing off the import.
            m_oImporter.DoWork += delegate(object sender, DoWorkEventArgs e) 
            {
                ((Action<DoWorkEventArgs>)e.Argument)(e);
            };

            m_oImporter.RunWorkerCompleted += Finished;

            m_ctlProgressBar.Hide();
            m_btnStartStop.Text = Properties.Resources.StartImport;
            m_btnStartStop.Enabled = false;
            m_chkDeleteImportedFromSource.Enabled = false;

            ReadyToUseSideImageInjection("Images" + Path.DirectorySeparatorChar + "ImportPhotosAndVideosSideImage.jpg");

            // Measure after localization, font scaling and side image placement, before the first paint.
            Load += AdjustWidthForLocalizedCheckBoxes;

            /* TODO: Enable only after reviewing and testing source deletion on disposable media.
            m_chkDeleteImportedFromSource.Enabled = true;
            */
        }

        //===================================================================================================
        /// <summary>
        /// Fits localized checkboxes within the working area and truncates captions that still overflow.
        /// </summary>
        /// <param name="oSender">The import dialog being loaded.</param>
        /// <param name="oArgs">Form load event data.</param>
        //===================================================================================================
        private void AdjustWidthForLocalizedCheckBoxes(
            object oSender,
            EventArgs oArgs)
        {

            // WinForms mirrors these client coordinates in RTL layouts. The logical right edge
            // of the anchored browse button therefore represents the same margin on either side.
            int npxButtonEdge = m_btnSelectDestFolder.Right;
            int npxRequiredEdge = npxButtonEdge;
            foreach (Control oControl in Controls)
            {
                if (oControl is CheckBox oCheckBox)
                {
                    // PreferredSize includes the check mark and the full caption in the current font.
                    int npxEdge = oCheckBox.Left + oCheckBox.PreferredSize.Width;
                    npxRequiredEdge = Math.Max(npxRequiredEdge, npxEdge);
                }
            }

            // Keep the entire window, including its frame, within the monitor's working width.
            int npxRequestedWidth = Width + npxRequiredEdge - npxButtonEdge;
            Width = Math.Min(npxRequestedWidth, Screen.FromControl(this).WorkingArea.Width);

            // The anchored button now reflects the actual width allowed by Windows.
            // Keep each checkbox in place and shorten only captions that still do not fit.
            foreach (Control oControl in Controls)
            {
                if (oControl is CheckBox oCheckBox && oCheckBox.Right > m_btnSelectDestFolder.Right)
                {
                    oCheckBox.AutoSize = false;
                    oCheckBox.Width = Math.Max(1, m_btnSelectDestFolder.Right - oCheckBox.Left);
                    oCheckBox.AutoEllipsis = true;
                }
            }
        }

        //===================================================================================================
        /// <summary>
        /// Returns the folder rule to use for both persistence and import planning.
        /// </summary>
        //===================================================================================================
        private SubfolderDistributionType SelectedPlacement()
        {
            foreach (KeyValuePair<SubfolderDistributionType, RadioButton> oOption in m_oFolderOptions)
            {
                if (oOption.Value.Checked) return oOption.Key;
            }

            return SubfolderDistributionType.FileYearFolder;
        }

        //===================================================================================================
        /// <summary>
        /// Restores user preferences while leaving source deletion disabled.
        /// </summary>
        //===================================================================================================
        private void LoadImportOptions()
        {
            var oSettings = Properties.Settings.Default;

            m_chkSkipImportedStillPresent.Checked = oSettings.SkipImportedStillPresent;
            m_chkSkipImportedButDeleted.Checked = oSettings.SkipImportedButDeleted;
            m_chkSkipDuplicates.Checked = oSettings.SkipDuplicates;
            m_chkCreateSavedInfo.Checked = oSettings.CreateSavedInfo;

            ApplyPlacement(null);
        }

        //===================================================================================================
        /// <summary>
        /// Applies a destination override or falls back to the saved user preference.</summary>
        /// <param name="placement">Folder-specific rule, or null when no override is available.</param>
        //===================================================================================================
        private void ApplyPlacement(
            SubfolderDistributionType? placement
            )
        {
            m_oLoadedPlacement = placement;

            if (!Enum.TryParse(Properties.Settings.Default.SubfolderDistribution, out SubfolderDistributionType fallback)
                || !m_oFolderOptions.ContainsKey(fallback))
            {
                fallback = SubfolderDistributionType.FileYearFolder;
            }
            m_oFolderOptions[placement ?? fallback].Checked = true;
        }

        //===================================================================================================
        /// <summary>
        /// Saves the import preferences shared across destinations.
        /// </summary>
        /// <param name="startingImport">True when Start confirms the currently displayed folder rule.</param>
        //===================================================================================================
        private void SaveImportOptions(bool startingImport = false)
        {
            var settings = Properties.Settings.Default;

            settings.SkipImportedStillPresent = m_chkSkipImportedStillPresent.Checked;
            settings.SkipImportedButDeleted = m_chkSkipImportedButDeleted.Checked;
            settings.SkipDuplicates = m_chkSkipDuplicates.Checked;
            settings.CreateSavedInfo = m_chkCreateSavedInfo.Checked;

            // Simply viewing a folder should not replace the global default.
            var placement = SelectedPlacement();

            if (startingImport || placement != m_oLoadedPlacement)
                settings.SubfolderDistribution = placement.ToString();

            try 
            {
                settings.Save();
            }
            catch (Exception oEx) 
            when (oEx is IOException || 
                  oEx is UnauthorizedAccessException ||
                  oEx is System.Configuration.ConfigurationErrorsException)
            {
                NewMessageBox.Show(this, string.Format(Properties.Resources.SaveOptionsError, oEx.Message),
                    this.Text, "", true, false, false, "Error");
            }
        }

        //===================================================================================================
        /// <summary>
        /// Schedules independent checks for the saved volume and available sources.
        /// </summary>
        /// <param name="bInitial">Allows the Pictures default only when the form is first shown.</param>
        private void Scan(bool bInitial = false)
        {
            if (!m_bClosing && !m_oDestinationScanner.IsBusy && m_tbxDestinationFolder.TextLength == 0)
                m_oDestinationScanner.RunWorkerAsync(bInitial);

            if (!m_bClosing && !m_oScanner.IsBusy && !m_oImporter.IsBusy && !m_cbDevices.DroppedDown)
                m_oScanner.RunWorkerAsync();
        }

        //===================================================================================================
        /// <summary>
        /// Applies a resolved path only while the user has left the destination empty.
        /// </summary>
        /// <param name="oSender">Background worker that located the volume.</param>
        /// <param name="oArgs">Resolved path or lookup error.</param>
        //===================================================================================================
        private void RestoreDestination(object oSender, RunWorkerCompletedEventArgs oArgs)
        {
            // The user may have entered a destination while Windows was locating the volume.
            if (m_bClosing || IsDisposed || m_tbxDestinationFolder.TextLength != 0)
                return;

            if (oArgs.Error == null && oArgs.Result is string)
            {
                m_tbxDestinationFolder.Text = (string)oArgs.Result;
                LoadDestinationOptionsAndHistory();
            }
            else RefreshSources();
        }

        //===================================================================================================
        /// <summary>
        /// Applies the selected folder's layout before loading its import history asynchronously.
        /// </summary>
        //===================================================================================================
        private async void LoadDestinationOptionsAndHistory()
        {
            string strFolder = m_tbxDestinationFolder.Text.Trim();

            try 
            { 
                ApplyPlacement(ImportFolderSettings.Load(strFolder)); 
            }
            catch (Exception oEx) 
            when (oEx is IOException || 
                  oEx is UnauthorizedAccessException ||
                  oEx is InvalidDataException ||
                  oEx is System.Xml.XmlException)
            {
                ApplyPlacement(null);
                NewMessageBox.Show(this, string.Format(Properties.Resources.ReadFolderSettingsError, oEx.Message),
                    this.Text, "", true, false, false, "Error");
            }

            // Keep the task itself so Start can await the same read if the user proceeds immediately.
            var load = Task.Run(() => ImportHistory.Load(strFolder));

            m_oPendingHistory = load;
            try 
            {
                await load; 
            }
            catch (Exception oEx)
            {
                // Ignore failures from an earlier folder. The import worker reports errors for any task it has claimed.
                if (!IsDisposed && !m_bClosing && m_oPendingHistory == load && !m_oImporter.IsBusy)
                {
                    m_oPendingHistory = null;
                    NewMessageBox.Show(this, string.Format(Properties.Resources.ReadHistoryError, oEx.Message),
                        this.Text, "", true, false, false, "Error");
                }
            }
        }

        //===================================================================================================
        /// <summary>
        /// Accepts a manually entered path once it identifies an existing directory.
        /// </summary>
        /// <param name="oSender">Destination text box.</param>
        /// <param name="oArgs">Validation event data.</param>
        //===================================================================================================
        private void SaveTypedDestination(
            object oSender, 
            EventArgs oArgs
            )
        {
            if (m_tbxDestinationFolder.Modified &&
                Directory.Exists(m_tbxDestinationFolder.Text.Trim()))
            {
                SaveDestination();
            }
        }

        //===================================================================================================
        /// <summary>
        /// Loads destination preferences and saves the volume-relative path for the next launch.
        /// </summary>
        //===================================================================================================
        private void SaveDestination()
        {
            LoadDestinationOptionsAndHistory();
            try
            {
                m_oSavedDestination.Save(m_tbxDestinationFolder.Text.Trim());
                m_tbxDestinationFolder.Modified = false;
            }
            catch (Exception oEx)
            when (oEx is IOException ||
                  oEx is UnauthorizedAccessException ||
                  oEx is System.Configuration.ConfigurationErrorsException)
            {
                NewMessageBox.Show(this, string.Format(Properties.Resources.SaveDestinationError, oEx.Message),
                    this.Text, "", true, false, false, "Error");
            }
        }

        //===================================================================================================
        /// <summary>Accepts device scan results when the list can be refreshed without interrupting selection.</summary>
        /// <param name="oSender">Device discovery worker.</param>
        /// <param name="oArgs">Discovered sources or a scan error.</param>
        //===================================================================================================
        private void ShowDevices(object oSender, RunWorkerCompletedEventArgs oArgs)
        {
            if (IsDisposed || m_bClosing || m_oImporter.IsBusy || m_cbDevices.DroppedDown)
                return;

            if (oArgs.Error != null)
            {
                Text = string.Format(Properties.Resources.DeviceScanError, oArgs.Error.Message);
                return;
            }

            m_oScannedDevices = (List<ComboBoxItem>)oArgs.Result;

            // Wait for the saved destination if the device scan finished first.
            if (!m_oDestinationScanner.IsBusy || m_tbxDestinationFolder.TextLength != 0)
                RefreshSources();
        }

        //===================================================================================================
        /// <summary>
        /// Filters the cached scan and preserves the selected source by device ID when possible.
        /// </summary>
        //===================================================================================================
        private void RefreshSources()
        {
            ComboBoxItem oPreviousItem = m_cbDevices.SelectedItem as ComboBoxItem;
            var devices = ComboBoxItem.SourcesFor(m_oScannedDevices, m_tbxDestinationFolder.Text);

            // A rescan creates new item instances. Match the stable ID even if the display order changed.
            int index = devices.FindIndex(item => oPreviousItem != null && item.m_strDeviceId == oPreviousItem.m_strDeviceId);
            m_cbDevices.BeginUpdate();

            try
            {
                m_cbDevices.Items.Clear();
                m_cbDevices.Items.AddRange(devices.ToArray());

                if (devices.Count > 0) 
                    m_cbDevices.SelectedIndex = Math.Max(0, index);
            }
            finally 
            {
                m_cbDevices.EndUpdate(); 
            }

            m_btnStartStop.Enabled = devices.Count > 0;
        }

        //===================================================================================================
        /// <summary>
        /// Applies a folder picker selection through the same save path as a typed destination.</summary>
        /// <param name="oSender">Browse button.</param>
        /// <param name="oArgs">Click event data.</param>
        //===================================================================================================
        private void m_btnSelectDestFolder_Click(object oSender, EventArgs oArgs)
        {
            if (m_dlgChooseDestinationFolder.ShowDialog() == DialogResult.OK)
            {
                m_tbxDestinationFolder.Text = m_dlgChooseDestinationFolder.SelectedPath;
                SaveDestination();
            }
        }

        //===================================================================================================
        /// <summary>Starts a background import or requests cancellation of the current one.</summary>
        /// <param name="oSender">Shared Start and Stop button.</param>
        /// <param name="oArgs">Click event data.</param>
        //===================================================================================================
        private void OnStartStop_Click(
            object oSender, 
            EventArgs oArgs
            )
        {
            // A second click requests cancellation on the current worker and must not start another import.
            if (m_oImporter.IsBusy)
            {
                RequestStop();
                return;
            }

            ComboBoxItem cbSource = m_cbDevices.SelectedItem as ComboBoxItem;

            if (cbSource == null) 
                return;

            string strFolder = m_tbxDestinationFolder.Text.Trim();
            if (!Directory.Exists(strFolder))
            {
                NewMessageBox.Show(this, Properties.Resources.SelectDestination,
                    this.Text, "", true, false, false, "Error");
                return;
            }

            // Capture the choices before disabling the controls. Worker threads must not read WinForms state.
            SubfolderDistributionType ePlacement = SelectedPlacement();

            m_oLoadedPlacement = ePlacement;
            SaveImportOptions(startingImport: true);

            bool bPresent = m_chkSkipImportedStillPresent.Checked;
            bool bDeleted = m_chkSkipImportedButDeleted.Checked;
            bool bDuplicates = m_chkSkipDuplicates.Checked;
            bool bCreateSavedInfo = m_chkCreateSavedInfo.Checked;

            /* TODO: Require explicit consent for each import.
            bool deleteOriginals = m_chkDeleteImportedFromSource.Checked;
            m_chkDeleteImportedFromSource.Checked = false;
            */

            // A click on Start may immediately follow validation of a typed folder.
            var history = m_oPendingHistory;
            m_oPendingHistory = null;
            Action<DoWorkEventArgs> import = delegate(DoWorkEventArgs args)
            {
                // Persist the selected layout for this folder even if opening the source subsequently fails.
                ImportFolderSettings.Save(strFolder, ePlacement);

                // Resolve any pending history read on the worker so the UI remains responsive.
                var loaded = history?.GetAwaiter().GetResult();

                if (m_oImporter.CancellationPending) 
                { 
                    args.Cancel = true; 
                    return; 
                }

                ImportFolderDestination oDestination = 
                    new ImportFolderDestination(strFolder, bPresent, bDeleted, ePlacement,
                        bDuplicates, () => m_oImporter.CancellationPending,
                        loaded, bCreateSavedInfo: bCreateSavedInfo);

                // Recheck cancellation after loading the destination, before opening a potentially slow device session.
                if (m_oImporter.CancellationPending)
                {
                    args.Cancel = true;
                    return;
                }

                IDeviceFileTransfer transfer = cbSource.CreateTransfer();
                PortableDeviceFileTransfer oPortable = transfer as PortableDeviceFileTransfer;
                bool bDisconnected = false;

                /* TODO: Request write access only for an explicitly selected deletion.
                transfer.AllowDeletion = deleteOriginals;
                destination.TrackOriginals = deleteOriginals;
                */

                // Only enter the transfer and cleanup sequence after the source has opened successfully.
                if (!transfer.Connect())
                {
                    throw new IOException(Properties.Resources.OpenDeviceError);
                }

                try
                {
                    m_oImporter.ReportProgress(0, oDestination);

                    if (!oDestination.CancellationPending)
                    {
                        transfer.StartImport(oDestination);
                    }

                    /* TODO: Only after a successful batch, while the device is still connected.
                    if (deleteOriginals && !destination.CancellationPending)
                    {
                        destination.DeleteVerifiedOriginals(transfer);
                    }
                    */
                }
                catch (COMException oError) 
                when (oPortable != null && PortableDeviceFileTransfer.IsDisconnect(oError))
                {
                    // The copy has unwound and discarded its staging file. Keep committed files and
                    // complete the usual destination cleanup without retrying a stale WPD object ID.
                    bDisconnected = true;
                }
                finally
                {
                    transfer.Disconnect();
                }

                // By this point the source session has closed. Cleanup visits only recorded destination folders.
                if (!oDestination.CancellationPending)
                {
                    m_oImporter.ReportProgress(0);
                    oDestination.CleanupTemporaryFiles();
                }

                args.Cancel = m_oImporter.CancellationPending;
                args.Result = oPortable == null
                    ? string.Format(Properties.Resources.ImportedCount, oDestination.Imported)
                    : oPortable.CompletionMessage(oDestination.Imported, bDisconnected);
            };

            // Capture the restore action before scheduling so even a startup failure can reset the form.
            m_dRestoreImportControls = ShowImportControls();

            try 
            { 
                m_oImporter.RunWorkerAsync(import); 
            }
            catch
            {
                RestoreImportControls();
                throw;
            }
        }

        //===================================================================================================
        /// <summary>
        /// Shows scan activity or the byte-weighted progress of the current source folder.
        /// </summary>
        /// <param name="oSender">UI timer that samples the worker state.</param>
        /// <param name="oArgs">Timer event data.</param>
        //===================================================================================================
        private void UpdateImportProgress(
            object oSender, 
            EventArgs oArgs
            )
        {
            if (m_oCurrentImport == null) return;
            string strFolder;
            FolderProgress oProgress;

            bool bShowPercentage = 
                m_oCurrentImport.m_oDownloadPhase.ShowPercentage(out strFolder, out oProgress);

            // Leave the animation running through short transfers and folders with no work.
            ProgressBarStyle eStyle = bShowPercentage ? ProgressBarStyle.Continuous : ProgressBarStyle.Marquee;
            if (m_ctlProgressBar.Style != eStyle)
                m_ctlProgressBar.Style = eStyle;

            // Folder enumeration has no known total, so the header identifies the folder being scanned.
            if (strFolder != null)
            {
                Text = string.IsNullOrEmpty(strFolder)
                    ? Properties.Resources.ScanningRoot
                    : string.Format(Properties.Resources.ScanningFolder, strFolder);
                return;
            }

            if (oProgress == null)
                return;

            // The header can show a percentage while short transfers still use the marquee animation.
            int nPercent = oProgress.Percent;

            if (bShowPercentage)
                m_ctlProgressBar.Value = nPercent;

            Text = string.Format(
                Properties.Resources.FolderProgress,
                nPercent,
                oProgress.c_strName,
                m_oCurrentImport.Imported);
        }

        //===================================================================================================
        /// <summary>
        /// Requests a cooperative stop and prevents further clicks until the worker returns.
        /// </summary>
        //===================================================================================================
        private void RequestStop()
        {
            m_oImporter.CancelAsync();
            m_btnStartStop.Enabled = false;
            m_btnStartStop.Text = Properties.Resources.StoppingImport;
        }

        //===================================================================================================
        /// <summary>
        /// Switches the form to the active import view.
        /// </summary>
        /// <returns>An action that restores the input states and visibility captured before the import.</returns>
        //===================================================================================================
        private Action ShowImportControls()
        {
            var inputs = new Control[] {
                m_cbDevices, m_tbxDestinationFolder, m_btnSelectDestFolder, groupBox1,
                m_chkSkipDuplicates, m_chkSkipImportedStillPresent, m_chkSkipImportedButDeleted,
                m_chkCreateSavedInfo, m_chkDeleteImportedFromSource
            };

            // Remember only enabled inputs so restoring the form cannot enable a disabled deletion option.
            var enabled = Array.FindAll(inputs, control => control.Enabled);
            bool aboutVisible = m_lblAbout.Visible;
            bool licenseVisible = m_lblLicense.Visible;
            bool progressVisible = m_ctlProgressBar.Visible;
            var progressStyle = m_ctlProgressBar.Style;
            int progressValue = m_ctlProgressBar.Value;

            string title = Text;

            // Keep the stop button available while the worker owns the captured import settings.
            foreach (var control in enabled) control.Enabled = false;
            m_lblAbout.Hide();
            m_lblLicense.Hide();
            m_ctlProgressBar.Style = ProgressBarStyle.Marquee;
            Text = Properties.Resources.PreparingImport;
            m_ctlProgressBar.Show();
            m_btnStartStop.Text = Properties.Resources.StopImport;

            // Capture the original presentation, including links that might already have been hidden.
            return () =>
            {
                foreach (var control in enabled) control.Enabled = true;
                m_oProgressTimer.Stop();
                m_oCurrentImport = null;
                Text = title;
                m_ctlProgressBar.Value = progressValue;
                m_ctlProgressBar.Visible = progressVisible;
                m_ctlProgressBar.Style = progressStyle;
                m_lblAbout.Visible = aboutVisible;
                m_lblLicense.Visible = licenseVisible;
                m_btnStartStop.Text = Properties.Resources.StartImport;
                m_btnStartStop.Enabled = m_cbDevices.SelectedItem != null;
            };
        }

        //===================================================================================================
        /// <summary>
        /// Restores the pre-import view and releases the captured control references.
        /// </summary>
        //===================================================================================================
        private void RestoreImportControls()
        {
            m_dRestoreImportControls();
            m_dRestoreImportControls = null;
        }

        //===================================================================================================
        /// <summary>
        /// Restores the form before reporting completion, cancellation or a transfer error.
        /// </summary>
        /// <param name="oSender">Import worker.</param>
        /// <param name="oArgs">Completion state and the localized import summary.</param>
        //===================================================================================================
        private void Finished(object oSender, RunWorkerCompletedEventArgs oArgs)
        {
            if (IsDisposed) 
                return;

            RestoreImportControls();

            if (m_bClosing)
            { 
                Close(); 
                return; 
            }

            string strMessage = oArgs.Error != null ? oArgs.Error.Message :
                oArgs.Cancelled ? Properties.Resources.ImportStopped : (string)oArgs.Result;

            NewMessageBox.Show(this, strMessage,
                    this.Text, "", true, false, false, "Information");

            Scan();
        }

        //===================================================================================================
        /// <summary>
        /// Defers closing until active transfers have released their streams and device handles.
        /// </summary>
        /// <param name="oArgs">Closing request that can be postponed while cancellation completes.</param>
        //===================================================================================================
        protected override void OnFormClosing(FormClosingEventArgs oArgs)
        {
            base.OnFormClosing(oArgs);

            if (oArgs.Cancel)
                return;

            // Defer closing until the worker has released its streams and the completion handler can run.
            if (m_oImporter.IsBusy)
            {
                m_bClosing = true;

                RequestStop();

                oArgs.Cancel = true;

                return;
            }

            SaveImportOptions();
        }

        //===================================================================================================
        /// <summary>
        /// Releases the side image and the component container that owns both timers.
        /// </summary>
        /// <param name="bDisposing">True when managed components can be released.</param>
        //===================================================================================================
        protected override void Dispose(bool bDisposing)
        {
            if (bDisposing)
            {
                if (m_oLoadedImage != null)
                {
                    m_ctlPictureBox.Image = null;
                    m_oLoadedImage.Dispose();
                    m_oLoadedImage = null;
                }
                components?.Dispose();
            }
            base.Dispose(bDisposing);
        }


        #region side image injection part
        //===================================================================================================
        /// <summary>
        /// Picture box control
        /// </summary>
        private PictureBox m_ctlPictureBox;
        //===================================================================================================
        /// <summary>
        /// Image
        /// </summary>
        private System.Drawing.Image m_oLoadedImage;
        //===================================================================================================
        /// <summary>
        /// A dictionary with positions of other elements
        /// </summary>
        private Dictionary<Control, int> m_oOriginalPositions;

        //===================================================================================================
        /// <summary>
        /// Places the optional side image at the leading edge of the dialog.
        /// </summary>
        /// <param name="strImageName">Image path relative to the application directory.</param>
        //===================================================================================================
        private void ReadyToUseSideImageInjection(
            string strImageName
            )
        {
            string strImagePath = System.IO.Path.Combine(Application.StartupPath, strImageName);
            if (System.IO.File.Exists(strImagePath))
            {
                m_oOriginalPositions = new Dictionary<Control, int>();
                foreach (Control ctl in Controls)
                {
                    m_oOriginalPositions[ctl] = ctl.Left;
                }

                // The box follows the image aspect ratio, so it can scale the same bitmap on every resize.
                m_ctlPictureBox = new PictureBox { SizeMode = PictureBoxSizeMode.StretchImage };
                m_ctlPictureBox.Location = this.ClientRectangle.Location;
                m_ctlPictureBox.Size = new Size(0, 0);
                Controls.Add(m_ctlPictureBox);

                LoadAndResizeSideImage(strImagePath);

                this.Resize += new EventHandler(ResizeSideImageAlongWithForm);
            }

            m_lblSourceDevice.Anchor |= AnchorStyles.Left;
            m_cbDevices.Anchor |= AnchorStyles.Left;
            label1.Anchor |= AnchorStyles.Left;
            m_tbxDestinationFolder.Anchor |= AnchorStyles.Left;
            m_ctlProgressBar.Anchor |= AnchorStyles.Left;
        }

        //===================================================================================================
        /// <summary>
        /// Resizes image along with the form
        /// </summary>
        /// <param name="oSender">Sender object</param>
        /// <param name="oEventArgs">Event args</param>
        //===================================================================================================
        private void ResizeSideImageAlongWithForm(
            object oSender,
            EventArgs oEventArgs
            )
        {
            ResizeSideImageAndShiftElements();
        }

        //===================================================================================================
        /// <summary>
        /// Loads the side image in the reading direction of the dialog and fits it to the client height.
        /// </summary>
        /// <param name="strImagePath">Full path to the side image.</param>
        //===================================================================================================
        private void LoadAndResizeSideImage(
            string strImagePath
            )
        {
            // The form mirrors the layout. Flip the pixels once, independently of later size changes.
            using (Image oSource = Image.FromFile(strImagePath))
            {
                m_oLoadedImage = new Bitmap(oSource);
            }
            if (RightToLeft == RightToLeft.Yes)
                m_oLoadedImage.RotateFlip(RotateFlipType.RotateNoneFlipX);

            m_ctlPictureBox.Image = m_oLoadedImage;
            ResizeSideImageAndShiftElements();
        }

        //===================================================================================================
        /// <summary>
        /// Resizes image and shifts other elements
        /// </summary>
        //===================================================================================================
        private void ResizeSideImageAndShiftElements()
        {
            if (m_oLoadedImage != null)
            {
                if (WindowState != FormWindowState.Minimized)
                {
                    float fAspectRatio = (float)m_oLoadedImage.Width / (float)m_oLoadedImage.Height;

                    int nNewHeight = this.ClientSize.Height;
                    if (nNewHeight != 0)
                    {
                        int nNewWidth = (int)(nNewHeight * fAspectRatio);

                        int nWidthChange = nNewWidth - m_ctlPictureBox.Width + (m_ctlPictureBox.Width == 0?20:0);

                        this.m_ctlPictureBox.Size = new Size(nNewWidth, nNewHeight);

                        if (nWidthChange != 0)
                        {
                            RemoveWideningFromElements(this);
                            this.Width += nWidthChange;
                            ShiftOtherElementsLeftOrRight(nWidthChange);
                        }
                    }
                }
            }
        }

        //===================================================================================================
        /// <summary>
        /// Shifts the other controls horizontally as the side image changes width.
        /// </summary>
        /// <param name="nWidthChange">Change in reserved width in pixels, including the initial gap.</param>
        //===================================================================================================
        private void ShiftOtherElementsLeftOrRight(
            int nWidthChange
            )
        {
            foreach (Control ctl in m_oOriginalPositions.Keys)
            {
                if ((ctl.Anchor & AnchorStyles.Right) == AnchorStyles.None)
                {
                    ctl.Left += nWidthChange;
                }
                else
                    if ((ctl.Anchor & AnchorStyles.Left) != AnchorStyles.None)
                    {
                        ctl.Left += nWidthChange;
                        //ctl.Width -= nWidthChange;
                    }
            }
        }

        private void RemoveWideningFromElements(Object oContainer)
        {
            Control ctlContainer = oContainer as Control;
            if (ctlContainer != null)
            {
                foreach (Control ctl in ctlContainer.Controls)
                {
                    if ((ctl.Anchor & (AnchorStyles.Left | AnchorStyles.Right)) ==
                        (AnchorStyles.Left | AnchorStyles.Right))
                    {
                        ctl.Anchor = ctl.Anchor & ~AnchorStyles.Left;
                    }
                    RemoveWideningFromElements(ctl);
                }
                return;
            }

            Form oForm = oContainer as Form;
            if (null != oForm)
            {
                foreach (Control ctl in oForm.Controls)
                {
                    if ((ctl.Anchor & (AnchorStyles.Left | AnchorStyles.Right)) ==
                        (AnchorStyles.Left | AnchorStyles.Right))
                    {
                        ctl.Anchor = ctl.Anchor & ~AnchorStyles.Left;
                    }
                    RemoveWideningFromElements(ctl);
                }
                return;
            }
        }

        #endregion

        private void m_lblAbout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (About oDialog = new About())
            {
                oDialog.ShowDialog(this);
            }
        }

        private void m_lblLicense_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(System.IO.Path.Combine(Application.StartupPath, "license.html"));
        }

        private void ImportPhotosAndVideosForm_HelpRequested(object sender, HelpEventArgs hlpevent)
        {
            System.Diagnostics.Process.Start(System.IO.Path.Combine(Application.StartupPath, "Readme.html"));
        }

        private void ImportPhotosAndVideosForm_HelpButtonClicked(object sender, CancelEventArgs e)
        {
            System.Diagnostics.Process.Start(System.IO.Path.Combine(Application.StartupPath, "Readme.html"));
        }
    }
}

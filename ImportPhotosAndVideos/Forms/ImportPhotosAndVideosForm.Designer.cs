namespace ImportPhotosAndVideos
{
    /// <summary>Defines the controls and layout of the media import window.</summary>
    partial class ImportPhotosAndVideosForm
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;


        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Creates the controls, applies localized resources and connects event handlers.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportPhotosAndVideosForm));
            this.m_cbDevices = new System.Windows.Forms.ComboBox();
            this.m_tbxDestinationFolder = new System.Windows.Forms.TextBox();
            this.m_btnSelectDestFolder = new System.Windows.Forms.Button();
            this.m_lblSourceDevice = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.m_chkSkipImportedStillPresent = new System.Windows.Forms.CheckBox();
            this.m_chkSkipImportedButDeleted = new System.Windows.Forms.CheckBox();
            this.m_chkSkipDuplicates = new System.Windows.Forms.CheckBox();
            this.m_chkDeleteImportedFromSource = new System.Windows.Forms.CheckBox();
            this.m_rbDirectlyInFolder = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.m_rbOriginalSubfolder = new System.Windows.Forms.RadioButton();
            this.m_rbPhotoYear = new System.Windows.Forms.RadioButton();
            this.m_rbPhotoYearMonth = new System.Windows.Forms.RadioButton();
            this.m_rbPhotoDate = new System.Windows.Forms.RadioButton();
            this.m_rbImportDate = new System.Windows.Forms.RadioButton();
            this.m_lblAbout = new System.Windows.Forms.LinkLabel();
            this.m_lblLicense = new System.Windows.Forms.LinkLabel();
            this.m_btnStartStop = new System.Windows.Forms.Button();
            this.m_ctlProgressBar = new System.Windows.Forms.ProgressBar();
            this.m_dlgChooseDestinationFolder = new System.Windows.Forms.FolderBrowserDialog();
            this.m_chkCreateSavedInfo = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // m_cbDevices
            // 
            resources.ApplyResources(this.m_cbDevices, "m_cbDevices");
            this.m_cbDevices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.m_cbDevices.FormattingEnabled = true;
            this.m_cbDevices.Name = "m_cbDevices";
            // 
            // m_tbxDestinationFolder
            // 
            resources.ApplyResources(this.m_tbxDestinationFolder, "m_tbxDestinationFolder");
            this.m_tbxDestinationFolder.Name = "m_tbxDestinationFolder";
            // 
            // m_btnSelectDestFolder
            // 
            resources.ApplyResources(this.m_btnSelectDestFolder, "m_btnSelectDestFolder");
            this.m_btnSelectDestFolder.Name = "m_btnSelectDestFolder";
            this.m_btnSelectDestFolder.UseVisualStyleBackColor = true;
            this.m_btnSelectDestFolder.Click += new System.EventHandler(this.m_btnSelectDestFolder_Click);
            // 
            // m_lblSourceDevice
            // 
            resources.ApplyResources(this.m_lblSourceDevice, "m_lblSourceDevice");
            this.m_lblSourceDevice.Name = "m_lblSourceDevice";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // m_chkSkipImportedStillPresent
            // 
            resources.ApplyResources(this.m_chkSkipImportedStillPresent, "m_chkSkipImportedStillPresent");
            this.m_chkSkipImportedStillPresent.Checked = true;
            this.m_chkSkipImportedStillPresent.CheckState = System.Windows.Forms.CheckState.Checked;
            this.m_chkSkipImportedStillPresent.Name = "m_chkSkipImportedStillPresent";
            this.m_chkSkipImportedStillPresent.UseVisualStyleBackColor = true;
            // 
            // m_chkSkipImportedButDeleted
            // 
            resources.ApplyResources(this.m_chkSkipImportedButDeleted, "m_chkSkipImportedButDeleted");
            this.m_chkSkipImportedButDeleted.Checked = true;
            this.m_chkSkipImportedButDeleted.CheckState = System.Windows.Forms.CheckState.Checked;
            this.m_chkSkipImportedButDeleted.Name = "m_chkSkipImportedButDeleted";
            this.m_chkSkipImportedButDeleted.UseVisualStyleBackColor = true;
            // 
            // m_chkSkipDuplicates
            // 
            resources.ApplyResources(this.m_chkSkipDuplicates, "m_chkSkipDuplicates");
            this.m_chkSkipDuplicates.Checked = true;
            this.m_chkSkipDuplicates.CheckState = System.Windows.Forms.CheckState.Checked;
            this.m_chkSkipDuplicates.Name = "m_chkSkipDuplicates";
            this.m_chkSkipDuplicates.UseVisualStyleBackColor = true;
            // 
            // m_chkDeleteImportedFromSource
            // 
            resources.ApplyResources(this.m_chkDeleteImportedFromSource, "m_chkDeleteImportedFromSource");
            this.m_chkDeleteImportedFromSource.Name = "m_chkDeleteImportedFromSource";
            this.m_chkDeleteImportedFromSource.UseVisualStyleBackColor = true;
            // 
            // m_rbDirectlyInFolder
            // 
            resources.ApplyResources(this.m_rbDirectlyInFolder, "m_rbDirectlyInFolder");
            this.m_rbDirectlyInFolder.Name = "m_rbDirectlyInFolder";
            this.m_rbDirectlyInFolder.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Controls.Add(this.m_rbOriginalSubfolder);
            this.groupBox1.Controls.Add(this.m_rbPhotoYear);
            this.groupBox1.Controls.Add(this.m_rbPhotoYearMonth);
            this.groupBox1.Controls.Add(this.m_rbPhotoDate);
            this.groupBox1.Controls.Add(this.m_rbImportDate);
            this.groupBox1.Controls.Add(this.m_rbDirectlyInFolder);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // m_rbOriginalSubfolder
            // 
            resources.ApplyResources(this.m_rbOriginalSubfolder, "m_rbOriginalSubfolder");
            this.m_rbOriginalSubfolder.Name = "m_rbOriginalSubfolder";
            this.m_rbOriginalSubfolder.UseVisualStyleBackColor = true;
            // 
            // m_rbPhotoYear
            // 
            resources.ApplyResources(this.m_rbPhotoYear, "m_rbPhotoYear");
            this.m_rbPhotoYear.Name = "m_rbPhotoYear";
            this.m_rbPhotoYear.UseVisualStyleBackColor = true;
            // 
            // m_rbPhotoYearMonth
            // 
            resources.ApplyResources(this.m_rbPhotoYearMonth, "m_rbPhotoYearMonth");
            this.m_rbPhotoYearMonth.Name = "m_rbPhotoYearMonth";
            this.m_rbPhotoYearMonth.UseVisualStyleBackColor = true;
            // 
            // m_rbPhotoDate
            // 
            resources.ApplyResources(this.m_rbPhotoDate, "m_rbPhotoDate");
            this.m_rbPhotoDate.Name = "m_rbPhotoDate";
            this.m_rbPhotoDate.UseVisualStyleBackColor = true;
            // 
            // m_rbImportDate
            // 
            resources.ApplyResources(this.m_rbImportDate, "m_rbImportDate");
            this.m_rbImportDate.Name = "m_rbImportDate";
            this.m_rbImportDate.UseVisualStyleBackColor = true;
            // 
            // m_lblAbout
            // 
            resources.ApplyResources(this.m_lblAbout, "m_lblAbout");
            this.m_lblAbout.Name = "m_lblAbout";
            this.m_lblAbout.TabStop = true;
            this.m_lblAbout.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.m_lblAbout_LinkClicked);
            // 
            // m_lblLicense
            // 
            resources.ApplyResources(this.m_lblLicense, "m_lblLicense");
            this.m_lblLicense.Name = "m_lblLicense";
            this.m_lblLicense.TabStop = true;
            this.m_lblLicense.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.m_lblLicense_LinkClicked);
            // 
            // m_btnStartStop
            // 
            resources.ApplyResources(this.m_btnStartStop, "m_btnStartStop");
            this.m_btnStartStop.Name = "m_btnStartStop";
            this.m_btnStartStop.UseVisualStyleBackColor = true;
            this.m_btnStartStop.Click += new System.EventHandler(this.OnStartStop_Click);
            // 
            // m_ctlProgressBar
            // 
            resources.ApplyResources(this.m_ctlProgressBar, "m_ctlProgressBar");
            this.m_ctlProgressBar.Name = "m_ctlProgressBar";
            // 
            // m_chkCreateSavedInfo
            // 
            resources.ApplyResources(this.m_chkCreateSavedInfo, "m_chkCreateSavedInfo");
            this.m_chkCreateSavedInfo.Checked = true;
            this.m_chkCreateSavedInfo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.m_chkCreateSavedInfo.Name = "m_chkCreateSavedInfo";
            this.m_chkCreateSavedInfo.UseVisualStyleBackColor = true;
            // 
            // ImportPhotosAndVideosForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.m_chkCreateSavedInfo);
            this.Controls.Add(this.m_btnStartStop);
            this.Controls.Add(this.m_lblLicense);
            this.Controls.Add(this.m_lblAbout);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.m_chkDeleteImportedFromSource);
            this.Controls.Add(this.m_chkSkipDuplicates);
            this.Controls.Add(this.m_chkSkipImportedButDeleted);
            this.Controls.Add(this.m_chkSkipImportedStillPresent);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.m_lblSourceDevice);
            this.Controls.Add(this.m_btnSelectDestFolder);
            this.Controls.Add(this.m_tbxDestinationFolder);
            this.Controls.Add(this.m_cbDevices);
            this.Controls.Add(this.m_ctlProgressBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.HelpButton = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ImportPhotosAndVideosForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.HelpButtonClicked += new System.ComponentModel.CancelEventHandler(this.ImportPhotosAndVideosForm_HelpButtonClicked);
            this.HelpRequested += new System.Windows.Forms.HelpEventHandler(this.ImportPhotosAndVideosForm_HelpRequested);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox m_cbDevices;
        private System.Windows.Forms.TextBox m_tbxDestinationFolder;
        private System.Windows.Forms.Button m_btnSelectDestFolder;
        private System.Windows.Forms.Label m_lblSourceDevice;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox m_chkSkipImportedStillPresent;
        private System.Windows.Forms.CheckBox m_chkSkipImportedButDeleted;
        private System.Windows.Forms.CheckBox m_chkSkipDuplicates;
        private System.Windows.Forms.CheckBox m_chkDeleteImportedFromSource;
        private System.Windows.Forms.RadioButton m_rbDirectlyInFolder;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton m_rbPhotoDate;
        private System.Windows.Forms.RadioButton m_rbImportDate;
        private System.Windows.Forms.LinkLabel m_lblAbout;
        private System.Windows.Forms.LinkLabel m_lblLicense;
        private System.Windows.Forms.Button m_btnStartStop;
        private System.Windows.Forms.ProgressBar m_ctlProgressBar;
        private System.Windows.Forms.FolderBrowserDialog m_dlgChooseDestinationFolder;
        private System.Windows.Forms.CheckBox m_chkCreateSavedInfo;
        private System.Windows.Forms.RadioButton m_rbPhotoYearMonth;
        private System.Windows.Forms.RadioButton m_rbPhotoYear;
        private System.Windows.Forms.RadioButton m_rbOriginalSubfolder;
    }
}


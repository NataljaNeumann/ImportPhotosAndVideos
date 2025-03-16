namespace ImportPhotosAndVideos
{
    partial class ImportPhotosAndVideosForm
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;


        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.comboBoxDevices = new System.Windows.Forms.ComboBox();
            this.m_tbxDestinationFolder = new System.Windows.Forms.TextBox();
            this.m_btnSelectDestFolder = new System.Windows.Forms.Button();
            this.m_lblSourceDevice = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.m_chkSkipImportedStillPresent = new System.Windows.Forms.CheckBox();
            this.m_chkSkipImportedButDeleted = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.m_chkDeleteImportedFromSource = new System.Windows.Forms.CheckBox();
            this.m_rbDirectlyInFolder = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.m_rbImportDate = new System.Windows.Forms.RadioButton();
            this.m_rbPhotoDate = new System.Windows.Forms.RadioButton();
            this.m_lblAbout = new System.Windows.Forms.LinkLabel();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.m_btnStartStop = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.m_dlgChooseDestinationFolder = new System.Windows.Forms.FolderBrowserDialog();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBoxDevices
            // 
            this.comboBoxDevices.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxDevices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDevices.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxDevices.FormattingEnabled = true;
            this.comboBoxDevices.Location = new System.Drawing.Point(12, 39);
            this.comboBoxDevices.Name = "comboBoxDevices";
            this.comboBoxDevices.Size = new System.Drawing.Size(610, 39);
            this.comboBoxDevices.TabIndex = 0;
            // 
            // m_tbxDestinationFolder
            // 
            this.m_tbxDestinationFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.m_tbxDestinationFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.m_tbxDestinationFolder.Location = new System.Drawing.Point(12, 116);
            this.m_tbxDestinationFolder.Name = "m_tbxDestinationFolder";
            this.m_tbxDestinationFolder.Size = new System.Drawing.Size(559, 22);
            this.m_tbxDestinationFolder.TabIndex = 1;
            // 
            // m_btnSelectDestFolder
            // 
            this.m_btnSelectDestFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.m_btnSelectDestFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.m_btnSelectDestFolder.Location = new System.Drawing.Point(577, 116);
            this.m_btnSelectDestFolder.Name = "m_btnSelectDestFolder";
            this.m_btnSelectDestFolder.Size = new System.Drawing.Size(45, 22);
            this.m_btnSelectDestFolder.TabIndex = 2;
            this.m_btnSelectDestFolder.Text = "...";
            this.m_btnSelectDestFolder.UseVisualStyleBackColor = true;
            this.m_btnSelectDestFolder.Click += new System.EventHandler(this.m_btnSelectDestFolder_Click);
            // 
            // m_lblSourceDevice
            // 
            this.m_lblSourceDevice.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.m_lblSourceDevice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.m_lblSourceDevice.Location = new System.Drawing.Point(12, 9);
            this.m_lblSourceDevice.Name = "m_lblSourceDevice";
            this.m_lblSourceDevice.Size = new System.Drawing.Size(610, 23);
            this.m_lblSourceDevice.TabIndex = 3;
            this.m_lblSourceDevice.Text = "Source device";
            this.m_lblSourceDevice.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(610, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "Destination folder";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // m_chkSkipImportedStillPresent
            // 
            this.m_chkSkipImportedStillPresent.AutoSize = true;
            this.m_chkSkipImportedStillPresent.Checked = true;
            this.m_chkSkipImportedStillPresent.CheckState = System.Windows.Forms.CheckState.Checked;
            this.m_chkSkipImportedStillPresent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.m_chkSkipImportedStillPresent.Location = new System.Drawing.Point(15, 169);
            this.m_chkSkipImportedStillPresent.Name = "m_chkSkipImportedStillPresent";
            this.m_chkSkipImportedStillPresent.Size = new System.Drawing.Size(242, 19);
            this.m_chkSkipImportedStillPresent.TabIndex = 5;
            this.m_chkSkipImportedStillPresent.Text = "Skip imported media files, if still present";
            this.m_chkSkipImportedStillPresent.UseVisualStyleBackColor = true;
            // 
            // m_chkSkipImportedButDeleted
            // 
            this.m_chkSkipImportedButDeleted.AutoSize = true;
            this.m_chkSkipImportedButDeleted.Checked = true;
            this.m_chkSkipImportedButDeleted.CheckState = System.Windows.Forms.CheckState.Checked;
            this.m_chkSkipImportedButDeleted.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.m_chkSkipImportedButDeleted.Location = new System.Drawing.Point(15, 194);
            this.m_chkSkipImportedButDeleted.Name = "m_chkSkipImportedButDeleted";
            this.m_chkSkipImportedButDeleted.Size = new System.Drawing.Size(250, 19);
            this.m_chkSkipImportedButDeleted.TabIndex = 6;
            this.m_chkSkipImportedButDeleted.Text = "Skip imported media files, even if deleted";
            this.m_chkSkipImportedButDeleted.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Checked = true;
            this.checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.Location = new System.Drawing.Point(15, 144);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(412, 19);
            this.checkBox1.TabIndex = 7;
            this.checkBox1.Text = "Skip duplicate files, no matter if there is information about import, or not";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // m_chkDeleteImportedFromSource
            // 
            this.m_chkDeleteImportedFromSource.AutoSize = true;
            this.m_chkDeleteImportedFromSource.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.m_chkDeleteImportedFromSource.Location = new System.Drawing.Point(15, 220);
            this.m_chkDeleteImportedFromSource.Name = "m_chkDeleteImportedFromSource";
            this.m_chkDeleteImportedFromSource.Size = new System.Drawing.Size(310, 19);
            this.m_chkDeleteImportedFromSource.TabIndex = 8;
            this.m_chkDeleteImportedFromSource.Text = "Delete imported files from source device after import";
            this.m_chkDeleteImportedFromSource.UseVisualStyleBackColor = true;
            // 
            // m_rbDirectlyInFolder
            // 
            this.m_rbDirectlyInFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.m_rbDirectlyInFolder.AutoSize = true;
            this.m_rbDirectlyInFolder.Location = new System.Drawing.Point(13, 21);
            this.m_rbDirectlyInFolder.Name = "m_rbDirectlyInFolder";
            this.m_rbDirectlyInFolder.Size = new System.Drawing.Size(164, 19);
            this.m_rbDirectlyInFolder.TabIndex = 9;
            this.m_rbDirectlyInFolder.Text = "Directly in specified folder";
            this.m_rbDirectlyInFolder.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.m_rbPhotoDate);
            this.groupBox1.Controls.Add(this.m_rbImportDate);
            this.groupBox1.Controls.Add(this.m_rbDirectlyInFolder);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 254);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.groupBox1.Size = new System.Drawing.Size(376, 104);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Placement of media files";
            // 
            // m_rbImportDate
            // 
            this.m_rbImportDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.m_rbImportDate.AutoSize = true;
            this.m_rbImportDate.Location = new System.Drawing.Point(13, 46);
            this.m_rbImportDate.Name = "m_rbImportDate";
            this.m_rbImportDate.Size = new System.Drawing.Size(174, 19);
            this.m_rbImportDate.TabIndex = 10;
            this.m_rbImportDate.Text = "Create a subfolder for today";
            this.m_rbImportDate.UseVisualStyleBackColor = true;
            // 
            // m_rbPhotoDate
            // 
            this.m_rbPhotoDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.m_rbPhotoDate.AutoSize = true;
            this.m_rbPhotoDate.Checked = true;
            this.m_rbPhotoDate.Location = new System.Drawing.Point(13, 71);
            this.m_rbPhotoDate.Name = "m_rbPhotoDate";
            this.m_rbPhotoDate.Size = new System.Drawing.Size(247, 19);
            this.m_rbPhotoDate.TabIndex = 11;
            this.m_rbPhotoDate.TabStop = true;
            this.m_rbPhotoDate.Text = "Create subfolders for dates of media files";
            this.m_rbPhotoDate.UseVisualStyleBackColor = true;
            // 
            // m_lblAbout
            // 
            this.m_lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.m_lblAbout.AutoSize = true;
            this.m_lblAbout.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.m_lblAbout.Location = new System.Drawing.Point(12, 370);
            this.m_lblAbout.Name = "m_lblAbout";
            this.m_lblAbout.Size = new System.Drawing.Size(121, 15);
            this.m_lblAbout.TabIndex = 11;
            this.m_lblAbout.TabStop = true;
            this.m_lblAbout.Text = "About the application";
            this.m_lblAbout.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // linkLabel1
            // 
            this.linkLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.Location = new System.Drawing.Point(256, 370);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(100, 15);
            this.linkLabel1.TabIndex = 12;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Licence (GPL v2)";
            this.linkLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // m_btnStartStop
            // 
            this.m_btnStartStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.m_btnStartStop.Location = new System.Drawing.Point(512, 364);
            this.m_btnStartStop.Name = "m_btnStartStop";
            this.m_btnStartStop.Size = new System.Drawing.Size(110, 28);
            this.m_btnStartStop.TabIndex = 13;
            this.m_btnStartStop.Text = "Start / Stop";
            this.m_btnStartStop.UseVisualStyleBackColor = true;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(12, 364);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(494, 28);
            this.progressBar1.TabIndex = 14;
            // 
            // ImportPhotosAndVideosForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(634, 401);
            this.Controls.Add(this.m_btnStartStop);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.m_lblAbout);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.m_chkDeleteImportedFromSource);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.m_chkSkipImportedButDeleted);
            this.Controls.Add(this.m_chkSkipImportedStillPresent);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.m_lblSourceDevice);
            this.Controls.Add(this.m_btnSelectDestFolder);
            this.Controls.Add(this.m_tbxDestinationFolder);
            this.Controls.Add(this.comboBoxDevices);
            this.Controls.Add(this.progressBar1);
            this.Name = "ImportPhotosAndVideosForm";
            this.Text = "Import Photos And Videos v0.9";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxDevices;
        private System.Windows.Forms.TextBox m_tbxDestinationFolder;
        private System.Windows.Forms.Button m_btnSelectDestFolder;
        private System.Windows.Forms.Label m_lblSourceDevice;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox m_chkSkipImportedStillPresent;
        private System.Windows.Forms.CheckBox m_chkSkipImportedButDeleted;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox m_chkDeleteImportedFromSource;
        private System.Windows.Forms.RadioButton m_rbDirectlyInFolder;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton m_rbPhotoDate;
        private System.Windows.Forms.RadioButton m_rbImportDate;
        private System.Windows.Forms.LinkLabel m_lblAbout;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Button m_btnStartStop;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.FolderBrowserDialog m_dlgChooseDestinationFolder;
    }
}


namespace VideoStreamingDownloader.Common.User
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.SaveButton = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.tbTempPath = new System.Windows.Forms.TextBox();
            this.nudSimultaneousDownloads = new System.Windows.Forms.NumericUpDown();
            this.tbDefaultPath = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btDefaultFolder = new System.Windows.Forms.Button();
            this.DowloadDirLabel = new System.Windows.Forms.Label();
            this.btTempFolder = new System.Windows.Forms.Button();
            this.SimultaneousDownloadsLabel = new System.Windows.Forms.Label();
            this.TempDirLabel = new System.Windows.Forms.Label();
            this.LanguageLabel = new System.Windows.Forms.Label();
            this.LanguageComboBox = new System.Windows.Forms.ComboBox();
            this.TxtDescriptionCheckbox = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.EtbPasswordLabel = new System.Windows.Forms.Label();
            this.EtbUserTextbox = new System.Windows.Forms.TextBox();
            this.EtbPasswordTextbox = new System.Windows.Forms.TextBox();
            this.EtbUserLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudSimultaneousDownloads)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // SaveButton
            // 
            this.SaveButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.SaveButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SaveButton.Location = new System.Drawing.Point(1119, 444);
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.Size = new System.Drawing.Size(226, 47);
            this.SaveButton.TabIndex = 0;
            this.SaveButton.Text = "Guardar i tancar";
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // tbTempPath
            // 
            this.tbTempPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbTempPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbTempPath.Location = new System.Drawing.Point(6, 43);
            this.tbTempPath.Margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
            this.tbTempPath.Name = "tbTempPath";
            this.tbTempPath.ReadOnly = true;
            this.tbTempPath.Size = new System.Drawing.Size(801, 36);
            this.tbTempPath.TabIndex = 1;
            // 
            // nudSimultaneousDownloads
            // 
            this.nudSimultaneousDownloads.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudSimultaneousDownloads.Location = new System.Drawing.Point(6, 213);
            this.nudSimultaneousDownloads.Margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
            this.nudSimultaneousDownloads.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.nudSimultaneousDownloads.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSimultaneousDownloads.Name = "nudSimultaneousDownloads";
            this.nudSimultaneousDownloads.Size = new System.Drawing.Size(96, 36);
            this.nudSimultaneousDownloads.TabIndex = 2;
            this.nudSimultaneousDownloads.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // tbDefaultPath
            // 
            this.tbDefaultPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbDefaultPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbDefaultPath.Location = new System.Drawing.Point(6, 128);
            this.tbDefaultPath.Margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
            this.tbDefaultPath.Name = "tbDefaultPath";
            this.tbDefaultPath.ReadOnly = true;
            this.tbDefaultPath.Size = new System.Drawing.Size(801, 36);
            this.tbDefaultPath.TabIndex = 3;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.btDefaultFolder, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.DowloadDirLabel, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.btTempFolder, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.SimultaneousDownloadsLabel, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.tbTempPath, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tbDefaultPath, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.TempDirLabel, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.nudSimultaneousDownloads, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.LanguageLabel, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.LanguageComboBox, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.TxtDescriptionCheckbox, 0, 8);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 16);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 10;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(852, 426);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // btDefaultFolder
            // 
            this.btDefaultFolder.BackgroundImage = global::VideoStreamingDownloader.Properties.Resources._5994710;
            this.btDefaultFolder.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btDefaultFolder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btDefaultFolder.Location = new System.Drawing.Point(813, 128);
            this.btDefaultFolder.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.btDefaultFolder.Name = "btDefaultFolder";
            this.btDefaultFolder.Size = new System.Drawing.Size(36, 36);
            this.btDefaultFolder.TabIndex = 6;
            this.btDefaultFolder.UseVisualStyleBackColor = true;
            this.btDefaultFolder.Click += new System.EventHandler(this.btDefaultFolder_Click);
            // 
            // DowloadDirLabel
            // 
            this.DowloadDirLabel.AutoSize = true;
            this.DowloadDirLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DowloadDirLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DowloadDirLabel.Location = new System.Drawing.Point(0, 85);
            this.DowloadDirLabel.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.DowloadDirLabel.Name = "DowloadDirLabel";
            this.DowloadDirLabel.Size = new System.Drawing.Size(807, 40);
            this.DowloadDirLabel.TabIndex = 6;
            this.DowloadDirLabel.Text = "Directori de descàrrega per defecte";
            this.DowloadDirLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // btTempFolder
            // 
            this.btTempFolder.BackgroundImage = global::VideoStreamingDownloader.Properties.Resources._5994710;
            this.btTempFolder.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btTempFolder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btTempFolder.Location = new System.Drawing.Point(813, 43);
            this.btTempFolder.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.btTempFolder.Name = "btTempFolder";
            this.btTempFolder.Size = new System.Drawing.Size(36, 36);
            this.btTempFolder.TabIndex = 5;
            this.btTempFolder.UseVisualStyleBackColor = true;
            this.btTempFolder.Click += new System.EventHandler(this.btTempFolder_Click);
            // 
            // SimultaneousDownloadsLabel
            // 
            this.SimultaneousDownloadsLabel.AutoSize = true;
            this.SimultaneousDownloadsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SimultaneousDownloadsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SimultaneousDownloadsLabel.Location = new System.Drawing.Point(0, 170);
            this.SimultaneousDownloadsLabel.Margin = new System.Windows.Forms.Padding(0);
            this.SimultaneousDownloadsLabel.Name = "SimultaneousDownloadsLabel";
            this.SimultaneousDownloadsLabel.Size = new System.Drawing.Size(810, 40);
            this.SimultaneousDownloadsLabel.TabIndex = 7;
            this.SimultaneousDownloadsLabel.Text = "Descàrregues simultànies";
            this.SimultaneousDownloadsLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // TempDirLabel
            // 
            this.TempDirLabel.AutoSize = true;
            this.TempDirLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TempDirLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TempDirLabel.Location = new System.Drawing.Point(0, 0);
            this.TempDirLabel.Margin = new System.Windows.Forms.Padding(0);
            this.TempDirLabel.Name = "TempDirLabel";
            this.TempDirLabel.Size = new System.Drawing.Size(810, 40);
            this.TempDirLabel.TabIndex = 5;
            this.TempDirLabel.Text = "Directori temporal";
            this.TempDirLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // LanguageLabel
            // 
            this.LanguageLabel.AutoSize = true;
            this.LanguageLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LanguageLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LanguageLabel.Location = new System.Drawing.Point(0, 255);
            this.LanguageLabel.Margin = new System.Windows.Forms.Padding(0);
            this.LanguageLabel.Name = "LanguageLabel";
            this.LanguageLabel.Size = new System.Drawing.Size(810, 40);
            this.LanguageLabel.TabIndex = 8;
            this.LanguageLabel.Text = "Language";
            this.LanguageLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // LanguageComboBox
            // 
            this.LanguageComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LanguageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.LanguageComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LanguageComboBox.FormattingEnabled = true;
            this.LanguageComboBox.Location = new System.Drawing.Point(3, 298);
            this.LanguageComboBox.Name = "LanguageComboBox";
            this.LanguageComboBox.Size = new System.Drawing.Size(804, 37);
            this.LanguageComboBox.TabIndex = 9;
            // 
            // TxtDescriptionCheckbox
            // 
            this.TxtDescriptionCheckbox.AutoSize = true;
            this.TxtDescriptionCheckbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtDescriptionCheckbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtDescriptionCheckbox.Location = new System.Drawing.Point(3, 343);
            this.TxtDescriptionCheckbox.Name = "TxtDescriptionCheckbox";
            this.TxtDescriptionCheckbox.Size = new System.Drawing.Size(804, 39);
            this.TxtDescriptionCheckbox.TabIndex = 10;
            this.TxtDescriptionCheckbox.Text = "checkBox1";
            this.TxtDescriptionCheckbox.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.tableLayoutPanel2);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(883, 1);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(462, 210);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ETB";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Controls.Add(this.EtbPasswordLabel, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.EtbUserTextbox, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.EtbPasswordTextbox, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.EtbUserLabel, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 32);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(456, 175);
            this.tableLayoutPanel2.TabIndex = 5;
            // 
            // EtbPasswordLabel
            // 
            this.EtbPasswordLabel.AutoSize = true;
            this.EtbPasswordLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EtbPasswordLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EtbPasswordLabel.Location = new System.Drawing.Point(0, 85);
            this.EtbPasswordLabel.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.EtbPasswordLabel.Name = "EtbPasswordLabel";
            this.EtbPasswordLabel.Size = new System.Drawing.Size(453, 40);
            this.EtbPasswordLabel.TabIndex = 6;
            this.EtbPasswordLabel.Text = "Directori de descàrrega per defecte";
            this.EtbPasswordLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // EtbUserTextbox
            // 
            this.EtbUserTextbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EtbUserTextbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EtbUserTextbox.Location = new System.Drawing.Point(6, 43);
            this.EtbUserTextbox.Margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
            this.EtbUserTextbox.Name = "EtbUserTextbox";
            this.EtbUserTextbox.Size = new System.Drawing.Size(447, 36);
            this.EtbUserTextbox.TabIndex = 1;
            // 
            // EtbPasswordTextbox
            // 
            this.EtbPasswordTextbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EtbPasswordTextbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EtbPasswordTextbox.Location = new System.Drawing.Point(6, 128);
            this.EtbPasswordTextbox.Margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
            this.EtbPasswordTextbox.Name = "EtbPasswordTextbox";
            this.EtbPasswordTextbox.Size = new System.Drawing.Size(447, 36);
            this.EtbPasswordTextbox.TabIndex = 3;
            // 
            // EtbUserLabel
            // 
            this.EtbUserLabel.AutoSize = true;
            this.EtbUserLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EtbUserLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EtbUserLabel.Location = new System.Drawing.Point(0, 0);
            this.EtbUserLabel.Margin = new System.Windows.Forms.Padding(0);
            this.EtbUserLabel.Name = "EtbUserLabel";
            this.EtbUserLabel.Size = new System.Drawing.Size(456, 40);
            this.EtbUserLabel.TabIndex = 5;
            this.EtbUserLabel.Text = "Directori temporal";
            this.EtbUserLabel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1357, 503);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.SaveButton);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "SettingsForm";
            this.Text = "Preferències";
            ((System.ComponentModel.ISupportInitialize)(this.nudSimultaneousDownloads)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button SaveButton;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.TextBox tbTempPath;
        private System.Windows.Forms.NumericUpDown nudSimultaneousDownloads;
        private System.Windows.Forms.TextBox tbDefaultPath;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label TempDirLabel;
        private System.Windows.Forms.Label DowloadDirLabel;
        private System.Windows.Forms.Label SimultaneousDownloadsLabel;
        private System.Windows.Forms.Button btDefaultFolder;
        private System.Windows.Forms.Button btTempFolder;
        private System.Windows.Forms.Label LanguageLabel;
        private System.Windows.Forms.ComboBox LanguageComboBox;
        private System.Windows.Forms.CheckBox TxtDescriptionCheckbox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label EtbPasswordLabel;
        private System.Windows.Forms.TextBox EtbUserTextbox;
        private System.Windows.Forms.TextBox EtbPasswordTextbox;
        private System.Windows.Forms.Label EtbUserLabel;
    }
}
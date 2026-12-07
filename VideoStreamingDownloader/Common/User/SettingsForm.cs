using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace VideoStreamingDownloader.Common.User
{
    internal partial class SettingsForm : Form
    {
        internal SettingsForm()
        {
            InitializeComponent();
            SetTexts();
            LoadData();
            SetData();
        }

        private void SetTexts()
        {
            SaveButton.Text = Resources.Translations.Strings.SaveClose;
            LanguageLabel.Text = Resources.Translations.Strings.Language;
            this.Text = Resources.Translations.Strings.Preferences;
            TxtDescriptionCheckbox.Text = Resources.Translations.Strings.AddTxtDescription;
            EtbUserLabel.Text = Resources.Translations.Strings.User;
            EtbPasswordLabel.Text = Resources.Translations.Strings.Password;
        }

        private void LoadData()
        {
            var languages = new Dictionary<string, string>
            {
                { "en", Resources.Translations.Strings.eng },
                { "ca", Resources.Translations.Strings.cat }
            };

            LanguageComboBox.DataSource = new BindingSource(languages, null);
            LanguageComboBox.DisplayMember = "Value";
            LanguageComboBox.ValueMember = "Key";
        }

        private void SetData()
        {
            SetSettingsData();
            SetEtbData();
        }

        private void SetSettingsData()
        {
            tbDefaultPath.Text = Program.User.Settings.DefaultDownloadPath;
            tbTempPath.Text = Program.User.Settings.TempPath;
            nudSimultaneousDownloads.Value = Program.User.Settings.SimultaneousDownloads;
            LanguageComboBox.SelectedValue = Program.User.Settings.Language;
            TxtDescriptionCheckbox.Checked = Program.User.Settings.AddTxtDescription;
        }

        private void SetEtbData()
        {
            EtbUserTextbox.Text = Program.User.ETB.Username;
            EtbPasswordTextbox.Text = Program.User.ETB.Password;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            SaveSettings();
            SaveEtb();

            Close();
        }

        private void SaveSettings()
        {
            string language = LanguageComboBox.SelectedValue.ToString();
            bool languageChanged = Program.User.Settings.Language != language;

            Program.User.Settings.Save(tbTempPath.Text, tbDefaultPath.Text, (int)nudSimultaneousDownloads.Value, language, TxtDescriptionCheckbox.Checked);

            if (languageChanged)
                Program.SetLanguage(Program.User.Settings.Language);
        }

        private void SaveEtb()
        {
            Program.User.ETB.Save(EtbUserTextbox.Text, EtbPasswordTextbox.Text);
        }

        private void btDefaultFolder_Click(object sender, EventArgs e)
        {
            ChooseFolder(tbDefaultPath);
        }

        private void btTempFolder_Click(object sender, EventArgs e)
        {
            ChooseFolder(tbTempPath);
        }

        private void ChooseFolder(TextBox tb)
        {
            folderBrowserDialog1.SelectedPath = tb.Text;
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                tb.Text = folderBrowserDialog1.SelectedPath;
        }
    }
}

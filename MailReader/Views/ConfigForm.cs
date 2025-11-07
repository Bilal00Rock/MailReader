using MailReader.Models;
using MailReader.Units;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MailReader.Views
{
    public partial class ConfigForm : Form
    {
        private MailConfig currentConfig;
        public ConfigForm()
        {
            InitializeComponent();
        }

        private void ConfigForm_Load(object sender, EventArgs e)
        {
            currentConfig = ConfigManager.LoadConfig();
            LoadConfigUI();
            //Outlook Graph API not testable; Reason: no credentials
            rbOutlook.Enabled = false;
        }
        private void LoadConfigUI()
        {
            textBoxPassword.UseSystemPasswordChar = PasswordPropertyTextAttribute.Yes.Password;
            numericUpDownFetchLimit.Text = currentConfig.FetchLimit.ToString();
            numericUpDownRefreshRate.Text = currentConfig.RefreshInterval.ToString();
            switch (currentConfig.Provider?.ToUpper())
            {
                case "POP3":
                    rbPop3.Checked = true;
                    ShowPop3();
                    textBoxHost.Text = currentConfig.Pop3.Host;
                    textBoxPort.Text = currentConfig.Pop3.Port.ToString();
                    textBoxUsername.Text = currentConfig.Pop3.Username;
                    textBoxPassword.Text = currentConfig.Pop3.Password;
                    
                    break;
                //Not testable
                case "OUTLOOKGRAPH":
                    rbOutlook.Checked = true;
                    ShowOutlook();
                    textBoxClientID.Text = currentConfig.OutlookGraph.ClientId;
                    textBoxTenentId.Text = currentConfig.OutlookGraph.TenantId;
                    textBoxClntSecret.Text = currentConfig.OutlookGraph.ClientSecret;
                    break;

                default:
                    rbImap.Checked = true;
                    ShowImap();
                    textBoxHost.Text = currentConfig.Imap.Host;
                    textBoxPort.Text = currentConfig.Imap.Port.ToString();
                    textBoxUsername.Text = currentConfig.Imap.Username;
                    textBoxPassword.Text = currentConfig.Imap.Password;
                    break;
            }
        }
        private void rbImap_CheckedChanged(object sender, EventArgs e)
        {
            ShowImap();
        }

        private void rbPop3_CheckedChanged(object sender, EventArgs e)
        {
            ShowPop3();
        }

        private void rbOutlook_CheckedChanged(object sender, EventArgs e)
        {
            ShowOutlook();
        }

        private void ShowImap() { groupBox2.Visible = true; groupBoxOutlook.Visible = false; groupBox3.Visible = true; groupBoxOutlook2.Visible = false; }
        private void ShowPop3() { groupBox2.Visible = true; groupBoxOutlook.Visible = false; groupBox3.Visible = true; groupBoxOutlook2.Visible = false; }
        private void ShowOutlook() { groupBox2.Visible = false; groupBoxOutlook.Visible = true; groupBox3.Visible = false; groupBoxOutlook2.Visible = true; }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (rbImap.Checked)
            {
                currentConfig.Provider = "IMAP";
                currentConfig.Imap.Host = textBoxHost.Text;
                currentConfig.Imap.Port = int.Parse(textBoxPort.Text);
                currentConfig.Imap.Username = textBoxUsername.Text;
                currentConfig.Imap.Password = textBoxPassword.Text;
            }
            else if (rbPop3.Checked)
            {
                currentConfig.Provider = "POP3";
                currentConfig.Pop3.Host = textBoxHost.Text;
                currentConfig.Pop3.Port = int.Parse(textBoxPort.Text);
                currentConfig.Pop3.Username = textBoxUsername.Text;
                currentConfig.Pop3.Password = textBoxPassword.Text;
            }
            else
            {
                currentConfig.Provider = "OUTLOOKGRAPH";
                currentConfig.OutlookGraph.ClientId = textBoxClientID.Text;
                currentConfig.OutlookGraph.TenantId = textBoxTenentId.Text;
                currentConfig.OutlookGraph.ClientSecret = textBoxClntSecret.Text;
            }
            currentConfig.FetchLimit = int.Parse(numericUpDownFetchLimit.Text);
            currentConfig.RefreshInterval = int.Parse(numericUpDownRefreshRate.Text);
            ConfigManager.SaveConfig(currentConfig);

            // Refresh main form if open
            foreach (Form form in Application.OpenForms)
            {
                if (form is MainForm main)
                {
                    main.Invoke(new Action(async () => await main.RefreshMails()));
                    break;
                }
            }

            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private const string ConfigFileName = "mail.config.json";
        private void btnReset_Click(object sender, EventArgs e)
        {
            string sourcePath = Path.Combine(Application.StartupPath, @"..\..\Resources\", ConfigFileName);
            string destPath = Path.Combine(Application.StartupPath, ConfigFileName);
            if (File.Exists(sourcePath))
                File.Copy(sourcePath, destPath, true);
            currentConfig = ConfigManager.LoadConfig();
            LoadConfigUI();
        }

        private void checkBoxShowHide_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxShowHide.Checked)
            {
                textBoxPassword.UseSystemPasswordChar = PasswordPropertyTextAttribute.No.Password;
            }
            else
            {
                //Hides Textbox password
                textBoxPassword.UseSystemPasswordChar = PasswordPropertyTextAttribute.Yes.Password;
            }
        }
    }
}

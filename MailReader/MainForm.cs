using MailReader.Models;
using MailReader.Services;
using MailReader.Units;
using MailReader.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MailReader
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private ImapService imapService;
        private async Task<bool> LoadEmails()
        {
            
            timer1.Stop();
            labelStatus.Text = "Fetching Emails...";
            var config = ConfigManager.LoadConfig();
            var reader = new MailReaderService(config);
            timer1.Interval = config.RefreshInterval * 60000; // refresh every 60 seconds
            

            try
            {
                var emails = await reader.FetchLatestEmailsAsync();
                dgvEmails.DataSource = emails;
                labelStatus.ForeColor = Color.Green;
                labelStatus.Text = $"Loaded {emails.Count} emails via {config.Provider}";
                return true;

            }
            catch (Exception ex)
            {
                dgvEmails.DataSource = null;
                MessageBox.Show($"Error fetching emails:\n{ex.Message}", "Mail Reader", MessageBoxButtons.OK, MessageBoxIcon.Error);
                labelStatus.ForeColor = Color.Red;
                labelStatus.Text = "Connection failed.";
                return false;
                

            }
            finally { timer1.Start(); }
        }
        public async Task RefreshMails()
        {
            labelStatus.ForeColor = Color.DarkGoldenrod;
            labelStatus.Text = "Refreshing emails...";
            await Task.Delay(300);

            try
            {
                await LoadEmails();
                labelStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                labelStatus.ForeColor = Color.Red;
                labelStatus.Text = "Refresh failed!";
                MessageBox.Show($"Error refreshing inbox:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                timer1.Stop();
            }
        }
        private async void MainForm_Load(object sender, EventArgs e)
        {
            ConfigureEmailGrid();
            labelStatus.ForeColor = Color.Olive;
            labelStatus.Text = "Loading configuration...";

            try
            {
                var config = ConfigManager.LoadConfig();

                //Initialize the IMAP service with IDLE
                imapService = new ImapService(config);
                imapService.NewMailArrived += ImapService_NewMailArrived;

                //Load emails initially
                var success = await LoadEmails();
                if (!success) 
                {
                    labelStatus.ForeColor = Color.Red;
                    labelStatus.Text = "Failed to load emails. IMAP listening not started.";
                    return;
                }
                //Start the IMAP IDLE listener in the background
                _ = imapService.StartListeningAsync();

                labelStatus.ForeColor = Color.Green;
                labelStatus.Text = "Listening for new emails...";
            }
            catch (Exception ex)
            {
                labelStatus.ForeColor = Color.Red;
                labelStatus.Text = "Connection failed!";
                MessageBox.Show($"Error connecting to mail server:\n{ex.Message}",
                    "Mail Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private async void ImapService_NewMailArrived(object sender, EventArgs e)
        {
            
            await Task.Run(() =>
            {
                BeginInvoke(new Action(async () =>
                {

                    var notifyIcon = new NotifyIcon
                    {
                        Icon = SystemIcons.Information,
                        Visible = true,
                        BalloonTipTitle = "New Email Received",
                        BalloonTipText = "A new message just arrived!"
                    };
                    notifyIcon.ShowBalloonTip(3000);
                    try
                    {
                    await LoadEmails();
                    labelStatus.Text = "Inbox updated";
                    labelStatus.ForeColor = Color.Green;

                    }
                    catch(Exception ex)
                    {
                        labelStatus.ForeColor = Color.Red;
                        labelStatus.Text = $"Connection failed!: {ex.Message}";
                    }

                }));
            });
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            // Schedule a layout update once the form is fully visible
            BeginInvoke(new Action(() =>
            {
                FixGridColumnSizing();  
            }));
        }

        private void FixGridColumnSizing()
        {
            if (dgvEmails.Columns.Count == 0)
                return;

            //Suspend drawing to avoid flicker
            dgvEmails.SuspendLayout();

            //Force a proper re-layout after the control is visible
            dgvEmails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvEmails.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dgvEmails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvEmails.ResumeLayout();
            dgvEmails.Refresh();
        }

        private void ConfigureEmailGrid()
        {
           
            dgvEmails.Columns.Clear();
            dgvEmails.AutoGenerateColumns = false;

           
            // --- Base styling
            dgvEmails.BorderStyle = BorderStyle.None;
            dgvEmails.BackgroundColor = Color.White;
            dgvEmails.GridColor = Color.FromArgb(230, 230, 230);
            dgvEmails.RowHeadersVisible = false;
            dgvEmails.AllowUserToAddRows = false;
            dgvEmails.AllowUserToResizeRows = false;
            dgvEmails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmails.MultiSelect = false;
            dgvEmails.ReadOnly = true;
            dgvEmails.Cursor = Cursors.Default;
            dgvEmails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmails.EnableHeadersVisualStyles = false;
            dgvEmails.CellBorderStyle = DataGridViewCellBorderStyle.None;

            // --- Fonts & colors
            dgvEmails.DefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            dgvEmails.DefaultCellStyle.ForeColor = Color.FromArgb(40, 40, 40);
            dgvEmails.DefaultCellStyle.BackColor = Color.White;

            // brighter selection color (lighter than header blue)
            dgvEmails.DefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 178, 255); // bright sky blue
            dgvEmails.DefaultCellStyle.SelectionForeColor = Color.Black;

            // --- Header styling (slightly darker blue)
            dgvEmails.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            dgvEmails.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204); // darker blue
            dgvEmails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEmails.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvEmails.ColumnHeadersHeight = 42;
            dgvEmails.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // --- Row setup
            dgvEmails.RowTemplate.Height = 38;
            dgvEmails.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvEmails.DefaultCellStyle.Padding = new Padding(10, 5, 10, 5);
            dgvEmails.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvEmails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // --- Columns
            var colFrom = new DataGridViewTextBoxColumn
            {
                HeaderText = "From",
                DataPropertyName = "From",
                FillWeight = 28,
                MinimumWidth = 160
            };
            var colSubject = new DataGridViewTextBoxColumn
            {
                HeaderText = "Subject",
                DataPropertyName = "Subject",
                FillWeight = 45,
                MinimumWidth = 260
            };
            var colDate = new DataGridViewTextBoxColumn
            {
                HeaderText = "Received",
                DataPropertyName = "ReceivedDate",
                FillWeight = 20,
                MinimumWidth = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "g" }
            };
            var colRead = new DataGridViewTextBoxColumn
            {
                HeaderText = "Read",
                DataPropertyName = "IsRead",
                FillWeight = 7,
                MinimumWidth = 90
            };

            dgvEmails.Columns.AddRange(colFrom, colSubject, colDate, colRead);

            // --- Hover highlight effect
            dgvEmails.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0 && !dgvEmails.Rows[e.RowIndex].Selected)
                    dgvEmails.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(235, 245, 255);
            };
            dgvEmails.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex >= 0 && !dgvEmails.Rows[e.RowIndex].Selected)
                    dgvEmails.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                        e.RowIndex % 2 == 0 ? Color.White : Color.FromArgb(248, 249, 250);
            };
        }
   

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await RefreshMails();
        }

        private void MainForm_ResizeEnd(object sender, EventArgs e)
        {
            FixGridColumnSizing();
        }

        private void dgvEmails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // ignore header clicks

            var selectedMail = dgvEmails.Rows[e.RowIndex].DataBoundItem as MailModel;
            if (selectedMail == null) return;

            var detailForm = new MailDetailForm(selectedMail);
            detailForm.ShowDialog(this);
        }

        private async void refreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await RefreshMails();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {

            _ = Task.Run(async () =>
            {
                if (imapService != null)
                    await imapService.StopListeningAsync();
            });
        }
            
        private void btnSettings_Click(object sender, EventArgs e)
        {
            var configForm = new ConfigForm();
            configForm.ShowDialog(this);
        }

        private async void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                await RefreshMails();

                labelStatus.ForeColor = Color.Green;
                labelStatus.Text = $"Auto Refreshed, Updated at {DateTime.Now:T} ";
            }
            catch (Exception ex)
            {
                labelStatus.ForeColor = Color.Red;
                labelStatus.Text = $"Auto-refresh failed:{ex.Message} ";
            }
        }
    }
}

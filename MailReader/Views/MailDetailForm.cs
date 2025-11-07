using MailReader.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace MailReader.Views
{
    public partial class MailDetailForm : Form
    {
        private readonly MailModel _mail;
        public MailDetailForm(MailModel mail)
        {
            InitializeComponent();
            _mail = mail;
        }

        private void MailDetailForm_Load(object sender, EventArgs e)
        {

            lblSubject.Text = _mail.Subject ?? "(no subject)";
            lblFrom.Text = $"From: {_mail.From}";
            lblDate.Text = $"Received: {_mail.ReceivedDate:g}";

           
            if (!string.IsNullOrWhiteSpace(_mail.BodyHtml))
            {
                webBrowserBody.DocumentText = _mail.BodyHtml;
            }
            else
            {
                webBrowserBody.DocumentText = $"<pre>{System.Net.WebUtility.HtmlEncode(_mail.BodyText ?? "(no content)")}</pre>";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}

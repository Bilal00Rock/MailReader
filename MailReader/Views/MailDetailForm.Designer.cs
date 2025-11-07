namespace MailReader.Views
{
    partial class MailDetailForm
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
            this.groupBoxSub = new System.Windows.Forms.GroupBox();
            this.lblSubject = new System.Windows.Forms.Label();
            this.groupBoxSend = new System.Windows.Forms.GroupBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.webBrowserBody = new System.Windows.Forms.WebBrowser();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblDate = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBoxSub.SuspendLayout();
            this.groupBoxSend.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxSub
            // 
            this.groupBoxSub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(212)))), ((int)(((byte)(255)))));
            this.groupBoxSub.Controls.Add(this.lblSubject);
            this.groupBoxSub.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.groupBoxSub.Location = new System.Drawing.Point(12, 67);
            this.groupBoxSub.Margin = new System.Windows.Forms.Padding(30);
            this.groupBoxSub.Name = "groupBoxSub";
            this.groupBoxSub.Padding = new System.Windows.Forms.Padding(30);
            this.groupBoxSub.Size = new System.Drawing.Size(659, 77);
            this.groupBoxSub.TabIndex = 0;
            this.groupBoxSub.TabStop = false;
            this.groupBoxSub.Text = "Subject";
            // 
            // lblSubject
            // 
            this.lblSubject.AutoEllipsis = true;
            this.lblSubject.AutoSize = true;
            this.lblSubject.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubject.Location = new System.Drawing.Point(15, 28);
            this.lblSubject.MaximumSize = new System.Drawing.Size(500, 50);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(74, 25);
            this.lblSubject.TabIndex = 0;
            this.lblSubject.Text = "Subject";
            this.lblSubject.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBoxSend
            // 
            this.groupBoxSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(212)))), ((int)(((byte)(255)))));
            this.groupBoxSend.Controls.Add(this.lblFrom);
            this.groupBoxSend.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.groupBoxSend.Location = new System.Drawing.Point(12, 156);
            this.groupBoxSend.Margin = new System.Windows.Forms.Padding(30);
            this.groupBoxSend.Name = "groupBoxSend";
            this.groupBoxSend.Padding = new System.Windows.Forms.Padding(30);
            this.groupBoxSend.Size = new System.Drawing.Size(659, 73);
            this.groupBoxSend.TabIndex = 1;
            this.groupBoxSend.TabStop = false;
            this.groupBoxSend.Text = "Sender";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoEllipsis = true;
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblFrom.Location = new System.Drawing.Point(15, 28);
            this.lblFrom.MaximumSize = new System.Drawing.Size(500, 50);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(71, 25);
            this.lblFrom.TabIndex = 1;
            this.lblFrom.Text = "Sender";
            this.lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.webBrowserBody);
            this.panel1.Location = new System.Drawing.Point(12, 238);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(659, 517);
            this.panel1.TabIndex = 2;
            // 
            // webBrowserBody
            // 
            this.webBrowserBody.AllowNavigation = false;
            this.webBrowserBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowserBody.Location = new System.Drawing.Point(0, 0);
            this.webBrowserBody.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowserBody.Name = "webBrowserBody";
            this.webBrowserBody.Size = new System.Drawing.Size(659, 517);
            this.webBrowserBody.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnClose);
            this.panel2.Location = new System.Drawing.Point(12, 765);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(659, 44);
            this.panel2.TabIndex = 3;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(134)))), ((int)(((byte)(182)))), ((int)(((byte)(246)))));
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(134)))), ((int)(((byte)(182)))), ((int)(((byte)(246)))));
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(0, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(659, 44);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDate.Location = new System.Drawing.Point(15, 9);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(93, 25);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "date/time";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(212)))), ((int)(((byte)(255)))));
            this.panel3.Controls.Add(this.lblDate);
            this.panel3.Location = new System.Drawing.Point(12, 12);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(659, 43);
            this.panel3.TabIndex = 5;
            // 
            // MailDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(107)))), ((int)(((byte)(135)))));
            this.ClientSize = new System.Drawing.Size(682, 820);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.groupBoxSend);
            this.Controls.Add(this.groupBoxSub);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "MailDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "MailDetailForm";
            this.Load += new System.EventHandler(this.MailDetailForm_Load);
            this.groupBoxSub.ResumeLayout(false);
            this.groupBoxSub.PerformLayout();
            this.groupBoxSend.ResumeLayout(false);
            this.groupBoxSend.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxSub;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.GroupBox groupBoxSend;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.WebBrowser webBrowserBody;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Panel panel3;
    }
}
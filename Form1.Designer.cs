namespace Laba8
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblUrl = new System.Windows.Forms.Label();
            this.txtUrl = new System.Windows.Forms.TextBox();
            this.btnDownload = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabRawXml = new System.Windows.Forms.TabPage();
            this.rtbRawXml = new System.Windows.Forms.RichTextBox();
            this.tabFormattedNews = new System.Windows.Forms.TabPage();
            this.rtbFormattedNews = new System.Windows.Forms.RichTextBox();
            this.tabDatabase = new System.Windows.Forms.TabPage();
            this.rtbDbOutput = new System.Windows.Forms.RichTextBox();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnSaveToDb = new System.Windows.Forms.Button();
            this.btnLoadFromDb = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControl.SuspendLayout();
            this.tabRawXml.SuspendLayout();
            this.tabFormattedNews.SuspendLayout();
            this.tabDatabase.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // lblUrl
            this.lblUrl.AutoSize = true;
            this.lblUrl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblUrl.Location = new System.Drawing.Point(12, 15);
            this.lblUrl.Name = "lblUrl";
            this.lblUrl.Size = new System.Drawing.Size(110, 17);
            this.lblUrl.Text = "Адрес RSS-ленты:";

            // txtUrl
            this.txtUrl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtUrl.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtUrl.Location = new System.Drawing.Point(128, 12);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.Size = new System.Drawing.Size(548, 25);

            // btnDownload
            this.btnDownload.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDownload.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnDownload.Location = new System.Drawing.Point(682, 10);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(140, 30);
            this.btnDownload.Text = "Загрузить ленту";
            this.btnDownload.UseVisualStyleBackColor = true;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);

            // tabControl
            this.tabControl.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.tabControl.Controls.Add(this.tabRawXml);
            this.tabControl.Controls.Add(this.tabFormattedNews);
            this.tabControl.Controls.Add(this.tabDatabase);
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.tabControl.Location = new System.Drawing.Point(12, 48);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(810, 440);

            // tabRawXml
            this.tabRawXml.Controls.Add(this.rtbRawXml);
            this.tabRawXml.Name = "tabRawXml";
            this.tabRawXml.Padding = new System.Windows.Forms.Padding(3);
            this.tabRawXml.Size = new System.Drawing.Size(802, 409);
            this.tabRawXml.Text = "Исходный XML";

            // rtbRawXml
            this.rtbRawXml.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbRawXml.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtbRawXml.Name = "rtbRawXml";
            this.rtbRawXml.ReadOnly = true;

            // tabFormattedNews
            this.tabFormattedNews.Controls.Add(this.rtbFormattedNews);
            this.tabFormattedNews.Name = "tabFormattedNews";
            this.tabFormattedNews.Padding = new System.Windows.Forms.Padding(3);
            this.tabFormattedNews.Size = new System.Drawing.Size(802, 409);
            this.tabFormattedNews.Text = "Новости";

            // rtbFormattedNews
            this.rtbFormattedNews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbFormattedNews.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.rtbFormattedNews.Name = "rtbFormattedNews";
            this.rtbFormattedNews.ReadOnly = true;

            // tabDatabase
            this.tabDatabase.Controls.Add(this.rtbDbOutput);
            this.tabDatabase.Controls.Add(this.panelButtons);
            this.tabDatabase.Name = "tabDatabase";
            this.tabDatabase.Padding = new System.Windows.Forms.Padding(3);
            this.tabDatabase.Size = new System.Drawing.Size(802, 409);
            this.tabDatabase.Text = "База данных SQLite";

            // rtbDbOutput
            this.rtbDbOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbDbOutput.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.rtbDbOutput.Name = "rtbDbOutput";
            this.rtbDbOutput.ReadOnly = true;

            // panelButtons
            this.panelButtons.Controls.Add(this.btnSaveToDb);
            this.panelButtons.Controls.Add(this.btnLoadFromDb);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(3, 3);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(796, 45);

            // btnSaveToDb
            this.btnSaveToDb.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSaveToDb.Location = new System.Drawing.Point(5, 8);
            this.btnSaveToDb.Name = "btnSaveToDb";
            this.btnSaveToDb.Size = new System.Drawing.Size(180, 30);
            this.btnSaveToDb.Text = "Записать в БД";
            this.btnSaveToDb.UseVisualStyleBackColor = true;
            this.btnSaveToDb.Click += new System.EventHandler(this.btnSaveToDb_Click);

            // btnLoadFromDb
            this.btnLoadFromDb.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLoadFromDb.Location = new System.Drawing.Point(195, 8);
            this.btnLoadFromDb.Name = "btnLoadFromDb";
            this.btnLoadFromDb.Size = new System.Drawing.Size(180, 30);
            this.btnLoadFromDb.Text = "Вывести из БД";
            this.btnLoadFromDb.UseVisualStyleBackColor = true;
            this.btnLoadFromDb.Click += new System.EventHandler(this.btnLoadFromDb_Click);

            // statusStrip
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.toolStripStatusLabel
            });
            this.statusStrip.Location = new System.Drawing.Point(0, 495);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(834, 22);

            // toolStripStatusLabel
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Text = "Готово";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 517);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btnDownload);
            this.Controls.Add(this.txtUrl);
            this.Controls.Add(this.lblUrl);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(650, 450);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ЛР8 — RSS-лента и SQLite | Яров И.М. БИВТ-25-2";
            this.tabControl.ResumeLayout(false);
            this.tabRawXml.ResumeLayout(false);
            this.tabFormattedNews.ResumeLayout(false);
            this.tabDatabase.ResumeLayout(false);
            this.panelButtons.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblUrl;
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.Button btnDownload;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabRawXml;
        private System.Windows.Forms.RichTextBox rtbRawXml;
        private System.Windows.Forms.TabPage tabFormattedNews;
        private System.Windows.Forms.RichTextBox rtbFormattedNews;
        private System.Windows.Forms.TabPage tabDatabase;
        private System.Windows.Forms.RichTextBox rtbDbOutput;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnSaveToDb;
        private System.Windows.Forms.Button btnLoadFromDb;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
    }
}

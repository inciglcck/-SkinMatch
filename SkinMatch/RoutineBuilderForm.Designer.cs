using System;
using System.Drawing;
using System.Windows.Forms;

namespace SkinMatch
{
    partial class RoutineBuilderForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSub;
        private Panel pnlMorning;
        private Panel pnlEvening;
        private Label lblMorningTitle;
        private Label lblEveningTitle;
        private CheckedListBox clbMorning;
        private CheckedListBox clbEvening;
        private Panel pnlAlert;
        private Label lblAlertTitle;
        private Label lblAlertText;
        private Button btnAnalyze;
        private Button btnSave;
        private Button btnBack;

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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSub = new Label();

            pnlMorning = new Panel();
            lblMorningTitle = new Label();
            clbMorning = new CheckedListBox();

            pnlEvening = new Panel();
            lblEveningTitle = new Label();
            clbEvening = new CheckedListBox();

            pnlAlert = new Panel();
            lblAlertTitle = new Label();
            lblAlertText = new Label();

            btnAnalyze = new Button();
            btnSave = new Button();
            btnBack = new Button();

            SuspendLayout();

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ColorTranslator.FromHtml("#FAF7F5");
            ClientSize = new Size(1060, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SkinMatch — Rutin Planlayıcı & Çakışma Analizi";

            // Üst Başlık
            pnlHeader.BackColor = Color.White;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 76;

            lblTitle.Text = "🗓️ Rutin Planlayıcı & Çakışma Analizi";
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = ColorTranslator.FromHtml("#2B2428");
            lblTitle.Location = new Point(24, 14);
            lblTitle.AutoSize = true;

            lblSub.Text = "Sabah ve akşam adımlarını seç, aktif madde çakışmalarını kontrol et";
            lblSub.Font = new Font("Segoe UI", 9.5F);
            lblSub.ForeColor = ColorTranslator.FromHtml("#6E6268");
            lblSub.Location = new Point(26, 46);
            lblSub.AutoSize = true;

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSub);

            // Sabah Rutini Kartı
            pnlMorning.BackColor = Color.White;
            pnlMorning.Location = new Point(24, 100);
            pnlMorning.Size = new Size(495, 290);
            pnlMorning.BorderStyle = BorderStyle.FixedSingle;

            lblMorningTitle.Text = "☀️ Sabah Rutini";
            lblMorningTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblMorningTitle.ForeColor = ColorTranslator.FromHtml("#B84A64");
            lblMorningTitle.BackColor = ColorTranslator.FromHtml("#FFF0F4");
            lblMorningTitle.Dock = DockStyle.Top;
            lblMorningTitle.Height = 42;
            lblMorningTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblMorningTitle.Padding = new Padding(12, 0, 0, 0);

            clbMorning.Location = new Point(16, 56);
            clbMorning.Size = new Size(462, 214);
            clbMorning.BorderStyle = BorderStyle.None;
            clbMorning.Font = new Font("Segoe UI", 10.5F);
            clbMorning.CheckOnClick = true;
            clbMorning.Items.AddRange(new object[]
            {
                "Temizleyici",
                "C Vitamini",
                "Nemlendirici",
                "Güneş Kremi"
            });

            pnlMorning.Controls.Add(clbMorning);
            pnlMorning.Controls.Add(lblMorningTitle);

            // Akşam Rutini Kartı
            pnlEvening.BackColor = Color.White;
            pnlEvening.Location = new Point(540, 100);
            pnlEvening.Size = new Size(495, 290);
            pnlEvening.BorderStyle = BorderStyle.FixedSingle;

            lblEveningTitle.Text = "🌙 Akşam Rutini";
            lblEveningTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblEveningTitle.ForeColor = ColorTranslator.FromHtml("#5B46A8");
            lblEveningTitle.BackColor = ColorTranslator.FromHtml("#F3EEFF");
            lblEveningTitle.Dock = DockStyle.Top;
            lblEveningTitle.Height = 42;
            lblEveningTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblEveningTitle.Padding = new Padding(12, 0, 0, 0);

            clbEvening.Location = new Point(16, 56);
            clbEvening.Size = new Size(462, 214);
            clbEvening.BorderStyle = BorderStyle.None;
            clbEvening.Font = new Font("Segoe UI", 10.5F);
            clbEvening.CheckOnClick = true;
            clbEvening.Items.AddRange(new object[]
            {
                "Yüz Yıkama Jeli",
                "Retinol Serum",
                "AHA/BHA Tonik",
                "Bariyer Krem"
            });

            pnlEvening.Controls.Add(clbEvening);
            pnlEvening.Controls.Add(lblEveningTitle);

            // Çakışma Uyarısı Bandı
            pnlAlert.BackColor = ColorTranslator.FromHtml("#FFEAEA");
            pnlAlert.Location = new Point(24, 412);
            pnlAlert.Size = new Size(1011, 112);
            pnlAlert.BorderStyle = BorderStyle.FixedSingle;

            lblAlertTitle.Text = "⚠️ Çakışma Uyarısı!";
            lblAlertTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblAlertTitle.ForeColor = ColorTranslator.FromHtml("#B42318");
            lblAlertTitle.Location = new Point(18, 16);
            lblAlertTitle.AutoSize = true;

            lblAlertText.Text = "Retinol ve AHA/BHA aynı akşam rutininde kullanılamaz! (Yüksek Tahriş Riski - SKA-3 Sağlık Uyarısı)";
            lblAlertText.Font = new Font("Segoe UI", 10F);
            lblAlertText.ForeColor = ColorTranslator.FromHtml("#7A271A");
            lblAlertText.Location = new Point(20, 52);
            lblAlertText.AutoSize = true;

            pnlAlert.Controls.Add(lblAlertTitle);
            pnlAlert.Controls.Add(lblAlertText);

            // Alt Butonlar
            btnBack.Text = "← Ana Panele Dön";
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.BackColor = Color.White;
            btnBack.ForeColor = ColorTranslator.FromHtml("#3A2E34");
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Location = new Point(24, 556);
            btnBack.Size = new Size(180, 44);
            btnBack.Cursor = Cursors.Hand;

            btnAnalyze.Text = "Çakışma Analizi Yap";
            btnAnalyze.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAnalyze.BackColor = ColorTranslator.FromHtml("#E87A90");
            btnAnalyze.ForeColor = Color.White;
            btnAnalyze.FlatStyle = FlatStyle.Flat;
            btnAnalyze.FlatAppearance.BorderSize = 0;
            btnAnalyze.Location = new Point(715, 556);
            btnAnalyze.Size = new Size(165, 44);
            btnAnalyze.Cursor = Cursors.Hand;

            btnSave.Text = "Rutini Kaydet";
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.BackColor = ColorTranslator.FromHtml("#7C69EF");
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Location = new Point(892, 556);
            btnSave.Size = new Size(143, 44);
            btnSave.Cursor = Cursors.Hand;

            Controls.Add(btnSave);
            Controls.Add(btnAnalyze);
            Controls.Add(btnBack);
            Controls.Add(pnlAlert);
            Controls.Add(pnlEvening);
            Controls.Add(pnlMorning);
            Controls.Add(pnlHeader);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
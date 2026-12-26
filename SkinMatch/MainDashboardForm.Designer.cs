using System;
using System.Drawing;
using System.Windows.Forms;

namespace SkinMatch
{
    partial class MainDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSidebar;
        private Panel pnlTopBar;
        private Panel pnlContent;
        private Label lblBrand;
        private Label lblManagerBadge;
        private Button btnNavDashboard;
        private Button btnNavRoutine;
        private Button btnNavProducts;
        private Button btnNavConflicts;
        private Button btnNavExpert;
        private Button btnNavSka;
        private Button btnLogout;

        private Panel pnlCardScore;
        private Panel pnlCardExpiring;
        private Panel pnlCardSka;
        private Panel pnlCardSkin;

        private Panel pnlWelcome;
        private Label lblWelcomeTitle;
        private Label lblWelcomeSub;
        private Label lblExpiringAlert;

        private Panel pnlOverview;
        private Label lblOverviewTitle;
        private DataGridView dgvOverview;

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
            pnlSidebar = new Panel();
            lblBrand = new Label();
            btnNavDashboard = new Button();
            btnNavRoutine = new Button();
            btnNavProducts = new Button();
            btnNavConflicts = new Button();
            btnNavExpert = new Button();
            btnNavSka = new Button();
            btnLogout = new Button();

            pnlTopBar = new Panel();
            lblManagerBadge = new Label();

            pnlContent = new Panel();
            pnlCardScore = new Panel();
            pnlCardExpiring = new Panel();
            pnlCardSka = new Panel();
            pnlCardSkin = new Panel();

            pnlWelcome = new Panel();
            lblWelcomeTitle = new Label();
            lblWelcomeSub = new Label();
            lblExpiringAlert = new Label();

            pnlOverview = new Panel();
            lblOverviewTitle = new Label();
            dgvOverview = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)dgvOverview).BeginInit();
            SuspendLayout();

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ColorTranslator.FromHtml("#FAF7F5");
            ClientSize = new Size(1220, 740);
            MinimumSize = new Size(1060, 660);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SkinMatch — Ana Panel";

            // Sol Menü
            pnlSidebar.BackColor = ColorTranslator.FromHtml("#FFF4F7");
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 225;

            lblBrand.Text = "🧴 SkinMatch";
            lblBrand.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBrand.ForeColor = ColorTranslator.FromHtml("#C85A72");
            lblBrand.Location = new Point(18, 22);
            lblBrand.AutoSize = true;

            ConfigureNavButton(btnNavDashboard, 80, "🏠  Ana Panel", true);
            ConfigureNavButton(btnNavRoutine, 128, "🗓️  Rutin Planlayıcı", false);
            ConfigureNavButton(btnNavProducts, 176, "🧴  Ürün Dolabı", false);
            ConfigureNavButton(btnNavConflicts, 224, "⚠️  Çakışma Analizi", false);
            ConfigureNavButton(btnNavExpert, 272, "🩺  Uzman Paneli", false);
            ConfigureNavButton(btnNavSka, 320, "🌿  SKA Raporu", false);

            btnLogout.Text = "🚪  Çıkış";
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = ColorTranslator.FromHtml("#7A4954");
            btnLogout.BackColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#E8C5CE");
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.Location = new Point(16, 676);
            btnLogout.Size = new Size(192, 42);
            btnLogout.Cursor = Cursors.Hand;

            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Controls.Add(btnNavDashboard);
            pnlSidebar.Controls.Add(btnNavRoutine);
            pnlSidebar.Controls.Add(btnNavProducts);
            pnlSidebar.Controls.Add(btnNavConflicts);
            pnlSidebar.Controls.Add(btnNavExpert);
            pnlSidebar.Controls.Add(btnNavSka);
            pnlSidebar.Controls.Add(btnLogout);

            // Üst Bar
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Height = 58;

            lblManagerBadge.Text = "Yönetici: İnci Gülçiçek  •  BSM2035";
            lblManagerBadge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblManagerBadge.ForeColor = ColorTranslator.FromHtml("#5A4951");
            lblManagerBadge.Location = new Point(24, 18);
            lblManagerBadge.AutoSize = true;
            pnlTopBar.Controls.Add(lblManagerBadge);

            // İçerik Alanı (Padding sıfır, koordinatlar net)
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = ColorTranslator.FromHtml("#FAF7F5");

            // 4 Üst Kart (tek satırda yan yana)
            ConfigureMetricCard(pnlCardScore, 24, 18, "#EAF7F1", "#2E7D5B", "✅  Rutin Güven Skoru", "%92");
            ConfigureMetricCard(pnlCardExpiring, 256, 18, "#FFF6E5", "#B56A00", "⏳  SKT Yaklaşan", "1 Ürün");
            ConfigureMetricCard(pnlCardSka, 488, 18, "#F3EEFF", "#5B46A8", "🌿  SKA-12 Tasarruf", "+140 Puan");
            ConfigureMetricCard(pnlCardSkin, 720, 18, "#FFF0F4", "#B84A64", "✨  Cilt Tipi", "Karma");

            // Karşılama Kartı
            pnlWelcome.BackColor = Color.White;
            pnlWelcome.Location = new Point(24, 142);
            pnlWelcome.Size = new Size(912, 96);
            pnlWelcome.BorderStyle = BorderStyle.FixedSingle;
            pnlWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblWelcomeTitle.Text = "Merhaba, İnci Gülçiçek!";
            lblWelcomeTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcomeTitle.ForeColor = ColorTranslator.FromHtml("#2B2428");
            lblWelcomeTitle.Location = new Point(20, 16);
            lblWelcomeTitle.AutoSize = true;

            lblWelcomeSub.Text = "Günlük cilt bakım rutinin güvende. Aktif madde çakışmaları ve SKT durumları özetleniyor.";
            lblWelcomeSub.Font = new Font("Segoe UI", 9.5F);
            lblWelcomeSub.ForeColor = ColorTranslator.FromHtml("#6E6268");
            lblWelcomeSub.Location = new Point(22, 52);
            lblWelcomeSub.AutoSize = true;

            lblExpiringAlert.Text = "Yaklaşan SKT:\nAHA/BHA Tonik (20 Gün)";
            lblExpiringAlert.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblExpiringAlert.ForeColor = ColorTranslator.FromHtml("#B56A00");
            lblExpiringAlert.Location = new Point(680, 26);
            lblExpiringAlert.AutoSize = true;
            lblExpiringAlert.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            pnlWelcome.Controls.Add(lblWelcomeTitle);
            pnlWelcome.Controls.Add(lblWelcomeSub);
            pnlWelcome.Controls.Add(lblExpiringAlert);

            // Alt Özet Tablosu
            pnlOverview.BackColor = Color.White;
            pnlOverview.Location = new Point(24, 258);
            pnlOverview.Size = new Size(912, 396);
            pnlOverview.BorderStyle = BorderStyle.FixedSingle;
            pnlOverview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            lblOverviewTitle.Text = "Rutin Ürün Özeti";
            lblOverviewTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOverviewTitle.ForeColor = ColorTranslator.FromHtml("#2B2428");
            lblOverviewTitle.Location = new Point(18, 14);
            lblOverviewTitle.AutoSize = true;

            dgvOverview.Location = new Point(18, 48);
            dgvOverview.Size = new Size(874, 330);
            dgvOverview.BackgroundColor = Color.White;
            dgvOverview.BorderStyle = BorderStyle.None;
            dgvOverview.ReadOnly = true;
            dgvOverview.AllowUserToAddRows = false;
            dgvOverview.RowHeadersVisible = false;
            dgvOverview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOverview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            pnlOverview.Controls.Add(lblOverviewTitle);
            pnlOverview.Controls.Add(dgvOverview);

            pnlContent.Controls.Add(pnlCardScore);
            pnlContent.Controls.Add(pnlCardExpiring);
            pnlContent.Controls.Add(pnlCardSka);
            pnlContent.Controls.Add(pnlCardSkin);
            pnlContent.Controls.Add(pnlWelcome);
            pnlContent.Controls.Add(pnlOverview);

            // Dock sırası: Fill en alta, Top ve Left üste
            Controls.Add(pnlContent);
            Controls.Add(pnlTopBar);
            Controls.Add(pnlSidebar);

            ((System.ComponentModel.ISupportInitialize)dgvOverview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void ConfigureNavButton(Button btn, int top, string text, bool active)
        {
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 10F, active ? FontStyle.Bold : FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(12, 0, 0, 0);
            btn.Location = new Point(16, top);
            btn.Size = new Size(192, 40);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = active ? ColorTranslator.FromHtml("#E87A90") : Color.Transparent;
            btn.ForeColor = active ? Color.White : ColorTranslator.FromHtml("#3A2E34");
            btn.Cursor = Cursors.Hand;
        }

        private void ConfigureMetricCard(Panel panel, int left, int top, string bgHex, string fgHex, string title, string value)
        {
            panel.BackColor = ColorTranslator.FromHtml(bgHex);
            panel.Location = new Point(left, top);
            panel.Size = new Size(216, 106);
            panel.BorderStyle = BorderStyle.FixedSingle;

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml(fgHex),
                Location = new Point(14, 14),
                AutoSize = true
            };

            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#2B2428"),
                Location = new Point(14, 52),
                AutoSize = true
            };

            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblValue);
        }
    }
}
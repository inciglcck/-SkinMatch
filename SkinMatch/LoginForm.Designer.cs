using System;
using System.Drawing;
using System.Windows.Forms;

namespace SkinMatch
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlLeft;
        private Panel pnlRight;
        private Label lblBadge;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblName;
        private TextBox txtFullName;
        private Label lblSkinType;
        private ComboBox cmbSkinType;
        private Panel pnlRoleStandard;
        private Panel pnlRoleExpert;
        private Label lblRoleStandard;
        private Label lblRoleExpert;
        private Button btnLogin;
        private Label lblBrandTitle;
        private Label lblBrandDesc;
        private Panel pnlFeature1;
        private Panel pnlFeature2;
        private Panel pnlFeature3;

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
            pnlLeft = new Panel();
            lblBadge = new Label();
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlRoleStandard = new Panel();
            lblRoleStandard = new Label();
            pnlRoleExpert = new Panel();
            lblRoleExpert = new Label();
            lblName = new Label();
            txtFullName = new TextBox();
            lblSkinType = new Label();
            cmbSkinType = new ComboBox();
            btnLogin = new Button();
            pnlRight = new Panel();
            lblBrandTitle = new Label();
            lblBrandDesc = new Label();
            pnlFeature1 = new Panel();
            pnlFeature2 = new Panel();
            pnlFeature3 = new Panel();
            pnlLeft.SuspendLayout();
            pnlRoleStandard.SuspendLayout();
            pnlRoleExpert.SuspendLayout();
            pnlRight.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.Controls.Add(lblBadge);
            pnlLeft.Controls.Add(lblTitle);
            pnlLeft.Controls.Add(lblSubtitle);
            pnlLeft.Controls.Add(pnlRoleStandard);
            pnlLeft.Controls.Add(pnlRoleExpert);
            pnlLeft.Controls.Add(lblName);
            pnlLeft.Controls.Add(txtFullName);
            pnlLeft.Controls.Add(lblSkinType);
            pnlLeft.Controls.Add(cmbSkinType);
            pnlLeft.Controls.Add(btnLogin);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(3, 4, 3, 4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(41, 48, 41, 48);
            pnlLeft.Size = new Size(594, 773);
            pnlLeft.TabIndex = 1;
            
            // 
            // lblBadge
            // 
            lblBadge.AutoSize = true;
            lblBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBadge.ForeColor = Color.FromArgb(200, 90, 114);
            lblBadge.Location = new Point(41, 37);
            lblBadge.Name = "lblBadge";
            lblBadge.Size = new Size(211, 20);
            lblBadge.TabIndex = 0;
            lblBadge.Text = "✨ BSM2035 • C# WinForms";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(43, 36, 40);
            lblTitle.Location = new Point(41, 75);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(438, 46);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "SkinMatch'e Hoş Geldiniz!";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(110, 98, 104);
            lblSubtitle.Location = new Point(43, 128);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(395, 21);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Cilt tipine göre rutin, içerik çakışma analizi ve SKA takibi";
            // 
            // pnlRoleStandard
            // 
            pnlRoleStandard.BackColor = Color.FromArgb(255, 243, 246);
            pnlRoleStandard.BorderStyle = BorderStyle.FixedSingle;
            pnlRoleStandard.Controls.Add(lblRoleStandard);
            pnlRoleStandard.Location = new Point(41, 184);
            pnlRoleStandard.Margin = new Padding(3, 4, 3, 4);
            pnlRoleStandard.Name = "pnlRoleStandard";
            pnlRoleStandard.Size = new Size(247, 143);
            pnlRoleStandard.TabIndex = 3;
            // 
            // lblRoleStandard
            // 
            lblRoleStandard.Dock = DockStyle.Fill;
            lblRoleStandard.Font = new Font("Segoe UI", 9F);
            lblRoleStandard.ForeColor = Color.FromArgb(58, 46, 52);
            lblRoleStandard.Location = new Point(0, 0);
            lblRoleStandard.Name = "lblRoleStandard";
            lblRoleStandard.Size = new Size(245, 141);
            lblRoleStandard.TabIndex = 0;
            lblRoleStandard.Text = "👤 Standart Kullanıcı\n\nRutin oluşturma, SKT\ntakibi ve çakışma analizi";
            lblRoleStandard.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlRoleExpert
            // 
            pnlRoleExpert.BackColor = Color.FromArgb(245, 242, 255);
            pnlRoleExpert.BorderStyle = BorderStyle.FixedSingle;
            pnlRoleExpert.Controls.Add(lblRoleExpert);
            pnlRoleExpert.Location = new Point(304, 184);
            pnlRoleExpert.Margin = new Padding(3, 4, 3, 4);
            pnlRoleExpert.Name = "pnlRoleExpert";
            pnlRoleExpert.Size = new Size(247, 143);
            pnlRoleExpert.TabIndex = 4;
            // 
            // lblRoleExpert
            // 
            lblRoleExpert.Dock = DockStyle.Fill;
            lblRoleExpert.Font = new Font("Segoe UI", 9F);
            lblRoleExpert.ForeColor = Color.FromArgb(51, 44, 77);
            lblRoleExpert.Location = new Point(0, 0);
            lblRoleExpert.Name = "lblRoleExpert";
            lblRoleExpert.Size = new Size(245, 141);
            lblRoleExpert.TabIndex = 0;
            lblRoleExpert.Text = "\U0001fa7a Uzman Editör\n\nKural ekleme, ürün\nonayı ve SKA raporu";
            lblRoleExpert.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(43, 36, 40);
            lblName.Location = new Point(41, 360);
            lblName.Name = "lblName";
            lblName.Size = new Size(82, 21);
            lblName.TabIndex = 5;
            lblName.Text = "Ad Soyad";
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 10.5F);
            txtFullName.Location = new Point(41, 395);
            txtFullName.Margin = new Padding(3, 4, 3, 4);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(509, 31);
            txtFullName.TabIndex = 6;
            txtFullName.Text = "İnci Gülçiçek";
            // 
            // lblSkinType
            // 
            lblSkinType.AutoSize = true;
            lblSkinType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSkinType.ForeColor = Color.FromArgb(43, 36, 40);
            lblSkinType.Location = new Point(41, 459);
            lblSkinType.Name = "lblSkinType";
            lblSkinType.Size = new Size(69, 21);
            lblSkinType.TabIndex = 7;
            lblSkinType.Text = "Cilt Tipi";
            // 
            // cmbSkinType
            // 
            cmbSkinType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSkinType.Font = new Font("Segoe UI", 10.5F);
            cmbSkinType.Items.AddRange(new object[] { "Karma", "Kuru", "Yağlı", "Hassas" });
            cmbSkinType.Location = new Point(41, 493);
            cmbSkinType.Margin = new Padding(3, 4, 3, 4);
            cmbSkinType.Name = "cmbSkinType";
            cmbSkinType.Size = new Size(509, 31);
            cmbSkinType.TabIndex = 8;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(232, 122, 144);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(41, 579);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(510, 64);
            btnLogin.TabIndex = 9;
            btnLogin.Text = "Sisteme Giriş Yap";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.FromArgb(246, 231, 236);
            pnlRight.Controls.Add(lblBrandTitle);
            pnlRight.Controls.Add(lblBrandDesc);
            pnlRight.Controls.Add(pnlFeature1);
            pnlRight.Controls.Add(pnlFeature2);
            pnlRight.Controls.Add(pnlFeature3);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(594, 0);
            pnlRight.Margin = new Padding(3, 4, 3, 4);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(503, 773);
            pnlRight.TabIndex = 0;
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.FromArgb(43, 36, 40);
            lblBrandTitle.Location = new Point(41, 83);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(268, 50);
            lblBrandTitle.TabIndex = 0;
            lblBrandTitle.Text = "\U0001f9f4 SkinMatch";
            // 
            // lblBrandDesc
            // 
            lblBrandDesc.AutoSize = true;
            lblBrandDesc.Font = new Font("Segoe UI", 10F);
            lblBrandDesc.ForeColor = Color.FromArgb(91, 76, 82);
            lblBrandDesc.Location = new Point(43, 149);
            lblBrandDesc.Name = "lblBrandDesc";
            lblBrandDesc.Size = new Size(331, 46);
            lblBrandDesc.TabIndex = 1;
            lblBrandDesc.Text = "Aktif madde çakışmalarını önceden yakala,\nürün israfını azalt ve güvenli rutin kur.";
            // 
            // pnlFeature1
            // 
            pnlFeature1.Location = new Point(0, 0);
            pnlFeature1.Margin = new Padding(3, 4, 3, 4);
            pnlFeature1.Name = "pnlFeature1";
            pnlFeature1.Size = new Size(229, 133);
            pnlFeature1.TabIndex = 2;
            // 
            // pnlFeature2
            // 
            pnlFeature2.Location = new Point(0, 0);
            pnlFeature2.Margin = new Padding(3, 4, 3, 4);
            pnlFeature2.Name = "pnlFeature2";
            pnlFeature2.Size = new Size(229, 133);
            pnlFeature2.TabIndex = 3;
            // 
            // pnlFeature3
            // 
            pnlFeature3.Location = new Point(0, 0);
            pnlFeature3.Margin = new Padding(3, 4, 3, 4);
            pnlFeature3.Name = "pnlFeature3";
            pnlFeature3.Size = new Size(229, 133);
            pnlFeature3.TabIndex = 4;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 247, 245);
            ClientSize = new Size(1097, 773);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SkinMatch — Giriş ve Yetki Seçimi";
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlRoleStandard.ResumeLayout(false);
            pnlRoleExpert.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            ResumeLayout(false);
        }

        private void ConfigureFeatureCard(Panel panel, int top, string title, string desc)
        {
            panel.BackColor = Color.White;
            panel.Location = new Point(36, top);
            panel.Size = new Size(366, 80);

            var lblT = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#2B2428"),
                Location = new Point(16, 14),
                AutoSize = true
            };

            var lblD = new Label
            {
                Text = desc,
                Font = new Font("Segoe UI", 9F),
                ForeColor = ColorTranslator.FromHtml("#6E6268"),
                Location = new Point(16, 42),
                AutoSize = true
            };

            panel.Controls.Add(lblT);
            panel.Controls.Add(lblD);
        }
    }
}
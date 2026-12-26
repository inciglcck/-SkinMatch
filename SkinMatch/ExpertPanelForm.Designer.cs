using System;
using System.Drawing;
using System.Windows.Forms;

namespace SkinMatch
{
    partial class ExpertPanelForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSub;
        private GroupBox grpRule;
        private Label lblIng1;
        private TextBox txtIng1;
        private Label lblIng2;
        private TextBox txtIng2;
        private Label lblRisk;
        private ComboBox cmbRisk;
        private Label lblDesc;
        private TextBox txtDesc;
        private Button btnSaveRule;
        private Panel pnlGridCard;
        private Label lblGridTitle;
        private Button btnApprove;
        private DataGridView dgvProducts;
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

            grpRule = new GroupBox();
            lblIng1 = new Label();
            txtIng1 = new TextBox();
            lblIng2 = new Label();
            txtIng2 = new TextBox();
            lblRisk = new Label();
            cmbRisk = new ComboBox();
            lblDesc = new Label();
            txtDesc = new TextBox();
            btnSaveRule = new Button();

            pnlGridCard = new Panel();
            lblGridTitle = new Label();
            btnApprove = new Button();
            dgvProducts = new DataGridView();

            btnBack = new Button();

            SuspendLayout();

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = ColorTranslator.FromHtml("#FAF7F5");
            ClientSize = new Size(1120, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SkinMatch — Uzman Editör Paneli & Ürün Dolabı";

            // Üst Başlık
            pnlHeader.BackColor = Color.White;
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 76;

            lblTitle.Text = "🩺 Uzman Editör Paneli & Ürün Dolabı";
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = ColorTranslator.FromHtml("#2B2428");
            lblTitle.Location = new Point(24, 14);
            lblTitle.AutoSize = true;

            lblSub.Text = "Yeni içerik çakışma kuralı tanımla, bekleyen ürünleri onayla (Yönetici Yetkisi)";
            lblSub.Font = new Font("Segoe UI", 9.5F);
            lblSub.ForeColor = ColorTranslator.FromHtml("#6E6268");
            lblSub.Location = new Point(26, 46);
            lblSub.AutoSize = true;

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSub);

            // Kural Ekleme Kutusu
            grpRule.Text = "Yeni İçerik Çakışma Kuralı Ekle";
            grpRule.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpRule.ForeColor = ColorTranslator.FromHtml("#2B2428");
            grpRule.BackColor = Color.White;
            grpRule.Location = new Point(24, 96);
            grpRule.Size = new Size(1070, 178);

            lblIng1.Text = "Madde 1:";
            lblIng1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblIng1.Location = new Point(20, 34);
            lblIng1.AutoSize = true;

            txtIng1.Font = new Font("Segoe UI", 10F);
            txtIng1.Location = new Point(20, 56);
            txtIng1.Size = new Size(280, 30);
            txtIng1.Text = "Retinol";

            lblIng2.Text = "Madde 2:";
            lblIng2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblIng2.Location = new Point(324, 34);
            lblIng2.AutoSize = true;

            txtIng2.Font = new Font("Segoe UI", 10F);
            txtIng2.Location = new Point(324, 56);
            txtIng2.Size = new Size(280, 30);
            txtIng2.Text = "AHA/BHA";

            lblRisk.Text = "Risk Seviyesi:";
            lblRisk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRisk.Location = new Point(628, 34);
            lblRisk.AutoSize = true;

            cmbRisk.Font = new Font("Segoe UI", 10F);
            cmbRisk.Location = new Point(628, 56);
            cmbRisk.Size = new Size(240, 30);
            cmbRisk.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRisk.Items.AddRange(new object[] { "Yüksek (Kırmızı)", "Orta (Sarı)", "Düşük (Yeşil)" });
            cmbRisk.SelectedIndex = 0;

            lblDesc.Text = "Açıklama:";
            lblDesc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDesc.Location = new Point(20, 102);
            lblDesc.AutoSize = true;

            txtDesc.Font = new Font("Segoe UI", 9.5F);
            txtDesc.Location = new Point(20, 126);
            txtDesc.Size = new Size(848, 30);
            txtDesc.Text = "Hücre yenilenmesini aşırı hızlandırarak bariyeri tahriş eder.";

            btnSaveRule.Text = "Kuralı Kaydet";
            btnSaveRule.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSaveRule.BackColor = ColorTranslator.FromHtml("#7C69EF");
            btnSaveRule.ForeColor = Color.White;
            btnSaveRule.FlatStyle = FlatStyle.Flat;
            btnSaveRule.FlatAppearance.BorderSize = 0;
            btnSaveRule.Location = new Point(886, 124);
            btnSaveRule.Size = new Size(162, 34);
            btnSaveRule.Cursor = Cursors.Hand;

            grpRule.Controls.Add(lblIng1);
            grpRule.Controls.Add(txtIng1);
            grpRule.Controls.Add(lblIng2);
            grpRule.Controls.Add(txtIng2);
            grpRule.Controls.Add(lblRisk);
            grpRule.Controls.Add(cmbRisk);
            grpRule.Controls.Add(lblDesc);
            grpRule.Controls.Add(txtDesc);
            grpRule.Controls.Add(btnSaveRule);

            // Ürün Dolabı & Onay Paneli
            pnlGridCard.BackColor = Color.White;
            pnlGridCard.Location = new Point(24, 294);
            pnlGridCard.Size = new Size(1070, 314);
            pnlGridCard.BorderStyle = BorderStyle.FixedSingle;

            lblGridTitle.Text = "Ürün Dolabı (DataGridView)";
            lblGridTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGridTitle.ForeColor = ColorTranslator.FromHtml("#2B2428");
            lblGridTitle.Location = new Point(18, 16);
            lblGridTitle.AutoSize = true;

            btnApprove.Text = "Seçilen Ürünü Onayla";
            btnApprove.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnApprove.BackColor = ColorTranslator.FromHtml("#FFF0F4");
            btnApprove.ForeColor = ColorTranslator.FromHtml("#B84A64");
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#E87A90");
            btnApprove.Location = new Point(868, 12);
            btnApprove.Size = new Size(182, 34);
            btnApprove.Cursor = Cursors.Hand;

            dgvProducts.Location = new Point(18, 58);
            dgvProducts.Size = new Size(1032, 238);
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            pnlGridCard.Controls.Add(lblGridTitle);
            pnlGridCard.Controls.Add(btnApprove);
            pnlGridCard.Controls.Add(dgvProducts);

            // Alt Geri Butonu
            btnBack.Text = "← Ana Panele Dön";
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.BackColor = Color.White;
            btnBack.ForeColor = ColorTranslator.FromHtml("#3A2E34");
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Location = new Point(24, 622); 
            btnBack.Size = new Size(180, 42);
            btnBack.Cursor = Cursors.Hand;

            Controls.Add(btnBack);
            Controls.Add(pnlGridCard);
            Controls.Add(grpRule);
            Controls.Add(pnlHeader);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
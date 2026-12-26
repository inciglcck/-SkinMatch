using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SkinMatch.Services;

namespace SkinMatch
{
    public class ExpertAuditForm : Form
    {
        private readonly DataGridView _gridAudit = new();
        private readonly TextBox _txtTitle = new();
        private readonly RichTextBox _txtBody = new();
        private readonly ListBox _lstGuides = new();

        public ExpertAuditForm()
        {
            SkinMatchTheme.StyleForm(this, "SkinMatch — Uzman İşlem Geçmişi & Bilgilendirme Yazıları");
            ClientSize = new Size(1160, 720);
            DoubleBuffered = true;

            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = SkinMatchTheme.SageSidebar
            };
            Controls.Add(sidebar);

            sidebar.Controls.Add(new Label
            {
                Text = "✦ SkinMatch",
                Location = new Point(12, 24),
                Size = new Size(196, 36),
                Font = new Font("Georgia", 16f),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            });

            var btnClose = SkinMatchTheme.CreatePillButton("← Kapat", Color.White, SkinMatchTheme.InkDark, 9f);
            btnClose.Location = new Point(16, 650);
            btnClose.Size = new Size(188, 46);
            btnClose.Click += (_, _) => Close();
            sidebar.Controls.Add(btnClose);

            var content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SkinMatchTheme.BgSoft,
                Padding = new Padding(18)
            };
            Controls.Add(content);

            content.Controls.Add(new Label
            {
                Text = "🩺  Uzman İşlem Geçmişi",
                Location = new Point(18, 14),
                Size = new Size(400, 28),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            });

            _gridAudit.Location = new Point(18, 48);
            _gridAudit.Size = new Size(890, 260);
            _gridAudit.BackgroundColor = Color.White;
            _gridAudit.BorderStyle = BorderStyle.None;
            _gridAudit.ReadOnly = true;
            _gridAudit.AllowUserToAddRows = false;
            _gridAudit.RowHeadersVisible = false;
            _gridAudit.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridAudit.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            content.Controls.Add(_gridAudit);

            content.Controls.Add(new Label
            {
                Text = "✎  Bilgilendirme Yazısı Yayımla",
                Location = new Point(18, 326),
                Size = new Size(420, 28),
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            });

            _txtTitle.Location = new Point(18, 360);
            _txtTitle.Size = new Size(520, 32);
            _txtTitle.PlaceholderText = "Başlık (örn. Retinoid + Bariyer Kremi Kullanım Notu)";
            content.Controls.Add(_txtTitle);

            content.Controls.Add(new Label
            {
                Text = "Kısa bilgilendirme metni:",
                Location = new Point(18, 398),
                Size = new Size(260, 20),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            });

            _txtBody.Location = new Point(18, 420);
            _txtBody.Size = new Size(520, 150);
            _txtBody.BackColor = Color.White;
            _txtBody.ForeColor = SkinMatchTheme.InkDark;
            _txtBody.Font = new Font("Segoe UI", 9.6f);
            content.Controls.Add(_txtBody);

            var btnPublish = SkinMatchTheme.CreatePillButton("✓ Yayımla", SkinMatchTheme.SageSidebar, Color.White, 9.5f);
            btnPublish.Location = new Point(18, 582);
            btnPublish.Size = new Size(160, 40);
            btnPublish.Click += (_, _) => Publish();
            content.Controls.Add(btnPublish);

            _lstGuides.Location = new Point(556, 360);
            _lstGuides.Size = new Size(352, 262);
            _lstGuides.BackColor = Color.White;
            _lstGuides.Font = new Font("Segoe UI", 9.4f);
            content.Controls.Add(_lstGuides);

            RefreshLists();
        }

        private void Publish()
        {
            if (string.IsNullOrWhiteSpace(_txtTitle.Text) || string.IsNullOrWhiteSpace(_txtBody.Text))
            {
                MessageBox.Show("Başlık ve metin alanlarını doldur.", "SkinMatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ExpertAuditService.PublishGuide(_txtTitle.Text, _txtBody.Text);
            _txtTitle.Clear();
            _txtBody.Clear();
            RefreshLists();
            MessageBox.Show("Bilgilendirme yazısı yayımlandı ve işlem geçmişine eklendi.", "SkinMatch", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshLists()
        {
            var audit = ExpertAuditService.LoadAudit();
            _gridAudit.DataSource = null;
            _gridAudit.DataSource = audit.Select(a => new
            {
                Islem = a.Action,
                Aciklama = a.Description,
                Yetkili = a.Editor,
                Tarih = a.Timestamp.ToString("dd.MM.yyyy HH:mm")
            }).ToList();

            var guides = ExpertAuditService.LoadGuides();
            _lstGuides.Items.Clear();
            foreach (var g in guides)
                _lstGuides.Items.Add($"• {g.Title} ({g.PublishedAt:dd.MM.yyyy})");
        }
    }
}
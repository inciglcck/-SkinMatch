using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SkinMatch.Models;
using SkinMatch.Services;

namespace SkinMatch
{
    public partial class LoginForm : Form
    {
        private TextBox _txtUsername = null!;
        private TextBox _txtPassword = null!;
        private TextBox _txtFullName = null!;
        private ComboBox _cmbSkinType = null!;
        private Panel _cardStandard = null!;
        private Panel _cardExpert = null!;
        private Button _btnTabLogin = null!;
        private Button _btnTabRegister = null!;
        private Button _btnSubmit = null!;
        private Label _lblFullName = null!;
        private Label _lblSkinType = null!;
        private Label _lblHint = null!;

        private bool _isRegisterMode;
        private UserRole _selectedRole = UserRole.StandartKullanici;

        public LoginForm()
        {
            InitializeComponent();
            AppDataStore.LoadUsers();
            BuildLoginUi();
            SetMode(false);
        }

        private void BuildLoginUi()
        {
            Controls.Clear();
            Text = "SkinMatch — Giriş ve Üyelik";
            ClientSize = new Size(1240, 760);
            MinimumSize = new Size(1020, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            DoubleBuffered = true;

            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
            Controls.Add(split);

            // Sol Form Alanı
            var leftPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(253, 249, 251)
            };
            leftPanel.Paint += LeftPanel_Paint;
            split.Controls.Add(leftPanel, 0, 0);

            var lblBadge = new Label
            {
                Text = "✨ Kişisel Cilt Bakım & Rutin Asistanı ♡",
                Location = new Point(48, 26),
                Size = new Size(460, 26),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(182, 108, 128),
                BackColor = Color.Transparent
            };

            var lblTitle = new Label
            {
                Text = "SkinMatch'e Hoş Geldiniz! 🌷",
                Location = new Point(46, 56),
                Size = new Size(570, 48),
                Font = new Font("Segoe UI", 24f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };

            // Giriş / Üye Ol Sekmeleri
            _btnTabLogin = SkinMatchTheme.CreatePillButton("Giriş Yap", Color.FromArgb(228, 132, 154), Color.White, 10f);
            _btnTabLogin.Location = new Point(48, 114);
            _btnTabLogin.Size = new Size(165, 38);
            _btnTabLogin.Click += (_, _) => SetMode(false);

            _btnTabRegister = SkinMatchTheme.CreatePillButton("Üye Ol", SkinMatchTheme.CardRose, SkinMatchTheme.InkDark, 10f);
            _btnTabRegister.Location = new Point(223, 114);
            _btnTabRegister.Size = new Size(165, 38);
            _btnTabRegister.Click += (_, _) => SetMode(true);

            // Rol Kartları
            _cardStandard = CreateRoleCard(
                "🌸 Standart Kullanıcı",
                "Rutin oluşturma, SKT\ntakibi ve çakışma analizi ♡",
                SkinMatchTheme.CardRose,
                UserRole.StandartKullanici);
            _cardStandard.Location = new Point(48, 166);
            _cardStandard.Size = new Size(272, 126);

            _cardExpert = CreateRoleCard(
                "🩺 Uzman Editör",
                "Kural ekleme, ürün\nonayı ve SKA raporu ✨",
                SkinMatchTheme.CardLavender,
                UserRole.UzmanEditor);
            _cardExpert.Location = new Point(340, 166);
            _cardExpert.Size = new Size(272, 126);

            var lblUsername = new Label
            {
                Text = "✿ Kullanıcı Adı",
                Location = new Point(48, 308),
                Size = new Size(220, 22),
                Font = new Font("Segoe UI", 9.8f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };
            _txtUsername = new TextBox
            {
                Text = "inci",
                Location = new Point(48, 332),
                Size = new Size(564, 34),
                Font = new Font("Segoe UI", 10.2f),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = SkinMatchTheme.InkDark
            };

            var lblPassword = new Label
            {
                Text = "🔒 Şifre",
                Location = new Point(48, 376),
                Size = new Size(220, 22),
                Font = new Font("Segoe UI", 9.8f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };
            _txtPassword = new TextBox
            {
                Text = "1234",
                UseSystemPasswordChar = true,
                Location = new Point(48, 400),
                Size = new Size(564, 34),
                Font = new Font("Segoe UI", 10.2f),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = SkinMatchTheme.InkDark
            };

            _lblFullName = new Label
            {
                Text = "🎀 Ad Soyad",
                Location = new Point(48, 444),
                Size = new Size(220, 22),
                Font = new Font("Segoe UI", 9.8f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };
            _txtFullName = new TextBox
            {
                Text = "İnci Gülçiçek",
                Location = new Point(48, 468),
                Size = new Size(272, 34),
                Font = new Font("Segoe UI", 10.2f),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = SkinMatchTheme.InkDark
            };

            _lblSkinType = new Label
            {
                Text = "🫧 Cilt Tipi",
                Location = new Point(340, 444),
                Size = new Size(220, 22),
                Font = new Font("Segoe UI", 9.8f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };
            _cmbSkinType = new ComboBox
            {
                Location = new Point(340, 468),
                Size = new Size(272, 34),
                Font = new Font("Segoe UI", 10.2f),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                ForeColor = SkinMatchTheme.InkDark
            };
            _cmbSkinType.Items.AddRange(new object[] { "Karma", "Kuru", "Yağlı", "Hassas" });
            _cmbSkinType.SelectedIndex = 1;

            _btnSubmit = SkinMatchTheme.CreatePillButton(
                "Sisteme Giriş Yap  💕",
                Color.FromArgb(228, 132, 154),
                Color.White,
                11f);
            _btnSubmit.Location = new Point(48, 524);
            _btnSubmit.Size = new Size(564, 52);
            _btnSubmit.Click += (_, _) => SubmitAuth();

            _lblHint = new Label
            {
                Text = "Demo hesaplar → Kullanıcı: inci / 1234  •  Uzman: uzman / 1234",
                Location = new Point(48, 588),
                Size = new Size(564, 24),
                Font = new Font("Segoe UI", 9f, FontStyle.Italic),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            leftPanel.Controls.AddRange(new Control[]
            {
                lblBadge, lblTitle,
                _btnTabLogin, _btnTabRegister,
                _cardStandard, _cardExpert,
                lblUsername, _txtUsername,
                lblPassword, _txtPassword,
                _lblFullName, _txtFullName,
                _lblSkinType, _cmbSkinType,
                _btnSubmit, _lblHint
            });

            // Sağ Pastel Tanıtım Alanı
            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 232, 242)
            };
            rightPanel.Paint += RightPanel_Paint;
            split.Controls.Add(rightPanel, 1, 0);

            var lblBrand = new Label
            {
                Text = "🪷 SkinMatch",
                Location = new Point(46, 108),
                Size = new Size(400, 56),
                Font = new Font("Georgia", 28f),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };

            var lblDesc = new Label
            {
                Text = "Aktif madde çakışmalarını önceden yakala,\nürün israfını azalt ve güvenli rutin kur. 🌿💕",
                Location = new Point(50, 174),
                Size = new Size(430, 56),
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            };

            AddFeaturePill(rightPanel, 46, 264, SkinMatchTheme.CardRose, "🌿  SKA-3 & SKA-12 Uyumlu");
            AddFeaturePill(rightPanel, 46, 326, SkinMatchTheme.CardLavender, "🌸  Retinol • AHA/BHA Kalkanı");
            AddFeaturePill(rightPanel, 46, 388, SkinMatchTheme.CardPeach, "🎀  50 Ürünlük Akıllı Katalog");
            AddFeaturePill(rightPanel, 46, 450, SkinMatchTheme.CardSage, "🫧  Şifreli Profil & SKT Takibi");

            var lblRightQuote = new Label
            {
                Text = "Healthy Skin\nHappy You ♡",
                Location = new Point(46, 536),
                Size = new Size(340, 66),
                Font = new Font("Segoe UI", 16f, FontStyle.Italic),
                ForeColor = Color.FromArgb(148, 88, 108),
                BackColor = Color.Transparent
            };

            rightPanel.Controls.AddRange(new Control[] { lblBrand, lblDesc, lblRightQuote });
            UpdateRoleSelection();
        }

        private void SetMode(bool registerMode)
        {
            _isRegisterMode = registerMode;

            _btnTabLogin.BackColor = !registerMode ? Color.FromArgb(228, 132, 154) : SkinMatchTheme.CardRose;
            _btnTabLogin.ForeColor = !registerMode ? Color.White : SkinMatchTheme.InkDark;

            _btnTabRegister.BackColor = registerMode ? Color.FromArgb(228, 132, 154) : SkinMatchTheme.CardRose;
            _btnTabRegister.ForeColor = registerMode ? Color.White : SkinMatchTheme.InkDark;

            _lblFullName.Visible = registerMode;
            _txtFullName.Visible = registerMode;
            _lblSkinType.Visible = registerMode;
            _cmbSkinType.Visible = registerMode;

            _btnSubmit.Text = registerMode ? "Üye Ol ve Başla  ✨" : "Sisteme Giriş Yap  💕";
            _lblHint.Text = registerMode
                ? "Yeni hesap oluştur (şifre SHA-256 ile hash'lenir) • En az 4 karakter şifre"
                : "Demo hesaplar → Kullanıcı: inci / 1234  •  Uzman: uzman / 1234";
        }

        private Panel CreateRoleCard(string title, string desc, Color bg, UserRole role)
        {
            var card = new Panel { BackColor = Color.Transparent, Cursor = Cursors.Hand };
            card.Paint += (s, e) =>
            {
                var p = (Panel)s!;
                bool selected = _selectedRole == role;
                SkinMatchTheme.DrawRoundedCard(
                    e.Graphics, p.ClientRectangle, 16, bg,
                    selected ? Color.FromArgb(198, 118, 138) : SkinMatchTheme.BorderSoft);

                if (selected)
                {
                    using var pen = new Pen(Color.FromArgb(198, 118, 138), 2.2f);
                    e.Graphics.DrawRectangle(pen, new Rectangle(1, 1, p.Width - 3, p.Height - 3));
                }
            };

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(12, 14),
                Size = new Size(248, 26),
                Font = new Font("Segoe UI", 10.2f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblDesc = new Label
            {
                Text = desc,
                Location = new Point(12, 44),
                Size = new Size(248, 48),
                Font = new Font("Segoe UI", 8.9f),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblChip = new Label
            {
                Text = role == UserRole.StandartKullanici ? "♡ Standart" : "✦ Uzman",
                Location = new Point(84, 96),
                Size = new Size(104, 22),
                Font = new Font("Segoe UI", 8.1f, FontStyle.Bold),
                ForeColor = Color.FromArgb(146, 78, 102),
                BackColor = Color.FromArgb(180, 255, 255, 255),
                TextAlign = ContentAlignment.MiddleCenter
            };

            void SelectRole(object? _, EventArgs __)
            {
                _selectedRole = role;
                UpdateRoleSelection();
            }

            card.Click += SelectRole;
            lblTitle.Click += SelectRole;
            lblDesc.Click += SelectRole;
            lblChip.Click += SelectRole;

            card.Controls.AddRange(new Control[] { lblTitle, lblDesc, lblChip });
            return card;
        }

        private void UpdateRoleSelection()
        {
            _cardStandard.Invalidate();
            _cardExpert.Invalidate();
        }

        private static void AddFeaturePill(Panel parent, int x, int y, Color bg, string text)
        {
            var pill = new Panel { Location = new Point(x, y), Size = new Size(348, 46), BackColor = Color.Transparent };
            pill.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 12, bg, SkinMatchTheme.BorderSoft);

            pill.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(16, 10),
                Size = new Size(316, 26),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(146, 78, 102),
                BackColor = Color.Transparent
            });
            parent.Controls.Add(pill);
        }

        private static void LeftPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel p) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var decoBrush = new SolidBrush(Color.FromArgb(115, 248, 214, 224));
            g.FillEllipse(decoBrush, p.Width - 130, -40, 170, 170);
        }

        private static void RightPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel p) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var grad = new LinearGradientBrush(
                p.ClientRectangle, Color.FromArgb(252, 236, 240), Color.FromArgb(234, 224, 244), 120f);
            g.FillRectangle(grad, p.ClientRectangle);

            using var softRose = new SolidBrush(Color.FromArgb(95, 244, 198, 210));
            using var softSage = new SolidBrush(Color.FromArgb(85, 198, 216, 202));
            g.FillEllipse(softRose, -70, -60, 260, 260);
            g.FillEllipse(softSage, p.Width - 180, p.Height - 190, 280, 280);

            using var ringPen = new Pen(Color.FromArgb(115, 255, 255, 255), 2f);
            g.DrawEllipse(ringPen, p.Width - 210, 36, 180, 180);
            g.DrawEllipse(ringPen, 32, p.Height - 230, 190, 190);
        }

        private void SubmitAuth()
        {
            AccountRecord? account;

            if (_isRegisterMode)
            {
                SkinType skinType = _cmbSkinType.SelectedItem?.ToString() switch
                {
                    "Kuru" => SkinType.Kuru,
                    "Yağlı" => SkinType.Yagli,
                    "Hassas" => SkinType.Hassas,
                    _ => SkinType.Karma
                };

                var (ok, message, created) = AppDataStore.Register(
                    _txtUsername.Text, _txtFullName.Text, _txtPassword.Text, _selectedRole, skinType);

                if (!ok || created == null)
                {
                    MessageBox.Show(message, "SkinMatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                account = created;
            }
            else
            {
                account = AppDataStore.Authenticate(_txtUsername.Text, _txtPassword.Text);
                if (account == null)
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            User user = account.Role == UserRole.UzmanEditor
                ? new ExpertEditor { FullName = account.FullName }
                : new StandardUser { FullName = account.FullName };

            Hide();
            using var dashboard = new MainDashboardForm(user, account.SkinType);
            dashboard.ShowDialog();
            _txtPassword.Clear();
            Show();
        }
    }
}
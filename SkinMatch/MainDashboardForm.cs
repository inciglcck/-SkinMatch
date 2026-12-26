using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using SkinMatch.Models;
using SkinMatch.Services;

namespace SkinMatch
{
    public partial class MainDashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly SkinType _skinType;
        private readonly string _username;
        private readonly List<ConflictRule> _rules;
        private readonly List<Product> _products;

        private Panel _sidebar = null!;
        private Panel _content = null!;
        private Panel _topBar = null!;
        private Panel _heroCard = null!;
        private Panel _metricsRow = null!;
        private Panel _routinesRow = null!;
        private Panel _bottomRow = null!;
        private Panel _productsCard = null!;
        private Panel _chartCard = null!;
        private Panel _quoteCard = null!;

        private Label _lblTopGreeting = null!;
        private Label _lblBell = null!;
        private Label _lblUserName = null!;
        private Label _lblUserRole = null!;
        private Label _lblHeroTitle = null!;
        private Label _lblHeroSub = null!;
        private Label _lblHeroQuote = null!;
        private Label _lblScore = null!;
        private Label _lblExpiring = null!;
        private Label _lblEcoScore = null!;
        private Label _lblSkinType = null!;
        private Button _btnAllProducts = null!;
        private DataGridView _grid = null!;

        public MainDashboardForm()
            : this(new ExpertEditor { FullName = "İnci Gülçiçek" }, SkinType.Karma, "inci")
        {
        }

        public MainDashboardForm(User currentUser, SkinType skinType, string username = "inci")
        {
            InitializeComponent();
            _currentUser = currentUser ?? new ExpertEditor { FullName = "İnci Gülçiçek" };
            _skinType = skinType;
            _username = string.IsNullOrWhiteSpace(username) ? "inci" : username.Trim().ToLowerInvariant();
            _rules = ConflictAnalyzer.GetDefaultRules() ?? new List<ConflictRule>();
            _products = AppDataStore.LoadCabinet(_username) ?? new List<Product>();

            BuildLayout();
            LayoutSections();
            RefreshData();
        }

        private void BuildLayout()
        {
            Controls.Clear();
            SkinMatchTheme.StyleForm(this, "SkinMatch — Ana Sayfa");
            ClientSize = new Size(1380, 820);
            DoubleBuffered = true;

            _content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SkinMatchTheme.BgSoft,
                AutoScroll = true
            };
            Controls.Add(_content);

            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 236,
                BackColor = SkinMatchTheme.SageSidebar
            };
            _sidebar.Paint += Sidebar_Paint;
            Controls.Add(_sidebar);

            _sidebar.SendToBack();
            _content.BringToFront();

            var lblLogo = new Label
            {
                Text = "✦ SkinMatch",
                Location = new Point(14, 24),
                Size = new Size(208, 38),
                Font = new Font("Georgia", 18f, FontStyle.Regular),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblTag = new Label
            {
                Text = "Cildin için en doğru eşleşme ♡",
                Location = new Point(10, 64),
                Size = new Size(216, 22),
                Font = new Font("Segoe UI", 8.6f, FontStyle.Italic),
                ForeColor = Color.FromArgb(245, 248, 245),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _sidebar.Controls.AddRange(new Control[] { lblLogo, lblTag });

            int menuY = 112;
            AddSidebarButton("⌂   Ana Sayfa", ref menuY, true, RefreshData);
            AddSidebarButton("◫   Bakım Rutinim", ref menuY, false, () => OpenRoutineCenter("routine"));
            AddSidebarButton("◈   Ürün Dolabım", ref menuY, false, () => OpenRoutineCenter("cabinet"));
            AddSidebarButton("△   İçerik Kontrolü", ref menuY, false, () => OpenRoutineCenter("conflicts"));
            AddSidebarButton("🫧   Cilt Günlüğü", ref menuY, false, OpenSkinDiary);
            AddSidebarButton("♡   Favori & Bildirim", ref menuY, false, OpenWishlistAndAlerts);
            AddSidebarButton("📊   İstatistikler", ref menuY, false, OpenStatsDashboard);
            AddSidebarButton("✚   Uzman Paneli", ref menuY, false, OpenExpertPanel);
            AddSidebarButton("❀   Sürdürülebilirlik", ref menuY, false, ShowSkaReport);

            var btnLogout = SkinMatchTheme.CreatePillButton("↪   Oturumu Kapat", Color.FromArgb(248, 241, 243), SkinMatchTheme.InkDark, 9.5f);
            btnLogout.Location = new Point(16, 742);
            btnLogout.Size = new Size(204, 46);
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.Padding = new Padding(12, 0, 0, 0);
            btnLogout.Click += (_, _) => Close();
            _sidebar.Controls.Add(btnLogout);

            _topBar = new Panel { BackColor = Color.Transparent };
            _topBar.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 14, Color.White, SkinMatchTheme.BorderSoft);

            _lblTopGreeting = new Label
            {
                Text = "✦ SkinMatch'e hoş geldin! ♡",
                Location = new Point(18, 11),
                Size = new Size(340, 30),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };
            _lblBell = new Label
            {
                Text = "🔔 0",
                Size = new Size(64, 30),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = SkinMatchTheme.CardRose,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _lblBell.Cursor = Cursors.Hand;
            _lblBell.Click += (_, _) => OpenWishlistAndAlerts();
            _lblUserName = new Label
            {
                Size = new Size(180, 20),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };
            _lblUserRole = new Label
            {
                Size = new Size(180, 18),
                Font = new Font("Segoe UI", 8.2f),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };
            _topBar.Controls.AddRange(new Control[] { _lblTopGreeting, _lblBell, _lblUserName, _lblUserRole });
            _content.Controls.Add(_topBar);

            _heroCard = new Panel { BackColor = Color.Transparent };
            _heroCard.Paint += Hero_Paint;

            _lblHeroTitle = new Label
            {
                Location = new Point(168, 18),
                Size = new Size(480, 46),
                Font = new Font("Georgia", 24f, FontStyle.Regular),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };
            _lblHeroSub = new Label
            {
                Text = "Cilt bakım yolculuğuna hoş geldin. Bugün kendine biraz zaman ayırmayı unutma. ♡",
                Location = new Point(170, 70),
                Size = new Size(560, 34),
                Font = new Font("Segoe UI", 9.8f),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            };
            _lblHeroQuote = new Label
            {
                Text = "Healthy Skin\nHappy You ♡",
                Size = new Size(195, 62),
                Font = new Font("Segoe UI", 14f, FontStyle.Italic),
                ForeColor = Color.FromArgb(148, 88, 108),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };
            _heroCard.Controls.AddRange(new Control[] { _lblHeroTitle, _lblHeroSub, _lblHeroQuote });
            _content.Controls.Add(_heroCard);

            _metricsRow = new Panel { BackColor = Color.Transparent };
            AddMetricCard(_metricsRow, SkinMatchTheme.CardRose, "★  Rutin Güven Skoru", out _lblScore, "↑ +2", true);
            AddMetricCard(_metricsRow, SkinMatchTheme.CardSage, "◷  Yaklaşan Son Kullanma", out _lblExpiring, "30 gün", false);
            AddMetricCard(_metricsRow, SkinMatchTheme.CardLavender, "❀  Sürdürülebilirlik", out _lblEcoScore, "SKA-12", false);
            AddMetricCard(_metricsRow, SkinMatchTheme.CardPeach, "✦  Cilt Tipim", out _lblSkinType, "Profil", false);
            _content.Controls.Add(_metricsRow);

            _routinesRow = new Panel { BackColor = Color.Transparent };
            AddRoutineCard(_routinesRow, "☀  Sabah Bakım Rutini", "Bugünün Rutini ✓", SkinMatchTheme.CardSage,
                new[] { "Cildi nazikçe temizle", "Nemlendirici uygula", "Güneş koruyucu kullan" }, "✿");
            AddRoutineCard(_routinesRow, "☾  Akşam Bakım Rutini", "Gece Koruması", SkinMatchTheme.CardPeach,
                new[] { "Günlük kalıntıları temizle", "Uygun bakım ürününü uygula", "Nemlendirici ile tamamla" }, "♡");
            AddReminderCard(_routinesRow);
            _content.Controls.Add(_routinesRow);

            _bottomRow = new Panel { BackColor = Color.Transparent };

            _productsCard = new Panel { BackColor = Color.Transparent };
            _productsCard.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 18, Color.White, SkinMatchTheme.BorderSoft);

            var lblProdTitle = new Label
            {
                Text = "◈  Bakım Ürünlerim",
                Location = new Point(16, 12),
                Size = new Size(220, 28),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };
            _btnAllProducts = SkinMatchTheme.CreatePillButton("Tüm Ürünler →", SkinMatchTheme.CardRose, SkinMatchTheme.InkDark, 8.5f);
            _btnAllProducts.Size = new Size(124, 28);
            _btnAllProducts.Click += (_, _) => OpenRoutineCenter("cabinet");

            _grid = new DataGridView
            {
                Location = new Point(14, 48),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(244, 236, 238),
                RowTemplate = { Height = 30 }
            };
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 243, 245);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = SkinMatchTheme.InkMuted;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.8f, FontStyle.Bold);
            _grid.DefaultCellStyle.BackColor = Color.White;
            _grid.DefaultCellStyle.ForeColor = SkinMatchTheme.InkDark;
            _grid.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            _grid.DefaultCellStyle.SelectionBackColor = SkinMatchTheme.CardRose;
            _grid.DefaultCellStyle.SelectionForeColor = SkinMatchTheme.InkDark;

            _productsCard.Controls.AddRange(new Control[] { lblProdTitle, _btnAllProducts, _grid });

            _chartCard = new Panel { BackColor = Color.Transparent };
            _chartCard.Paint += Chart_Paint;

            _quoteCard = new Panel { BackColor = Color.Transparent };
            _quoteCard.Paint += (s, e) =>
            {
                var p = (Panel)s!;
                SkinMatchTheme.DrawRoundedCard(e.Graphics, p.ClientRectangle, 18, SkinMatchTheme.CardRose, SkinMatchTheme.BorderSoft);
                using var f = new Font("Segoe UI", 12f, FontStyle.Italic);
                using var b = new SolidBrush(Color.FromArgb(118, 66, 84));
                e.Graphics.DrawString("♡  ♡\nKendin için\nen iyisini seç ♡", f, b,
                    new RectangleF(10, 44, p.Width - 20, p.Height - 60),
                    new StringFormat { Alignment = StringAlignment.Center });
            };

            _bottomRow.Controls.AddRange(new Control[] { _productsCard, _chartCard, _quoteCard });
            _content.Controls.Add(_bottomRow);

            Resize += (_, _) => LayoutSections();
        }

        private void LayoutSections()
        {
            if (_content == null) return;

            int pad = 18;
            int w = Math.Max(840, _content.ClientSize.Width - pad * 2);
            int y = 12;

            _topBar.Bounds = new Rectangle(pad, y, w, 52);
            _lblUserName.Location = new Point(w - 196, 7);
            _lblUserRole.Location = new Point(w - 196, 28);
            _lblBell.Location = new Point(w - 274, 11);
            y += 64;

            _heroCard.Bounds = new Rectangle(pad, y, w, 130);
            _lblHeroQuote.Location = new Point(w - 335, 32);
            _lblHeroSub.Width = Math.Max(260, w - 535);
            y += 144;

            int gap = 14;
            int cardW = (w - gap * 3) / 4;
            _metricsRow.Bounds = new Rectangle(pad, y, w, 126);
            for (int i = 0; i < _metricsRow.Controls.Count; i++)
            {
                var card = _metricsRow.Controls[i];
                card.Bounds = new Rectangle(i * (cardW + gap), 0, cardW, 126);
                foreach (Control c in card.Controls)
                {
                    if (c.Text is "↑ +2" or "30 gün" or "SKA-12" or "Profil")
                        c.Location = new Point(cardW - 104, 88);
                }
            }
            y += 140;

            int remW = Math.Max(245, (int)(w * 0.25));
            int rutW = (w - remW - gap * 2) / 2;
            _routinesRow.Bounds = new Rectangle(pad, y, w, 192);
            _routinesRow.Controls[0].Bounds = new Rectangle(0, 0, rutW, 192);
            _routinesRow.Controls[1].Bounds = new Rectangle(rutW + gap, 0, rutW, 192);
            _routinesRow.Controls[2].Bounds = new Rectangle((rutW + gap) * 2, 0, remW, 192);

            for (int i = 0; i < 2; i++)
            {
                var rutCard = _routinesRow.Controls[i];
                int badgeW = 128;
                int badgeX = rutW - badgeW - 16;

                foreach (Control c in rutCard.Controls)
                {
                    if (c is Label lbl && (lbl.Text.Contains("Rutini") || lbl.Text.Contains("Koruması")))
                        lbl.Bounds = new Rectangle(badgeX, 18, badgeW, 25);
                    else if (c is Label title && (title.Text.Contains("Sabah") || title.Text.Contains("Akşam")))
                        title.Bounds = new Rectangle(16, 16, Math.Max(120, badgeX - 24), 28);
                    else if (c is Label art && art.Text is "✿" or "♡")
                        art.Location = new Point(rutW - 72, 96);
                }
            }
            y += 206;

            int quoteW = Math.Max(155, (int)(w * 0.15));
            int chartW = Math.Max(280, (int)(w * 0.30));
            int prodW = Math.Max(340, w - quoteW - chartW - gap * 2);

            _bottomRow.Bounds = new Rectangle(pad, y, w, 198);
            _productsCard.Bounds = new Rectangle(0, 0, prodW, 198);
            _chartCard.Bounds = new Rectangle(prodW + gap, 0, chartW, 198);
            _quoteCard.Bounds = new Rectangle(prodW + chartW + gap * 2, 0, quoteW, 198);

            _btnAllProducts.Location = new Point(prodW - 140, 12);
            _grid.Size = new Size(prodW - 28, 136);

            _content.Invalidate();
        }

        private void AddSidebarButton(string text, ref int y, bool active, Action onClick)
        {
            var btn = SkinMatchTheme.CreatePillButton(
                text,
                active ? Color.FromArgb(248, 236, 239) : Color.Transparent,
                active ? SkinMatchTheme.InkDark : Color.White,
                9.2f);
            btn.Location = new Point(14, y);
            btn.Size = new Size(208, 40);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(12, 0, 0, 0);
            btn.Click += (_, _) => onClick();
            _sidebar.Controls.Add(btn);
            y += 45;
        }

        private static void AddMetricCard(Panel parent, Color bg, string title, out Label valueLbl, string badge, bool showTrend)
        {
            var card = new Panel { BackColor = Color.Transparent };
            card.Paint += (s, e) =>
            {
                var p = (Panel)s!;
                SkinMatchTheme.DrawRoundedCard(e.Graphics, p.ClientRectangle, 18, bg, SkinMatchTheme.BorderSoft);
                if (showTrend)
                {
                    using var pen = new Pen(SkinMatchTheme.RoseAccent, 2.2f);
                    int tx = Math.Max(16, p.Width - 104);
                    e.Graphics.DrawCurve(pen, new[]
                    {
                        new Point(tx, 98),
                        new Point(tx + 24, 82),
                        new Point(tx + 50, 92),
                        new Point(tx + 78, 72)
                    });
                }
            };

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(16, 14),
                Size = new Size(240, 24),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };
            valueLbl = new Label
            {
                Location = new Point(16, 46),
                Size = new Size(220, 42),
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };
            var lblBadge = new Label
            {
                Text = badge,
                Location = new Point(160, 88),
                Size = new Size(92, 26),
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                ForeColor = Color.FromArgb(72, 132, 92),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight
            };

            card.Controls.AddRange(new Control[] { lblTitle, valueLbl, lblBadge });
            parent.Controls.Add(card);
        }

        private static void AddRoutineCard(Panel parent, string title, string badgeText, Color badgeBg, string[] steps, string artSymbol)
        {
            var card = new Panel { BackColor = Color.Transparent };
            card.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 18, Color.White, SkinMatchTheme.BorderSoft);

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(16, 16),
                Size = new Size(210, 28),
                Font = new Font("Segoe UI", 10.8f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };
            var lblBadge = new Label
            {
                Text = badgeText,
                Location = new Point(220, 18),
                Size = new Size(128, 25),
                Font = new Font("Segoe UI", 8.1f, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 114, 74),
                BackColor = badgeBg,
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.AddRange(new Control[] { lblTitle, lblBadge });

            int sy = 60;
            foreach (string st in steps)
            {
                card.Controls.Add(new Label
                {
                    Text = $"●   {st}",
                    Location = new Point(20, sy),
                    Size = new Size(250, 30),
                    Font = new Font("Segoe UI", 9.6f),
                    ForeColor = SkinMatchTheme.InkDark,
                    BackColor = Color.Transparent
                });
                sy += 38;
            }

            card.Controls.Add(new Label
            {
                Text = artSymbol,
                Location = new Point(275, 96),
                Size = new Size(56, 60),
                Font = new Font("Segoe UI", 30f),
                ForeColor = Color.FromArgb(208, 138, 156),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            });

            parent.Controls.Add(card);
        }

        private void AddReminderCard(Panel parent)
        {
            var card = new Panel { BackColor = Color.Transparent };
            card.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 18, SkinMatchTheme.CardRose, SkinMatchTheme.BorderSoft);

            card.Controls.Add(new Label
            {
                Text = "📣  SkinMatch'ten Küçük Bir Hatırlatma",
                Location = new Point(16, 14),
                Size = new Size(240, 48),
                Font = new Font("Segoe UI", 9.8f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent,
                UseMnemonic = false
            });
            card.Controls.Add(new Label
            {
                Text = "Yeni bir bakım ürünü eklemeden önce içerik listesini kontrol et. Aktif maddeleri birlikte kullanırken talimatları dikkate al. ♡",
                Location = new Point(16, 66),
                Size = new Size(242, 78),
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            });

            var btn = SkinMatchTheme.CreatePillButton("Daha Fazla Bilgi →", Color.White, SkinMatchTheme.InkDark, 8.5f);
            btn.Location = new Point(116, 150);
            btn.Size = new Size(146, 30);
            btn.Click += (_, _) => OpenRoutineCenter("cabinet");
            card.Controls.Add(btn);

            parent.Controls.Add(card);
        }

        private static void Sidebar_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel p) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(95, 255, 255, 255), 1.6f);
            g.DrawArc(pen, 24, 550, 180, 150, 195, 150);
            g.DrawEllipse(pen, 76, 582, 76, 76);
        }

        private static void Hero_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel p) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            SkinMatchTheme.DrawRoundedCard(g, new Rectangle(0, 0, p.Width - 1, p.Height - 1), 22, SkinMatchTheme.CardRose, SkinMatchTheme.BorderSoft);

            using var b1 = new SolidBrush(Color.FromArgb(145, 244, 216, 222));
            using var b2 = new SolidBrush(Color.FromArgb(140, 225, 174, 186));
            g.FillEllipse(b1, 20, 14, 134, 102);
            g.FillEllipse(b2, p.Width - 134, 16, 112, 100);

            using var f = new Font("Segoe UI", 34f);
            using var brush = new SolidBrush(Color.FromArgb(185, 145, 92, 110));
            g.DrawString("✿", f, brush, 60, 30);
            g.DrawString("♡", f, brush, p.Width - 102, 34);
        }

        private void Chart_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel p) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            SkinMatchTheme.DrawRoundedCard(g, new Rectangle(0, 0, p.Width - 1, p.Height - 1), 18, Color.White, SkinMatchTheme.BorderSoft);

            using var tf = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            using var tb = new SolidBrush(SkinMatchTheme.InkDark);
            g.DrawString("▥  Haftalık Cilt Bakım Aktiviten", tf, tb, 16, 14);

            string[] days = { "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz" };
            int[] vals = { 60, 65, 60, 75, 70, 65, 80 };

            string weeklyPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SkinMatch", $"weekly_{_username}.json");
            if (File.Exists(weeklyPath))
            {
                try
                {
                    var w = JsonSerializer.Deserialize<WeeklyRoutineState>(File.ReadAllText(weeklyPath));
                    if (w != null)
                    {
                        string[] fullDays = { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };
                        vals = fullDays.Select(d =>
                        {
                            int m = w.MorningDone.GetValueOrDefault(d) ? 50 : 0;
                            int ev = w.EveningDone.GetValueOrDefault(d) ? 50 : 0;
                            return Math.Max(20, m + ev);
                        }).ToArray();
                    }
                }
                catch { }
            }

            using var df = new Font("Segoe UI", 8.4f, FontStyle.Bold);
            using var db = new SolidBrush(SkinMatchTheme.InkMuted);
            using var hb = new SolidBrush(SkinMatchTheme.RoseAccent);

            int baseY = 160;
            int step = Math.Max(34, (p.Width - 44) / days.Length);
            for (int i = 0; i < days.Length; i++)
            {
                int h = (int)(vals[i] / 100.0 * 88);
                int x = 22 + i * step;
                int y = baseY - h;

                SkinMatchTheme.DrawRoundedCard(g, new Rectangle(x, y, Math.Min(28, step - 10), h), 6, SkinMatchTheme.RoseAccent, Color.Transparent);
                g.DrawString("♥", df, hb, x + 6, y - 18);
                g.DrawString(days[i], df, db, x + 1, baseY + 6);
            }
        }

        private static string FormatSkinType(SkinType skinType) => skinType switch
        {
            SkinType.Kuru => "Kuru",
            SkinType.Yagli => "Yağlı",
            SkinType.Hassas => "Hassas",
            _ => "Karma"
        };

        private void RefreshData()
        {
            string firstName = _currentUser.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "İnci";
            string roleText = _currentUser.Role == UserRole.UzmanEditor ? "Uzman Editör" : "Standart Kullanıcı";

            _lblUserName.Text = firstName;
            _lblUserRole.Text = roleText;
            _lblHeroTitle.Text = $"Merhaba {firstName}! ✿";
            Text = $"SkinMatch — Ana Sayfa ({_currentUser.FullName} • {roleText})";

            var meta = AppDataStoreExtensions.LoadTrackingMeta(_username);
            int expiringCount = _products.Count(p =>
            {
                meta.TryGetValue(ProductTrackingHelper.GetKey(p), out var m);
                var exp = ProductTrackingHelper.EvaluateExpiry(p, m);
                return exp.Status is "Yaklaşıyor" or "Süresi Geçmiş";
            });

            int approvedCount = _products.Count(p => p.IsApproved);
            var warnings = ConflictAnalyzer.AnalyzeRoutine(_products, _rules) ?? new List<string>();
            int score = Math.Max(40, 100 - (warnings.Count * 12));
            int ecoPoints = 140 + (approvedCount * 15);

            _lblScore.Text = $"%{score}";
            _lblExpiring.Text = $"{expiringCount} Ürün";
            _lblEcoScore.Text = $"+{ecoPoints} Puan";
            _lblSkinType.Text = FormatSkinType(_skinType);
            _lblBell.Text = $"🔔 {warnings.Count + expiringCount}";

            _grid.DataSource = null;
            _grid.DataSource = _products.Select(p =>
            {
                meta.TryGetValue(ProductTrackingHelper.GetKey(p), out var m);
                var exp = ProductTrackingHelper.EvaluateExpiry(p, m);
                string durum = exp.Status switch
                {
                    "Süresi Geçmiş" => "Süresi Geçmiş",
                    "Yaklaşıyor" => "Yaklaşıyor",
                    _ => "Güvenli"
                };

                return new
                {
                    Urun = p.Name,
                    Marka = p.Brand,
                    SKT = exp.EffectiveExpiry.ToString("dd.MM.yyyy"),
                    Durum = durum
                };
            }).ToList();

            _chartCard?.Invalidate();
        }

        private void OpenRoutineCenter(string tab)
        {
            using var form = new RoutineBuilderForm(_products, _rules, _username, tab, _skinType);
            form.ShowDialog();
            var repo = new JsonSkinMatchRepository();
            repo.SaveCabinet(_username, _products);
            RefreshData();
        }

        private void OpenSkinDiary()
        {
            using var form = new SkinDiaryForm(_username, _skinType, _products);
            form.ShowDialog();
            RefreshData();
        }

        private void OpenWishlistAndAlerts()
        {
            var catalog = AppDataStore.GetSeedCatalog() ?? new List<Product>();
            using var form = new WishlistAndAlertsForm(_username, _products, catalog, _rules);
            form.ShowDialog();
            RefreshData();
        }

        private void OpenStatsDashboard()
        {
            using var form = new StatsDashboardForm(_username, _skinType, _products);
            form.ShowDialog();
            RefreshData();
        }

        private void OpenExpertPanel()
        {
            if (!_currentUser.CanApproveProducts())
            {
                MessageBox.Show(
                    "Bu alan yalnızca Uzman Editör yetkisiyle açılabilir.",
                    "Yetki Uyarısı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ExpertAuditService.LogAction("Panel Açıldı", $"Uzman Paneli incelendi ({_username})", _currentUser.FullName);

            using var form = new ExpertPanelForm(_products, _rules);
            form.ShowDialog();

            var repo = new JsonSkinMatchRepository();
            repo.SaveCabinet(_username, _products);
            RefreshData();
        }

        private void ShowSkaReport()
        {
            using var form = new SustainabilityForm(_products);
            form.ShowDialog();
        }
    }
}
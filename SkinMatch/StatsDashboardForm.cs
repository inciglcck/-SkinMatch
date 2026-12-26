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
    public class StatsDashboardForm : Form
    {
        private readonly string _username;
        private readonly SkinType _skinType;
        private readonly List<Product> _cabinet;
        private readonly Dictionary<string, ProductTrackingMeta> _meta;
        private readonly WeeklyRoutineState _weeklyState;
        private readonly List<SkinDiaryEntry> _diaryEntries;

        private Panel _chartCategories = null!;
        private Panel _chartActives = null!;
        private RichTextBox _txtSummary = null!;

        public StatsDashboardForm(string username, SkinType skinType, List<Product> cabinet)
        {
            _username = string.IsNullOrWhiteSpace(username) ? "inci" : username.Trim().ToLowerInvariant();
            _skinType = skinType;
            _cabinet = cabinet ?? new List<Product>();
            _meta = AppDataStoreExtensions.LoadTrackingMeta(_username);
            _weeklyState = LoadWeekly();
            _diaryEntries = LoadDiary();

            BuildUi();
        }

        private string DataDir => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SkinMatch");

        private string SafeUser => string.Concat(_username
            .Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'));

        private WeeklyRoutineState LoadWeekly()
        {
            string path = Path.Combine(DataDir, $"weekly_{SafeUser}.json");
            if (!File.Exists(path)) return new WeeklyRoutineState();
            try { return JsonSerializer.Deserialize<WeeklyRoutineState>(File.ReadAllText(path)) ?? new(); }
            catch { return new WeeklyRoutineState(); }
        }

        private List<SkinDiaryEntry> LoadDiary()
        {
            string path = Path.Combine(DataDir, $"diary_{SafeUser}.json");
            if (!File.Exists(path)) return new List<SkinDiaryEntry>();
            try { return JsonSerializer.Deserialize<List<SkinDiaryEntry>>(File.ReadAllText(path)) ?? new(); }
            catch { return new List<SkinDiaryEntry>(); }
        }

        private void BuildUi()
        {
            SkinMatchTheme.StyleForm(this, "SkinMatch — Cilt Bakım İstatistikleri & Grafikler");
            ClientSize = new Size(1240, 760);
            DoubleBuffered = true;

            var content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SkinMatchTheme.BgSoft,
                AutoScroll = true,
                Padding = new Padding(18)
            };
            Controls.Add(content);

            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 224,
                BackColor = SkinMatchTheme.SageSidebar
            };
            Controls.Add(sidebar);

            sidebar.Controls.Add(new Label
            {
                Text = "✦ SkinMatch",
                Location = new Point(12, 24),
                Size = new Size(200, 36),
                Font = new Font("Georgia", 16f),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            });

            sidebar.Controls.Add(new Label
            {
                Text = $"@{_username}\nCilt: {_skinType}\nDolap: {_cabinet.Count} ürün",
                Location = new Point(14, 86),
                Size = new Size(196, 84),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(245, 248, 245),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.TopCenter
            });

            var btnClose = SkinMatchTheme.CreatePillButton("← Ana Sayfaya Dön", Color.White, SkinMatchTheme.InkDark, 9f);
            btnClose.Location = new Point(18, 686);
            btnClose.Size = new Size(188, 46);
            btnClose.Click += (_, _) => Close();
            sidebar.Controls.Add(btnClose);

            // Özet kartlar
            string[] days = { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };
            int doneSlots = days.Sum(d =>
                (_weeklyState.MorningDone.GetValueOrDefault(d) ? 1 : 0) +
                (_weeklyState.EveningDone.GetValueOrDefault(d) ? 1 : 0));
            int rate = (int)Math.Round(doneSlots * 100.0 / 14.0);

            int expiring = _cabinet.Count(p =>
            {
                _meta.TryGetValue(ProductTrackingHelper.GetKey(p), out var m);
                return ProductTrackingHelper.EvaluateExpiry(p, m).Status is "Yaklaşıyor" or "Süresi Geçmiş";
            });

            string topCategory = _cabinet
                .GroupBy(p => p.Category)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? "—";

            AddKpi(content, 18, 16, 224, SkinMatchTheme.CardRose, "Haftalık Rutin", $"%{rate} ({doneSlots}/14)");
            AddKpi(content, 256, 16, 224, SkinMatchTheme.CardSage, "Dolap Toplamı", $"{_cabinet.Count} Ürün");
            AddKpi(content, 494, 16, 224, SkinMatchTheme.CardLavender, "En Çok Kategori", topCategory);
            AddKpi(content, 732, 16, 224, SkinMatchTheme.CardPeach, "SKT Uyarısı", $"{expiring} Ürün");

            // Kategori Dağılım Grafiği
            _chartCategories = new Panel
            {
                Location = new Point(18, 134),
                Size = new Size(460, 320),
                BackColor = Color.Transparent
            };
            _chartCategories.Paint += DrawCategoryChart;
            content.Controls.Add(_chartCategories);

            // Aktif İçerik Dağılım Grafiği
            _chartActives = new Panel
            {
                Location = new Point(496, 134),
                Size = new Size(460, 320),
                BackColor = Color.Transparent
            };
            _chartActives.Paint += DrawActivesChart;
            content.Controls.Add(_chartActives);

            // Detaylı Özet
            var summaryCard = new Panel
            {
                Location = new Point(18, 472),
                Size = new Size(938, 220),
                BackColor = Color.Transparent
            };
            summaryCard.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 18, Color.White, SkinMatchTheme.BorderSoft);

            _txtSummary = new RichTextBox
            {
                Location = new Point(18, 16),
                Size = new Size(902, 188),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = SkinMatchTheme.InkDark,
                Font = new Font("Segoe UI", 9.8f)
            };

            var topActives = _cabinet
                .SelectMany(p => p.ActiveIngredients ?? new List<string>())
                .GroupBy(a => a.Trim(), StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Count())
                .Take(5)
                .Select(g => $"{g.Key} ({g.Count()})");

            var auditCount = ExpertAuditService.LoadAudit().Count;
            var favCount = _meta.Values.Count(m => m.IsFavorite);
            var wishCount = AppDataStoreExtensions.LoadWishlist(_username).Count;

            _txtSummary.Text =
                $"📊 Öne Çıkan Aktif İçerikler: {(topActives.Any() ? string.Join(", ", topActives) : "Henüz veri yok")}\n" +
                $"🫧 Cilt Günlüğü Kaydı: {_diaryEntries.Count} gün  |  Tamamlanan Gün: {_diaryEntries.Count(e => e.RoutineCompleted)}\n" +
                $"♡ Favori Ürün: {favCount}  |  🛍 İstek Listesi: {wishCount}  |  🩺 Uzman İşlem Kaydı: {auditCount}\n\n" +
                $"💡 Not: Haftalık tamamlama oranı doğrudan Bakım Takvimi'ndeki sabah/akşam kutularından okunur.";

            summaryCard.Controls.Add(_txtSummary);
            content.Controls.Add(summaryCard);
        }

        private static void AddKpi(Panel parent, int x, int y, int w, Color bg, string title, string value)
        {
            var card = new Panel { Location = new Point(x, y), Size = new Size(w, 102), BackColor = Color.Transparent };
            card.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 16, bg, SkinMatchTheme.BorderSoft);

            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(14, 14),
                Size = new Size(w - 28, 22),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            });
            card.Controls.Add(new Label
            {
                Text = value,
                Location = new Point(14, 44),
                Size = new Size(w - 28, 40),
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            });
            parent.Controls.Add(card);
        }

        private void DrawCategoryChart(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel p) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            SkinMatchTheme.DrawRoundedCard(g, new Rectangle(0, 0, p.Width - 1, p.Height - 1), 18, Color.White, SkinMatchTheme.BorderSoft);

            using var tf = new Font("Segoe UI", 11f, FontStyle.Bold);
            using var tb = new SolidBrush(SkinMatchTheme.InkDark);
            g.DrawString("◈  Kategori Dağılımı", tf, tb, 18, 16);

            var groups = _cabinet.GroupBy(x => x.Category).OrderByDescending(x => x.Count()).Take(6).ToList();
            if (groups.Count == 0)
            {
                g.DrawString("Dolapta henüz ürün yok.", new Font("Segoe UI", 9.5f), Brushes.Gray, 18, 60);
                return;
            }

            int max = Math.Max(1, groups.Max(x => x.Count()));
            int y = 62;
            foreach (var gr in groups)
            {
                g.DrawString(gr.Key, new Font("Segoe UI", 9f, FontStyle.Bold), tb, 18, y + 4);
                int barMax = p.Width - 180;
                int barW = Math.Max(12, (int)(gr.Count() / (double)max * barMax));
                SkinMatchTheme.DrawRoundedCard(g, new Rectangle(120, y, barW, 26), 8, SkinMatchTheme.SageSidebar, Color.Transparent);
                g.DrawString(gr.Count().ToString(), new Font("Segoe UI", 9f, FontStyle.Bold), tb, 128 + barW, y + 4);
                y += 40;
            }
        }

        private void DrawActivesChart(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel p) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            SkinMatchTheme.DrawRoundedCard(g, new Rectangle(0, 0, p.Width - 1, p.Height - 1), 18, Color.White, SkinMatchTheme.BorderSoft);

            using var tf = new Font("Segoe UI", 11f, FontStyle.Bold);
            using var tb = new SolidBrush(SkinMatchTheme.InkDark);
            g.DrawString("🧪  En Çok Kullanılan Aktifler", tf, tb, 18, 16);

            var groups = _cabinet
                .SelectMany(x => x.ActiveIngredients ?? new List<string>())
                .GroupBy(a => a.Trim(), StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(x => x.Count())
                .Take(6)
                .ToList();

            if (groups.Count == 0)
            {
                g.DrawString("Aktif içerik verisi bulunamadı.", new Font("Segoe UI", 9.5f), Brushes.Gray, 18, 60);
                return;
            }

            int max = Math.Max(1, groups.Max(x => x.Count()));
            int y = 62;
            foreach (var gr in groups)
            {
                string label = gr.Key.Length > 15 ? gr.Key[..15] + "…" : gr.Key;
                g.DrawString(label, new Font("Segoe UI", 9f, FontStyle.Bold), tb, 18, y + 4);
                int barMax = p.Width - 195;
                int barW = Math.Max(12, (int)(gr.Count() / (double)max * barMax));
                SkinMatchTheme.DrawRoundedCard(g, new Rectangle(138, y, barW, 26), 8, SkinMatchTheme.RoseAccent, Color.Transparent);
                g.DrawString(gr.Count().ToString(), new Font("Segoe UI", 9f, FontStyle.Bold), tb, 146 + barW, y + 4);
                y += 40;
            }
        }
    }
}
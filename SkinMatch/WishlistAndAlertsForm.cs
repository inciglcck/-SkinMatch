using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using SkinMatch.Models;
using SkinMatch.Services;

namespace SkinMatch
{
    public class AppNotificationItem
    {
        public string Level { get; set; } = "Bilgi";
        public string Title { get; set; } = "";
        public string Detail { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; }
    }

    public class WishlistAndAlertsForm : Form
    {
        private readonly string _username;
        private readonly List<Product> _cabinet;
        private readonly List<Product> _catalog;
        private readonly List<ConflictRule> _rules;

        private readonly Dictionary<string, ProductTrackingMeta> _meta;
        private readonly List<WishlistItem> _wishlist;
        private readonly List<AppNotificationItem> _notifications = new();

        private readonly TabControl _tabs = new();
        private readonly ListBox _lstFavorites = new();
        private readonly DataGridView _gridWishlist = new();
        private readonly DataGridView _gridNotifications = new();
        private Label _lblSidebarStats = null!;

        private readonly TextBox _txtWishName = new();
        private readonly TextBox _txtWishBrand = new();
        private readonly ComboBox _cmbWishCat = new();
        private readonly NumericUpDown _numWishPrice = new();
        private readonly TextBox _txtWishNote = new();

        private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

        public WishlistAndAlertsForm(
            string username,
            List<Product> cabinet,
            List<Product> catalog,
            List<ConflictRule> rules)
        {
            _username = string.IsNullOrWhiteSpace(username) ? "inci" : username.Trim().ToLowerInvariant();
            _cabinet = cabinet ?? new List<Product>();
            _catalog = catalog ?? AppDataStore.GetSeedCatalog();
            _rules = rules ?? ConflictAnalyzer.GetDefaultRules();

            _meta = AppDataStoreExtensions.LoadTrackingMeta(_username);
            _wishlist = AppDataStoreExtensions.LoadWishlist(_username);

            LoadOrBuildNotifications();
            BuildUi();
            RefreshFavorites();
            RefreshWishlist();
            RefreshNotifications();
        }

        private string DataDir => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SkinMatch");

        private string SafeUser => string.Concat(_username
            .Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'));

        private string AlertsPath => Path.Combine(DataDir, $"alerts_{SafeUser}.json");

        private void LoadOrBuildNotifications()
        {
            Directory.CreateDirectory(DataDir);
            if (File.Exists(AlertsPath))
            {
                try
                {
                    var saved = JsonSerializer.Deserialize<List<AppNotificationItem>>(File.ReadAllText(AlertsPath));
                    if (saved != null) _notifications.AddRange(saved);
                }
                catch { }
            }

            var existingTitles = _notifications.Select(n => n.Title).ToHashSet(StringComparer.OrdinalIgnoreCase);

            void AddOnce(string level, string title, string detail)
            {
                if (existingTitles.Contains(title)) return;
                _notifications.Insert(0, new AppNotificationItem
                {
                    Level = level,
                    Title = title,
                    Detail = detail,
                    CreatedAt = DateTime.Now,
                    IsRead = false
                });
                existingTitles.Add(title);
            }

            AddOnce("Rutin", "Sabah bakım rutinini tamamlamayı unutma", "Temizleme, nemlendirici ve SPF adımlarını kontrol et.");
            AddOnce("Günlük", "Haftalık cilt günlüğünü doldurabilirsin", "Kuruluk, yağlanma ve hassasiyet durumunu kaydet.");

            foreach (var p in _cabinet)
            {
                _meta.TryGetValue(ProductTrackingHelper.GetKey(p), out var m);
                var exp = ProductTrackingHelper.EvaluateExpiry(p, m);
                if (exp.Status is "Yaklaşıyor" or "Süresi Geçmiş")
                {
                    AddOnce(
                        exp.Status == "Süresi Geçmiş" ? "Kritik" : "SKT",
                        $"SKT Uyarısı: {p.Name}",
                        $"{exp.Status} ({exp.EffectiveExpiry:dd.MM.yyyy}). Rutin dışı almayı değerlendir.");
                }
            }

            var conflicts = ConflictAnalyzer.AnalyzeRoutine(_cabinet, _rules);
            if (conflicts.Count > 0)
            {
                AddOnce("Çakışma", $"Dolapta {conflicts.Count} içerik uyarısı var", string.Join(" | ", conflicts.Take(3)));
            }

            SaveNotifications();
        }

        private void SaveNotifications()
        {
            Directory.CreateDirectory(DataDir);
            File.WriteAllText(AlertsPath, JsonSerializer.Serialize(_notifications, JsonOpts));
        }

        private void BuildUi()
        {
            Controls.Clear();
            SkinMatchTheme.StyleForm(this, "SkinMatch — Favoriler, İstek Listesi & Bildirimler");
            ClientSize = new Size(1240, 760);
            DoubleBuffered = true;

            // Dock sırası kritik: Fill önce, Left sonra
            _tabs.Dock = DockStyle.Fill;
            _tabs.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            _tabs.Padding = new Point(14, 6);
            Controls.Add(_tabs);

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

            _lblSidebarStats = new Label
            {
                Location = new Point(14, 84),
                Size = new Size(196, 92),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(245, 248, 245),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.TopCenter
            };
            sidebar.Controls.Add(_lblSidebarStats);

            var btnClose = SkinMatchTheme.CreatePillButton("← Ana Sayfaya Dön", Color.White, SkinMatchTheme.InkDark, 9f);
            btnClose.Location = new Point(18, 686);
            btnClose.Size = new Size(188, 46);
            btnClose.Click += (_, _) => Close();
            sidebar.Controls.Add(btnClose);

            var tabFav = new TabPage("♡ Favorilerim") { BackColor = SkinMatchTheme.BgSoft };
            BuildFavoritesTab(tabFav);
            _tabs.TabPages.Add(tabFav);

            var tabWish = new TabPage("🛍 Almak İstediklerim") { BackColor = SkinMatchTheme.BgSoft };
            BuildWishlistTab(tabWish);
            _tabs.TabPages.Add(tabWish);

            var tabAlerts = new TabPage("🔔 Bildirimler") { BackColor = SkinMatchTheme.BgSoft };
            BuildNotificationsTab(tabAlerts);
            _tabs.TabPages.Add(tabAlerts);

            UpdateSidebarStats();
        }

        private void UpdateSidebarStats()
        {
            if (_lblSidebarStats == null) return;
            int favCount = _meta.Values.Count(m => m.IsFavorite);
            int unreadCount = _notifications.Count(n => !n.IsRead);
            _lblSidebarStats.Text = $"@{_username}\nFavori: {favCount}\nİstek: {_wishlist.Count}\nOkunmamış: {unreadCount}";
        }

        private void BuildFavoritesTab(TabPage page)
        {
            var cmbCatalog = new ComboBox
            {
                Location = new Point(20, 20),
                Size = new Size(490, 32),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            var pool = _cabinet.Concat(_catalog)
                .Where(p => p != null)
                .GroupBy(ProductTrackingHelper.GetKey)
                .Select(g => g.First())
                .ToList();
            foreach (var p in pool) cmbCatalog.Items.Add($"{p.Name} — {p.Brand}");
            if (cmbCatalog.Items.Count > 0) cmbCatalog.SelectedIndex = 0;

            var btnAddFav = SkinMatchTheme.CreatePillButton("♡ Favoriye Ekle / Çıkar", SkinMatchTheme.SageSidebar, Color.White, 9f);
            btnAddFav.Location = new Point(524, 18);
            btnAddFav.Size = new Size(195, 36);
            btnAddFav.Click += (_, _) =>
            {
                int idx = cmbCatalog.SelectedIndex;
                if (idx < 0 || idx >= pool.Count) return;
                var chosen = pool[idx];
                string key = ProductTrackingHelper.GetKey(chosen);

                if (!_meta.TryGetValue(key, out var m))
                {
                    m = new ProductTrackingMeta { ProductKey = key, IsFavorite = true };
                    _meta[key] = m;
                }
                else
                {
                    m.IsFavorite = !m.IsFavorite;
                }

                AppDataStoreExtensions.SaveTrackingMeta(_username, _meta);
                RefreshFavorites();
                UpdateSidebarStats();
            };

            _lstFavorites.Location = new Point(20, 68);
            _lstFavorites.Size = new Size(940, 565);
            _lstFavorites.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            _lstFavorites.Font = new Font("Segoe UI", 10.2f);
            _lstFavorites.BackColor = Color.White;
            _lstFavorites.BorderStyle = BorderStyle.FixedSingle;

            page.Controls.AddRange(new Control[] { cmbCatalog, btnAddFav, _lstFavorites });
        }

        private void BuildWishlistTab(TabPage page)
        {
            _txtWishName.Location = new Point(20, 18);
            _txtWishName.Size = new Size(220, 30);
            _txtWishName.PlaceholderText = "Ürün adı";

            _txtWishBrand.Location = new Point(250, 18);
            _txtWishBrand.Size = new Size(175, 30);
            _txtWishBrand.PlaceholderText = "Marka";

            _cmbWishCat.Location = new Point(435, 18);
            _cmbWishCat.Size = new Size(145, 30);
            _cmbWishCat.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbWishCat.Items.AddRange(new object[] { "Temizleyici", "Tonik", "Serum", "Krem", "SPF", "Maske" });
            _cmbWishCat.SelectedIndex = 2;

            _numWishPrice.Location = new Point(590, 18);
            _numWishPrice.Size = new Size(120, 30);
            _numWishPrice.Maximum = 100000;
            _numWishPrice.DecimalPlaces = 0;

            _txtWishNote.Location = new Point(20, 58);
            _txtWishNote.Size = new Size(560, 30);
            _txtWishNote.PlaceholderText = "Not (ör. İndirimde al, bariyer desteği için)";

            var btnAdd = SkinMatchTheme.CreatePillButton("+ Listeye Ekle", SkinMatchTheme.SageSidebar, Color.White, 9f);
            btnAdd.Location = new Point(590, 56);
            btnAdd.Size = new Size(155, 34);
            btnAdd.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(_txtWishName.Text)) return;
                _wishlist.Add(new WishlistItem
                {
                    Name = _txtWishName.Text.Trim(),
                    Brand = _txtWishBrand.Text.Trim(),
                    Category = _cmbWishCat.SelectedItem?.ToString() ?? "Serum",
                    EstimatedPrice = _numWishPrice.Value,
                    Note = _txtWishNote.Text.Trim()
                });
                AppDataStoreExtensions.SaveWishlist(_username, _wishlist);
                _txtWishName.Clear();
                _txtWishBrand.Clear();
                _txtWishNote.Clear();
                RefreshWishlist();
                UpdateSidebarStats();
            };

            var btnRemove = SkinMatchTheme.CreatePillButton("− Seçileni Sil", SkinMatchTheme.CardRose, SkinMatchTheme.InkDark, 9f);
            btnRemove.Location = new Point(755, 56);
            btnRemove.Size = new Size(135, 34);
            btnRemove.Click += (_, _) =>
            {
                if (_gridWishlist.CurrentRow?.Index is not int i || i < 0 || i >= _wishlist.Count) return;
                _wishlist.RemoveAt(i);
                AppDataStoreExtensions.SaveWishlist(_username, _wishlist);
                RefreshWishlist();
                UpdateSidebarStats();
            };

            _gridWishlist.Location = new Point(20, 104);
            _gridWishlist.Size = new Size(940, 529);
            _gridWishlist.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            _gridWishlist.BackgroundColor = Color.White;
            _gridWishlist.BorderStyle = BorderStyle.None;
            _gridWishlist.ReadOnly = true;
            _gridWishlist.AllowUserToAddRows = false;
            _gridWishlist.RowHeadersVisible = false;
            _gridWishlist.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridWishlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            page.Controls.AddRange(new Control[]
            {
                _txtWishName, _txtWishBrand, _cmbWishCat, _numWishPrice, _txtWishNote,
                btnAdd, btnRemove, _gridWishlist
            });
        }

        private void BuildNotificationsTab(TabPage page)
        {
            var btnMarkAll = SkinMatchTheme.CreatePillButton("✓ Tümünü Okundu İşaretle", SkinMatchTheme.SageSidebar, Color.White, 9f);
            btnMarkAll.Location = new Point(20, 18);
            btnMarkAll.Size = new Size(215, 36);
            btnMarkAll.Click += (_, _) =>
            {
                foreach (var n in _notifications) n.IsRead = true;
                SaveNotifications();
                RefreshNotifications();
                UpdateSidebarStats();
            };

            _gridNotifications.Location = new Point(20, 66);
            _gridNotifications.Size = new Size(940, 567);
            _gridNotifications.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            _gridNotifications.BackgroundColor = Color.White;
            _gridNotifications.BorderStyle = BorderStyle.None;
            _gridNotifications.ReadOnly = true;
            _gridNotifications.AllowUserToAddRows = false;
            _gridNotifications.RowHeadersVisible = false;
            _gridNotifications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridNotifications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            page.Controls.AddRange(new Control[] { btnMarkAll, _gridNotifications });
        }

        private void RefreshFavorites()
        {
            var pool = _cabinet.Concat(_catalog)
                .Where(p => p != null)
                .GroupBy(ProductTrackingHelper.GetKey)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            _lstFavorites.Items.Clear();
            foreach (var kv in _meta.Where(x => x.Value.IsFavorite))
            {
                if (pool.TryGetValue(kv.Key, out var p))
                    _lstFavorites.Items.Add($"♡ {p.Name} ({p.Brand}) — {p.Category}");
                else
                    _lstFavorites.Items.Add($"♡ {kv.Key}");
            }
        }

        private void RefreshWishlist()
        {
            _gridWishlist.DataSource = null;
            _gridWishlist.DataSource = _wishlist.Select(w => new
            {
                Urun = w.Name,
                Marka = w.Brand,
                Kategori = w.Category,
                Tahmini_Fiyat = $"{w.EstimatedPrice:0} TL",
                Not = w.Note
            }).ToList();
        }

        private void RefreshNotifications()
        {
            _gridNotifications.DataSource = null;
            _gridNotifications.DataSource = _notifications.Select(n => new
            {
                Durum = n.IsRead ? "Okundu" : "Yeni",
                Tur = n.Level,
                Baslik = n.Title,
                Detay = n.Detail,
                Tarih = n.CreatedAt.ToString("dd.MM.yyyy HH:mm")
            }).ToList();
        }
    }
}
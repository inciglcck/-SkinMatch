using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SkinMatch.Models;
using SkinMatch.Services;

namespace SkinMatch
{
    public partial class RoutineBuilderForm : Form
    {
        private readonly List<Product> _cabinet;
        private readonly List<Product> _catalog;
        private readonly List<ConflictRule> _rules;
        private readonly Dictionary<string, ProductTrackingMeta> _meta = new(StringComparer.OrdinalIgnoreCase);
        private readonly string _username;
        private readonly string _initialTab;
        private readonly SkinType _skinType;

        private readonly List<string> _morningRoutine = new();
        private readonly List<string> _eveningRoutine = new();

        private Panel _sidebar = null!;
        private Panel _content = null!;
        private Panel _headerCard = null!;
        private Panel _profileBanner = null!;
        private Panel _toolbarCard = null!;
        private Panel _bottomCard = null!;
        private Panel _checkerPanel = null!;

        private Label _lblTitle = null!;
        private Label _lblSubtitle = null!;
        private Label _lblProfileSummary = null!;
        private Label _lblShelfCounts = null!;
        private Label _lblSelectedInfo = null!;
        private Label _lblModeInfo = null!;

        private Button _btnTabRoutine = null!;
        private Button _btnTabCabinet = null!;
        private Button _btnTabConflicts = null!;

        private TextBox _txtSearch = null!;
        private ComboBox _cmbCategory = null!;
        private ComboBox _cmbSource = null!;
        private Button _btnAddToCabinet = null!;
        private Button _btnAddCustom = null!;
        private Button _btnRemoveFromCabinet = null!;
        private Button _btnAssignMorning = null!;
        private Button _btnAssignEvening = null!;
        private Button _btnRunCheck = null!;

        private ComboBox _cmbProductA = null!;
        private ComboBox _cmbProductB = null!;
        private Label _lblPairVerdict = null!;
        private Label _lblPairAdvice = null!;
        private Button _btnSetA = null!;
        private Button _btnSetB = null!;

        private DataGridView _grid = null!;
        private RichTextBox _txtDetail = null!;
        private List<Product> _filtered = new();
        private string _activeTab;
        private bool _isBindingGrid;

        private sealed record PairAssessment(
            int Score,
            string Level,
            string Summary,
            string Reason,
            string Protocol);

        public RoutineBuilderForm()
            : this(new List<Product>(), ConflictAnalyzer.GetDefaultRules(), "inci", "cabinet", SkinType.Karma)
        {
        }

        public RoutineBuilderForm(
            List<Product> products,
            List<ConflictRule> rules,
            string username = "inci",
            string initialTab = "cabinet",
            SkinType skinType = SkinType.Karma)
        {
            InitializeComponent();
            _cabinet = products ?? new List<Product>();
            _rules = rules ?? ConflictAnalyzer.GetDefaultRules();
            _username = string.IsNullOrWhiteSpace(username) ? "inci" : username;
            _initialTab = string.IsNullOrWhiteSpace(initialTab) ? "cabinet" : initialTab;
            _activeTab = _initialTab;
            _skinType = skinType;
            _catalog = AppDataStore.GetSeedCatalog() ?? new List<Product>();

            foreach (var kv in AppDataStoreExtensions.LoadTrackingMeta(_username))
                _meta[kv.Key] = kv.Value;

            SeedInitialRoutineFromCabinet();
            BuildUi();
            Shown += (_, _) =>
            {
                ApplyTab(_initialTab);
                LayoutPage();
            };
            ApplyTab(_initialTab);
            LayoutPage();
        }

        private void SeedInitialRoutineFromCabinet()
        {
            foreach (var p in _cabinet.Where(x => x != null).Take(3))
            {
                if (p.Category == "SPF" || p.Category == "Temizleyici")
                    _morningRoutine.Add($"{p.Name} ({p.Category})");
                else
                    _eveningRoutine.Add($"{p.Name} ({p.Category})");
            }
        }

        private static string SkinTypeLabel(SkinType s) => s switch
        {
            SkinType.Kuru => "Kuru",
            SkinType.Yagli => "Yağlı",
            SkinType.Hassas => "Hassas",
            _ => "Karma"
        };

        private string GetSkinFitNote(Product p)
        {
            var actives = NormalizeActives(p);
            bool hasAcidOrRet = actives.Any(a => a is "RETINOID" or "AHA" or "BHA");

            return _skinType switch
            {
                SkinType.Hassas when hasAcidOrRet => "Hassas ciltte tampon/düşük sıklık önerilir",
                SkinType.Kuru when actives.Contains("BHA") => "Kuru ciltte kuruluk yapabilir, nem kilitle",
                SkinType.Yagli when actives.Contains("CERAMIDE") || actives.Contains("BARRIER") => "Yağlı ciltte hafif dokulu tercih et",
                _ => $"{SkinTypeLabel(_skinType)} cilt profiliyle uyumlu"
            };
        }

        private static string GetEffectSummary(Product p)
        {
            var n = NormalizeActives(p);
            var tags = new List<string>();
            if (n.Contains("BARRIER") || n.Contains("CERAMIDE")) tags.Add("Bariyer Onarımı & Nem");
            if (n.Contains("RETINOID")) tags.Add("Hücre Yenileme");
            if (n.Contains("AHA")) tags.Add("Yüzey Aydınlatma");
            if (n.Contains("BHA")) tags.Add("Gözenek Arındırma");
            if (n.Contains("VIT_C")) tags.Add("Antioksidan & Işıltı");
            if (n.Contains("NIACINAMIDE")) tags.Add("Sebum & Gözenek Dengesi");
            if (n.Contains("SPF")) tags.Add("UV Foto-Koruma");
            return tags.Count == 0 ? "Günlük bakım desteği" : string.Join(" • ", tags);
        }

        private void BuildUi()
        {
            Controls.Clear();
            SkinMatchTheme.StyleForm(this, "SkinMatch — Rutin, Dolap & İçerik Merkezi");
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
                Width = 232,
                BackColor = SkinMatchTheme.SageSidebar
            };
            Controls.Add(_sidebar);
            _sidebar.SendToBack();
            _content.BringToFront();

            _sidebar.Controls.Add(new Label
            {
                Text = "✦ SkinMatch",
                Location = new Point(14, 24),
                Size = new Size(204, 36),
                Font = new Font("Georgia", 16f),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            });

            _lblModeInfo = new Label
            {
                Location = new Point(14, 84),
                Size = new Size(204, 150),
                Font = new Font("Segoe UI", 9.2f),
                ForeColor = Color.FromArgb(245, 248, 245),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.TopCenter
            };
            _sidebar.Controls.Add(_lblModeInfo);

            var btnBack = SkinMatchTheme.CreatePillButton("← Ana Sayfaya Dön", Color.White, SkinMatchTheme.InkDark);
            btnBack.Location = new Point(16, 744);
            btnBack.Size = new Size(200, 46);
            btnBack.Click += (_, _) => Close();
            _sidebar.Controls.Add(btnBack);

            _headerCard = new Panel { BackColor = Color.Transparent };
            _headerCard.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 18, SkinMatchTheme.CardRose, SkinMatchTheme.BorderSoft);

            _lblTitle = new Label
            {
                Location = new Point(20, 12),
                Size = new Size(780, 28),
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };
            _lblSubtitle = new Label
            {
                Location = new Point(22, 40),
                Size = new Size(800, 22),
                Font = new Font("Segoe UI", 9.3f),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            };

            _btnTabRoutine = SkinMatchTheme.CreatePillButton("☀ Bakım Rutinim", Color.White, SkinMatchTheme.InkDark, 9f);
            _btnTabRoutine.Click += (_, _) => ApplyTab("routine");

            _btnTabCabinet = SkinMatchTheme.CreatePillButton("◈ Ürün Dolabım", Color.White, SkinMatchTheme.InkDark, 9f);
            _btnTabCabinet.Click += (_, _) => ApplyTab("cabinet");

            _btnTabConflicts = SkinMatchTheme.CreatePillButton("🧪 İçerik Kontrolü", Color.White, SkinMatchTheme.InkDark, 9f);
            _btnTabConflicts.Click += (_, _) => ApplyTab("conflicts");

            _headerCard.Controls.AddRange(new Control[]
            {
                _lblTitle, _lblSubtitle, _btnTabRoutine, _btnTabCabinet, _btnTabConflicts
            });
            _content.Controls.Add(_headerCard);

            _profileBanner = new Panel { BackColor = Color.Transparent };
            _profileBanner.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 16, SkinMatchTheme.CardSage, SkinMatchTheme.BorderSoft);

            _lblProfileSummary = new Label
            {
                Location = new Point(18, 12),
                Size = new Size(560, 24),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };
            _lblShelfCounts = new Label
            {
                Location = new Point(18, 38),
                Size = new Size(920, 22),
                Font = new Font("Segoe UI", 9.1f),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            };
            _profileBanner.Controls.AddRange(new Control[] { _lblProfileSummary, _lblShelfCounts });
            _content.Controls.Add(_profileBanner);

            _toolbarCard = new Panel { BackColor = Color.Transparent };
            _toolbarCard.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 18, Color.White, SkinMatchTheme.BorderSoft);

            _cmbSource = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            _cmbSource.Items.AddRange(new object[] { "50 Ürünlük Katalog", "Dolabım" });
            _cmbSource.SelectedIndex = 0;
            _cmbSource.SelectedIndexChanged += (_, _) => { if (!_isBindingGrid) ReloadGrid(); };

            _cmbCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            _cmbCategory.Items.AddRange(new object[] { "Tümü", "Temizleyici", "Tonik", "Serum", "Krem", "SPF", "Göz Kremi", "Maske" });
            _cmbCategory.SelectedIndex = 0;
            _cmbCategory.SelectedIndexChanged += (_, _) => { if (!_isBindingGrid) ReloadGrid(); };

            _txtSearch = new TextBox
            {
                PlaceholderText = "Ürün, marka veya aktif ara (örn. Retinol, Niacinamide, CeraVe)",
                Font = new Font("Segoe UI", 9.5f)
            };
            _txtSearch.TextChanged += (_, _) => { if (!_isBindingGrid) ReloadGrid(); };

            _lblSelectedInfo = new Label
            {
                Text = "Seçili ürün: —",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _btnAddToCabinet = SkinMatchTheme.CreatePillButton("+ Dolaba Ekle", SkinMatchTheme.SageSidebar, Color.White, 8.8f);
            _btnAddToCabinet.Click += (_, _) => AddSelectedToCabinet();

            _btnAddCustom = SkinMatchTheme.CreatePillButton("✎ Özel Ürün", SkinMatchTheme.CardLavender, SkinMatchTheme.InkDark, 8.8f);
            _btnAddCustom.Click += (_, _) => AddCustomProduct();

            _btnRemoveFromCabinet = SkinMatchTheme.CreatePillButton("− Dolaptan Sil", SkinMatchTheme.CardRose, SkinMatchTheme.InkDark, 8.8f);
            _btnRemoveFromCabinet.Click += (_, _) => RemoveSelectedFromCabinet();

            _btnAssignMorning = SkinMatchTheme.CreatePillButton("☀ Sabaha Ekle", SkinMatchTheme.CardSage, SkinMatchTheme.InkDark, 8.8f);
            _btnAssignMorning.Click += (_, _) => AssignToRoutine(true);

            _btnAssignEvening = SkinMatchTheme.CreatePillButton("☾ Akşama Ekle", SkinMatchTheme.CardPeach, SkinMatchTheme.InkDark, 8.8f);
            _btnAssignEvening.Click += (_, _) => AssignToRoutine(false);

            _btnRunCheck = SkinMatchTheme.CreatePillButton("🧪 Öneri / Tara", SkinMatchTheme.RoseAccent, Color.White, 8.8f);
            _btnRunCheck.Click += (_, _) => { EvaluatePair(); RenderDetailPanel(); };

            _toolbarCard.Controls.AddRange(new Control[]
            {
                _cmbSource, _cmbCategory, _txtSearch, _lblSelectedInfo,
                _btnAddToCabinet, _btnAddCustom, _btnRemoveFromCabinet, _btnAssignMorning, _btnAssignEvening, _btnRunCheck
            });
            _content.Controls.Add(_toolbarCard);

            _checkerPanel = new Panel { BackColor = Color.Transparent };
            _checkerPanel.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 18, SkinMatchTheme.CardLavender, SkinMatchTheme.BorderSoft);

            var sourcePool = (_catalog.Count > 0 ? _catalog : _cabinet) ?? new List<Product>();
            var allPool = sourcePool
                .Where(p => p != null && !string.IsNullOrWhiteSpace(p.Name))
                .GroupBy(p => p.Name)
                .Select(g => g.First())
                .ToList();

            _cmbProductA = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.3f) };
            _cmbProductB = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.3f) };
            foreach (var item in allPool)
            {
                _cmbProductA.Items.Add(item.Name);
                _cmbProductB.Items.Add(item.Name);
            }

            int idxRet = allPool.FindIndex(p => p.Name.Contains("Retinol 0.5%", StringComparison.OrdinalIgnoreCase));
            int idxAha = allPool.FindIndex(p => p.Name.Contains("Glycolic Acid", StringComparison.OrdinalIgnoreCase));
            if (idxRet >= 0) _cmbProductA.SelectedIndex = idxRet;
            else if (_cmbProductA.Items.Count > 0) _cmbProductA.SelectedIndex = 0;

            if (idxAha >= 0) _cmbProductB.SelectedIndex = idxAha;
            else if (_cmbProductB.Items.Count > 1) _cmbProductB.SelectedIndex = 1;
            else if (_cmbProductB.Items.Count > 0) _cmbProductB.SelectedIndex = 0;

            _cmbProductA.SelectedIndexChanged += (_, _) => EvaluatePair();
            _cmbProductB.SelectedIndexChanged += (_, _) => EvaluatePair();

            _btnSetA = SkinMatchTheme.CreatePillButton("Seçileni A Yap", Color.White, SkinMatchTheme.InkDark, 8.5f);
            _btnSetA.Click += (_, _) => SetSelectedAsPairItem(true);

            _btnSetB = SkinMatchTheme.CreatePillButton("Seçileni B Yap", Color.White, SkinMatchTheme.InkDark, 8.5f);
            _btnSetB.Click += (_, _) => SetSelectedAsPairItem(false);

            _lblPairVerdict = new Label { Font = new Font("Segoe UI", 10.2f, FontStyle.Bold), ForeColor = SkinMatchTheme.InkDark, BackColor = Color.Transparent };
            _lblPairAdvice = new Label { Font = new Font("Segoe UI", 9.1f), ForeColor = SkinMatchTheme.InkMuted, BackColor = Color.Transparent };

            _checkerPanel.Controls.AddRange(new Control[]
            {
                _cmbProductA, _cmbProductB, _btnSetA, _btnSetB, _lblPairVerdict, _lblPairAdvice
            });
            _content.Controls.Add(_checkerPanel);

            _grid = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                MultiSelect = false,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(244, 236, 238),
                RowTemplate = { Height = 32 }
            };
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 243, 245);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = SkinMatchTheme.InkMuted;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            _grid.DefaultCellStyle.BackColor = Color.White;
            _grid.DefaultCellStyle.ForeColor = SkinMatchTheme.InkDark;
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 184, 198);
            _grid.DefaultCellStyle.SelectionForeColor = SkinMatchTheme.InkDark;
            _grid.SelectionChanged += (_, _) => { if (!_isBindingGrid) { UpdateSelectedLabel(); RenderDetailPanel(); } };
            _grid.CellDoubleClick += (_, _) =>
            {
                if (_activeTab == "routine") AssignToRoutine(true);
                else if (_activeTab == "conflicts") SetSelectedAsPairItem(true);
                else AddSelectedToCabinet();
            };
            _content.Controls.Add(_grid);

            _bottomCard = new Panel { BackColor = Color.Transparent };
            _bottomCard.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 18, SkinMatchTheme.CardPeach, SkinMatchTheme.BorderSoft);

            _txtDetail = new RichTextBox
            {
                Location = new Point(18, 16),
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = SkinMatchTheme.CardPeach,
                ForeColor = SkinMatchTheme.InkDark,
                Font = new Font("Segoe UI", 9.6f)
            };
            _bottomCard.Controls.Add(_txtDetail);
            _content.Controls.Add(_bottomCard);

            Resize += (_, _) => LayoutPage();
            UpdateProfileBanner();
            EvaluatePair();
        }

        private void AddCustomProduct()
        {
            using var dlg = new CustomProductForm();
            if (dlg.ShowDialog(this) != DialogResult.OK || dlg.CreatedProduct == null) return;

            _cabinet.Add(dlg.CreatedProduct);
            if (dlg.CreatedMeta != null)
                _meta[dlg.CreatedMeta.ProductKey] = dlg.CreatedMeta;

            AppDataStore.SaveCabinet(_username, _cabinet);
            AppDataStoreExtensions.SaveTrackingMeta(_username, _meta);

            _cmbSource.SelectedIndex = 1;
            UpdateProfileBanner();
            ReloadGrid();
            RenderDetailPanel();
        }

        private void UpdateProfileBanner()
        {
            int cClean = _cabinet.Count(p => p.Category == "Temizleyici");
            int cSerum = _cabinet.Count(p => p.Category == "Serum");
            int cCream = _cabinet.Count(p => p.Category == "Krem");
            int cSpf = _cabinet.Count(p => p.Category == "SPF");

            _lblProfileSummary.Text = $"🫧 Kişisel Dolap Profili — @{_username}  •  Cilt Tipi: {SkinTypeLabel(_skinType)}";
            _lblShelfCounts.Text = $"Raflar: Temizleyici ({cClean})  |  Serum ({cSerum})  |  Nemlendirici ({cCream})  |  SPF ({cSpf})  |  Toplam ({_cabinet.Count})";
        }

        private void ApplyTab(string tab)
        {
            _activeTab = tab;

            void StyleTab(Button btn, bool active)
            {
                btn.BackColor = active ? SkinMatchTheme.SageSidebar : Color.White;
                btn.ForeColor = active ? Color.White : SkinMatchTheme.InkDark;
            }

            StyleTab(_btnTabRoutine, tab == "routine");
            StyleTab(_btnTabCabinet, tab == "cabinet");
            StyleTab(_btnTabConflicts, tab == "conflicts");

            _isBindingGrid = true;
            if (tab == "routine")
            {
                _lblTitle.Text = "☀  Bakım Rutinim — Sabah & Akşam Planlayıcı";
                _lblSubtitle.Text = "Dolaptan ürün seç, çift tıkla ya da Sabaha/Akşama Ekle ile rutinini kur.";
                _cmbSource.SelectedIndex = 1;
                _checkerPanel.Visible = false;
                _profileBanner.Visible = false;
            }
            else if (tab == "conflicts")
            {
                _lblTitle.Text = "🧪  İçerik Kontrolü — Doğrudan Uyumluluk Laboratuvarı";
                _lblSubtitle.Text = "İki ürünü kıyasla; skor, çakışma gerekçesi, pH/bariyer riski ve uygulama protokolünü gör.";
                _cmbSource.SelectedIndex = 1;
                _checkerPanel.Visible = true;
                _profileBanner.Visible = false;
            }
            else
            {
                _lblTitle.Text = "◈  Ürün Dolabım & 50 Ürünlük Katalog";
                _lblSubtitle.Text = "Cilt tipine göre raflarını incele; katalogdan seç veya Özel Ürün ile kendi ürününü ekle.";
                _cmbSource.SelectedIndex = 0;
                _checkerPanel.Visible = false;
                _profileBanner.Visible = true;
            }
            _isBindingGrid = false;

            UpdateProfileBanner();
            ReloadGrid();
            EvaluatePair();
            RenderDetailPanel();
            LayoutPage();
        }

        private void LayoutPage()
        {
            if (_content == null) return;

            int pad = 18;
            int w = Math.Max(780, _content.ClientSize.Width - pad * 2);
            int y = 14;

            _headerCard.Bounds = new Rectangle(pad, y, w, 108);
            _btnTabRoutine.Bounds = new Rectangle(20, 66, 156, 32);
            _btnTabCabinet.Bounds = new Rectangle(186, 66, 156, 32);
            _btnTabConflicts.Bounds = new Rectangle(352, 66, 174, 32);
            y += 122;

            if (_profileBanner.Visible)
            {
                _profileBanner.Bounds = new Rectangle(pad, y, w, 72);
                _lblShelfCounts.Width = Math.Max(300, w - 36);
                y += 86;
            }

            _toolbarCard.Bounds = new Rectangle(pad, y, w, 114);
            _cmbSource.Bounds = new Rectangle(16, 16, 180, 32);
            _cmbCategory.Bounds = new Rectangle(206, 16, 150, 32);
            _txtSearch.Bounds = new Rectangle(366, 16, Math.Max(220, w - 384), 32);

            _lblSelectedInfo.Bounds = new Rectangle(16, 62, 230, 36);
            int bx = Math.Max(254, w - 684);
            _btnAddToCabinet.Bounds = new Rectangle(bx, 62, 106, 36);
            _btnAddCustom.Bounds = new Rectangle(bx + 110, 62, 106, 36);
            _btnRemoveFromCabinet.Bounds = new Rectangle(bx + 220, 62, 112, 36);
            _btnAssignMorning.Bounds = new Rectangle(bx + 336, 62, 108, 36);
            _btnAssignEvening.Bounds = new Rectangle(bx + 448, 62, 108, 36);
            _btnRunCheck.Bounds = new Rectangle(bx + 560, 62, 116, 36);
            y += 128;

            if (_checkerPanel.Visible)
            {
                _checkerPanel.Bounds = new Rectangle(pad, y, w, 134);
                int cw = (w - 56) / 2;
                _cmbProductA.Bounds = new Rectangle(18, 14, cw, 30);
                _cmbProductB.Bounds = new Rectangle(36 + cw, 14, cw, 30);

                _lblPairVerdict.Bounds = new Rectangle(18, 50, Math.Max(320, w - 280), 28);
                _lblPairAdvice.Bounds = new Rectangle(18, 78, Math.Max(320, w - 280), 46);

                _btnSetA.Bounds = new Rectangle(w - 246, 58, 112, 34);
                _btnSetB.Bounds = new Rectangle(w - 128, 58, 112, 34);
                y += 148;
            }

            int bottomH = _activeTab == "conflicts" ? 235 : 195;
            int gridH = Math.Max(155, _content.ClientSize.Height - y - bottomH - 36);
            _grid.Bounds = new Rectangle(pad, y, w, gridH);
            y += gridH + 14;

            _bottomCard.Bounds = new Rectangle(pad, y, w, bottomH);
            _txtDetail.Size = new Size(Math.Max(200, w - 36), bottomH - 32);

            _content.Invalidate();
        }

        private void SetSelectedAsPairItem(bool isA)
        {
            var p = GetSelectedProduct();
            if (p == null) return;

            var targetCombo = isA ? _cmbProductA : _cmbProductB;
            int idx = targetCombo.Items.IndexOf(p.Name);
            if (idx >= 0) targetCombo.SelectedIndex = idx;
            EvaluatePair();
        }

        private static HashSet<string> NormalizeActives(Product p)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (p?.ActiveIngredients == null) return set;

            foreach (var raw in p.ActiveIngredients)
            {
                if (string.IsNullOrWhiteSpace(raw)) continue;
                string s = raw.ToLowerInvariant();
                if (s.Contains("retinol") || s.Contains("retinal") || s.Contains("retinoid")) set.Add("RETINOID");
                if (s.Contains("aha") || s.Contains("glycolic") || s.Contains("lactic")) set.Add("AHA");
                if (s.Contains("bha") || s.Contains("salicylic")) set.Add("BHA");
                if (s.Contains("vitamin c") || s.Contains("ascorbic")) set.Add("VIT_C");
                if (s.Contains("niacinamide")) set.Add("NIACINAMIDE");
                if (s.Contains("azelaic")) set.Add("AZELAIC");
                if (s.Contains("benzoyl")) set.Add("BPO");
                if (s.Contains("seramid") || s.Contains("ceramide")) set.Add("CERAMIDE");
                if (s.Contains("hyaluronik") || s.Contains("panthenol") || s.Contains("centella") || s.Contains("gliserin")) set.Add("BARRIER");
                if (s.Contains("spf")) set.Add("SPF");
            }
            return set;
        }

        private static PairAssessment AssessPair(Product a, Product b)
        {
            if (string.Equals(a.Name, b.Name, StringComparison.OrdinalIgnoreCase))
            {
                return new PairAssessment(70, "TEKRAR", $"♻ TEKRAR (%70) — {a.Name}",
                    "Aynı ürün iki kez seçilmiş; katmanlama yerine tek doz yeterlidir.",
                    "Farklı bir aktif veya bariyer ürünü seçerek kıyasla.");
            }

            var setA = NormalizeActives(a);
            var setB = NormalizeActives(b);
            int score = 100;
            var reasons = new List<string>();
            var protocols = new List<string>();
            string level = "UYUMLU";

            bool HasPair(string x, string y) => (setA.Contains(x) && setB.Contains(y)) || (setA.Contains(y) && setB.Contains(x));

            if (HasPair("RETINOID", "AHA") || HasPair("RETINOID", "BHA"))
            {
                score -= 75; level = "KRİTİK";
                reasons.Add("Retinoid + AHA/BHA bariyer hasarı ve yanma riski doğurur.");
                protocols.Add("Farklı akşamlar kullan; araya bariyer kremi koy.");
            }
            if (HasPair("AHA", "BHA"))
            {
                score -= 60; level = "KRİTİK";
                reasons.Add("AHA + BHA çift asit yükü aşırı eksfoliasyon yapar.");
                protocols.Add("Haftada 1-2 akşam tek asit seç.");
            }
            if (HasPair("RETINOID", "VIT_C"))
            {
                score -= 48; if (level != "KRİTİK") level = "ZAMANLAMA";
                reasons.Add("Vitamin C ve Retinoid farklı pH/zaman dilimlerinde çalışır.");
                protocols.Add("Sabah Vitamin C + SPF, akşam Retinoid uygula.");
            }
            if (HasPair("VIT_C", "AHA") || HasPair("VIT_C", "BHA"))
            {
                score -= 40; if (level == "UYUMLU") level = "ORTA";
                reasons.Add("Asit + Vitamin C kümülatif iritasyon yapabilir.");
                protocols.Add("Asidi akşam, Vitamin C'yi sabah tut.");
            }
            var repeated = setA.Intersect(setB)
                .Where(x => x is "RETINOID" or "AHA" or "BHA" or "VIT_C" or "NIACINAMIDE" or "AZELAIC" or "BPO")
                .ToList();
            if (repeated.Count > 0)
            {
                score -= 22 * repeated.Count;
                if (level == "UYUMLU") level = "TEKRAR";
                reasons.Add($"Tekrarlanan aktif: {string.Join(", ", repeated)}.");
                protocols.Add("Tekrarlayan ürünü rutinden çıkar.");
            }

            score = Math.Clamp(score, 10, 100);
            if (reasons.Count == 0)
            {
                reasons.Add("Doğrudan pH veya iritasyon çakışması bulunmadı.");
                protocols.Add("İnce yapıdan kalın yapıya sırala.");
            }

            string icon = level switch { "KRİTİK" => "⛔", "ZAMANLAMA" => "🕒", "ORTA" => "⚠", "TEKRAR" => "♻", _ => "✅" };
            return new PairAssessment(score, level, $"{icon} {level} (%{score} Uyum) — {a.Name} × {b.Name}",
                string.Join(" ", reasons), string.Join(" ", protocols));
        }

        private void EvaluatePair()
        {
            if (_lblPairVerdict == null || _lblPairAdvice == null || _cmbProductA == null || _cmbProductB == null) return;
            var pool = _catalog.Concat(_cabinet).Where(p => p != null).ToList();
            var a = pool.FirstOrDefault(p => p.Name == _cmbProductA.SelectedItem?.ToString());
            var b = pool.FirstOrDefault(p => p.Name == _cmbProductB.SelectedItem?.ToString());
            if (a == null || b == null) return;

            var res = AssessPair(a, b);
            _lblPairVerdict.Text = res.Summary;
            _lblPairAdvice.Text = $"Sebep: {res.Reason}\nÖneri: {res.Protocol}";
        }

        private Product? GetSelectedProduct()
        {
            if (_grid.CurrentRow?.Index is not int idx || idx < 0 || idx >= _filtered.Count) return null;
            return _filtered[idx];
        }

        private void UpdateSelectedLabel()
        {
            var p = GetSelectedProduct();
            _lblSelectedInfo.Text = p == null ? "Seçili ürün: —" : $"Seçili: {p.Name}";
        }

        private void AddSelectedToCabinet()
        {
            var chosen = GetSelectedProduct();
            if (chosen == null) return;

            if (_cabinet.Any(p => p.Name.Equals(chosen.Name, StringComparison.OrdinalIgnoreCase) &&
                               p.Brand.Equals(chosen.Brand, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Bu ürün zaten dolabında ekli.", "SkinMatch", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _cabinet.Add(new Product
            {
                Name = chosen.Name,
                Brand = chosen.Brand,
                Category = chosen.Category,
                ActiveIngredients = (chosen.ActiveIngredients ?? new List<string>()).ToList(),
                ExpirationDate = chosen.ExpirationDate,
                IsApproved = chosen.IsApproved
            });

            AppDataStore.SaveCabinet(_username, _cabinet);
            UpdateProfileBanner();
            ReloadGrid();
            RenderDetailPanel();
        }

        private void RemoveSelectedFromCabinet()
        {
            var target = GetSelectedProduct();
            if (target == null) return;

            var existing = _cabinet.FirstOrDefault(p =>
                p.Name.Equals(target.Name, StringComparison.OrdinalIgnoreCase) &&
                p.Brand.Equals(target.Brand, StringComparison.OrdinalIgnoreCase));
            if (existing == null) return;

            _cabinet.Remove(existing);
            AppDataStore.SaveCabinet(_username, _cabinet);
            UpdateProfileBanner();
            ReloadGrid();
            RenderDetailPanel();
        }

        private void AssignToRoutine(bool morning)
        {
            var p = GetSelectedProduct();
            if (p == null) return;

            string entry = $"{p.Name} — {GetEffectSummary(p)}";
            var list = morning ? _morningRoutine : _eveningRoutine;
            if (!list.Contains(entry)) list.Add(entry);
            RenderDetailPanel();
        }

        private void ReloadGrid()
        {
            string q = _txtSearch.Text.Trim().ToLowerInvariant();
            string cat = _cmbCategory.SelectedItem?.ToString() ?? "Tümü";
            bool useCatalog = _cmbSource.SelectedIndex == 0;

            var source = (useCatalog ? _catalog : _cabinet) ?? new List<Product>();
            _filtered = source.Where(p =>
            {
                if (p == null) return false;
                bool catOk = cat == "Tümü" || p.Category.Equals(cat, StringComparison.OrdinalIgnoreCase);
                bool qOk = string.IsNullOrEmpty(q) ||
                           p.Name.ToLowerInvariant().Contains(q) ||
                           p.Brand.ToLowerInvariant().Contains(q) ||
                           (p.ActiveIngredients ?? new List<string>()).Any(a => a.ToLowerInvariant().Contains(q));
                return catOk && qOk;
            }).ToList();

            _isBindingGrid = true;
            _grid.DataSource = null;
            _grid.DataSource = _filtered.Select(p =>
            {
                _meta.TryGetValue(ProductTrackingHelper.GetKey(p), out var m);
                var exp = ProductTrackingHelper.EvaluateExpiry(p, m);
                string statusIcon = exp.Status switch
                {
                    "Süresi Geçmiş" => "🔴 Süresi Geçmiş",
                    "Yaklaşıyor" => "🟠 Yaklaşıyor",
                    _ => "🟢 Normal"
                };

                return new
                {
                    Sec = "▸",
                    Urun = p.Name,
                    Marka = p.Brand,
                    Kategori = p.Category,
                    Cilt_Uyumu = GetSkinFitNote(p),
                    Durum = statusIcon,
                    SKT = exp.EffectiveExpiry.ToString("dd.MM.yyyy")
                };
            }).ToList();

            if (_grid.Columns.Count > 0 && _grid.Columns[0] != null)
            {
                _grid.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                _grid.Columns[0].Width = 36;
            }
            _isBindingGrid = false;

            _lblModeInfo.Text =
                $"Aktif Ekran:\n{(_activeTab == "routine" ? "Bakım Rutinim" : _activeTab == "conflicts" ? "İçerik Kontrolü" : "Ürün Dolabım")}\n\n" +
                $"Cilt: {SkinTypeLabel(_skinType)}\nDolap: {_cabinet.Count} ürün\nSabah: {_morningRoutine.Count}\nAkşam: {_eveningRoutine.Count}";

            UpdateSelectedLabel();
        }

        private void RenderDetailPanel()
        {
            var selected = GetSelectedProduct();
            if (_activeTab == "routine")
            {
                _txtDetail.Text =
                    "☀ SABAH RUTİNİ:\n" +
                    (_morningRoutine.Count == 0 ? "  • Henüz adım eklenmedi\n" : string.Join("\n", _morningRoutine.Select(x => $"  • {x}")) + "\n\n") +
                    "☾ AKŞAM RUTİNİ:\n" +
                    (_eveningRoutine.Count == 0 ? "  • Henüz adım eklenmedi" : string.Join("\n", _eveningRoutine.Select(x => $"  • {x}")));
                return;
            }

            if (_activeTab == "cabinet" && selected != null)
            {
                _meta.TryGetValue(ProductTrackingHelper.GetKey(selected), out var m);
                var exp = ProductTrackingHelper.EvaluateExpiry(selected, m);
                var recs = ProductTrackingHelper.Recommend(_catalog, _cabinet, _skinType, "nemlendirme", "hafif")
                    .Take(2)
                    .Select(r => $"• {r.Product.Name} (%{r.MatchScore}): {r.Reason}");

                _txtDetail.Text =
                    $"🫧 Seçili Ürün: {selected.Name} ({selected.Brand})  |  Durum: {exp.Status} ({exp.DaysLeft} gün)\n" +
                    $"✨ Cildime Ne Yapıyor? {GetEffectSummary(selected)}\n" +
                    $"♡ {SkinTypeLabel(_skinType)} Cilt Notu: {GetSkinFitNote(selected)}" +
                    (m != null ? $"\n📦 Kalan: %{m.RemainingPercent}  •  Sıklık: {m.UsageFrequency}" : "") +
                    "\n💡 Önerilen Alternatifler:\n" + string.Join("\n", recs);
                return;
            }

            var warnings = ConflictAnalyzer.AnalyzeRoutine(_cabinet, _rules);
            var flagged = new List<string>();
            int pairs = 0, sum = 0;
            for (int i = 0; i < _cabinet.Count; i++)
            {
                for (int j = i + 1; j < _cabinet.Count; j++)
                {
                    pairs++;
                    var r = AssessPair(_cabinet[i], _cabinet[j]);
                    sum += r.Score;
                    if (r.Level != "UYUMLU")
                        flagged.Add($"• [{r.Level} • %{r.Score}] {_cabinet[i].Name} × {_cabinet[j].Name} → {r.Reason}");
                }
            }
            int avg = pairs == 0 ? 100 : (int)Math.Round((double)sum / pairs);
            _txtDetail.Text =
                $"📊 Dolap Uyum Ortalaması: %{avg}  |  Çift: {pairs}\n" +
                (warnings.Count == 0 ? "ℹ Genel kural uyarısı yok.\n" : string.Join("\n", warnings.Select(w => $"⚠ {w}")) + "\n") +
                (flagged.Count == 0 ? "ℹ Dolapta riskli ikili bulunmadı." : string.Join("\n", flagged.Take(6)));
        }
    }
}
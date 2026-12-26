using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using SkinMatch.Models;
using SkinMatch.Services;

namespace SkinMatch
{
    public partial class ExpertPanelForm : Form
    {
        private readonly List<Product> _products;
        private readonly List<ConflictRule> _rules;
        private readonly string _editorName;

        private Panel _sidebar = null!;
        private Button _btnBackup = null!;
        private Button _btnBack = null!;

        private Panel _content = null!;
        private Panel _headerCard = null!;
        private TabControl _tabs = null!;

        private TabPage _tabProducts = null!;
        private TabPage _tabRules = null!;
        private TabPage _tabAudit = null!;

        private DataGridView _gridProducts = null!;
        private DataGridView _gridRules = null!;
        private DataGridView _gridAudit = null!;

        private TextBox _txtName = null!;
        private TextBox _txtBrand = null!;
        private ComboBox _cmbCategory = null!;
        private DateTimePicker _dtpExpiry = null!;
        private TextBox _txtActives = null!;
        private Button _btnAddProduct = null!;
        private Button _btnUpdateProduct = null!;
        private Button _btnApprove = null!;
        private Button _btnUnapprove = null!;

        private TextBox _txtIngA = null!;
        private TextBox _txtIngB = null!;
        private ComboBox _cmbSeverity = null!;
        private TextBox _txtRuleDesc = null!;
        private Button _btnAddRule = null!;

        private Label _lblGuideTitle = null!;
        private TextBox _txtGuideTitle = null!;
        private Label _lblGuideBody = null!;
        private RichTextBox _txtGuideBody = null!;
        private Button _btnPublishGuide = null!;
        private Label _lblGuidesList = null!;
        private ListBox _lstGuides = null!;

        public ExpertPanelForm()
            : this(new List<Product>(), ConflictAnalyzer.GetDefaultRules(), "İnci Gülçiçek")
        {
        }

        public ExpertPanelForm(List<Product> products, List<ConflictRule> rules, string editorName = "İnci Gülçiçek")
        {
            _products = products ?? new List<Product>();
            _rules = rules ?? ConflictAnalyzer.GetDefaultRules();
            _editorName = string.IsNullOrWhiteSpace(editorName) ? "İnci Gülçiçek" : editorName;

            BuildUi();
            RefreshAll();
            LayoutPage();
        }

        private void BuildUi()
        {
            Controls.Clear();
            SkinMatchTheme.StyleForm(this, "SkinMatch — Uzman Editör Paneli");
            ClientSize = new Size(1340, 800);
            MinimumSize = new Size(1020, 660);
            DoubleBuffered = true;

            // Dock sırası: Fill önce, Left sonra
            _content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SkinMatchTheme.BgSoft
            };
            Controls.Add(_content);

            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 228,
                BackColor = SkinMatchTheme.SageSidebar
            };
            Controls.Add(_sidebar);

            _sidebar.Controls.Add(new Label
            {
                Text = "✦ SkinMatch",
                Location = new Point(12, 24),
                Size = new Size(204, 36),
                Font = new Font("Georgia", 16f),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            });

            _sidebar.Controls.Add(new Label
            {
                Text = $"✚ Uzman Paneli\n\nEditör:\n{_editorName}",
                Location = new Point(14, 88),
                Size = new Size(200, 104),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(245, 248, 245),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.TopCenter
            });

            _btnBackup = SkinMatchTheme.CreatePillButton("💾 JSON Yedek Al", SkinMatchTheme.CardPeach, SkinMatchTheme.InkDark, 9f);
            _btnBackup.Size = new Size(196, 42);
            _btnBackup.Click += (_, _) => ExportBackup();
            _sidebar.Controls.Add(_btnBackup);

            _btnBack = SkinMatchTheme.CreatePillButton("← Ana Sayfaya Dön", Color.White, SkinMatchTheme.InkDark, 9f);
            _btnBack.Size = new Size(196, 46);
            _btnBack.Click += (_, _) => Close();
            _sidebar.Controls.Add(_btnBack);

            _headerCard = new Panel { BackColor = Color.Transparent };
            _headerCard.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 16, SkinMatchTheme.CardLavender, SkinMatchTheme.BorderSoft);

            _headerCard.Controls.Add(new Label
            {
                Text = "✚  Uzman Editör Yönetim Merkezi",
                Location = new Point(20, 12),
                Size = new Size(680, 28),
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            });
            _headerCard.Controls.Add(new Label
            {
                Text = "Ürün ekleme/düzenleme, onay yönetimi, çakışma kuralları, bilgilendirme yazıları ve işlem geçmişi.",
                Location = new Point(22, 42),
                Size = new Size(960, 22),
                Font = new Font("Segoe UI", 9.2f),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            });
            _content.Controls.Add(_headerCard);

            _tabs = new TabControl
            {
                Font = new Font("Segoe UI", 9.8f, FontStyle.Bold)
            };

            _tabProducts = new TabPage("◈ Ürün & Onay Yönetimi") { BackColor = SkinMatchTheme.BgSoft };
            BuildProductsTab(_tabProducts);
            _tabs.TabPages.Add(_tabProducts);

            _tabRules = new TabPage("🧪 Çakışma Kuralları") { BackColor = SkinMatchTheme.BgSoft };
            BuildRulesTab(_tabRules);
            _tabs.TabPages.Add(_tabRules);

            _tabAudit = new TabPage("🩺 İşlem Geçmişi & Yazılar") { BackColor = SkinMatchTheme.BgSoft };
            BuildAuditTab(_tabAudit);
            _tabs.TabPages.Add(_tabAudit);

            _content.Controls.Add(_tabs);

            Resize += (_, _) => LayoutPage();
            _tabs.Resize += (_, _) => LayoutTabsContent();
        }

        private void BuildProductsTab(TabPage page)
        {
            _gridProducts = CreateGrid();
            _gridProducts.SelectionChanged += (_, _) => LoadSelectedProductToForm();

            _txtName = new TextBox { PlaceholderText = "Ürün adı", Font = new Font("Segoe UI", 9.5f) };
            _txtBrand = new TextBox { PlaceholderText = "Marka", Font = new Font("Segoe UI", 9.5f) };
            _cmbCategory = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            _cmbCategory.Items.AddRange(new object[] { "Temizleyici", "Tonik", "Serum", "Krem", "SPF", "Göz Kremi", "Maske" });
            _cmbCategory.SelectedIndex = 2;

            _dtpExpiry = new DateTimePicker { Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 9.5f) };
            _txtActives = new TextBox
            {
                PlaceholderText = "Aktif içerikler (virgülle ayır: Niacinamide, Panthenol, Ceramide)",
                Font = new Font("Segoe UI", 9.5f)
            };

            _btnAddProduct = SkinMatchTheme.CreatePillButton("+ Yeni Ürün Ekle", SkinMatchTheme.SageSidebar, Color.White, 9f);
            _btnAddProduct.Click += (_, _) => AddProduct();

            _btnUpdateProduct = SkinMatchTheme.CreatePillButton("✎ Seçileni Güncelle", SkinMatchTheme.CardLavender, SkinMatchTheme.InkDark, 9f);
            _btnUpdateProduct.Click += (_, _) => UpdateProduct();

            _btnApprove = SkinMatchTheme.CreatePillButton("✓ Seçili Ürünü Onayla", SkinMatchTheme.CardSage, SkinMatchTheme.InkDark, 9f);
            _btnApprove.Click += (_, _) => SetApproval(true);

            _btnUnapprove = SkinMatchTheme.CreatePillButton("✕ Onayı Kaldır", SkinMatchTheme.CardRose, SkinMatchTheme.InkDark, 9f);
            _btnUnapprove.Click += (_, _) => SetApproval(false);

            page.Controls.AddRange(new Control[]
            {
                _gridProducts, _txtName, _txtBrand, _cmbCategory, _dtpExpiry, _txtActives,
                _btnAddProduct, _btnUpdateProduct, _btnApprove, _btnUnapprove
            });
        }

        private void BuildRulesTab(TabPage page)
        {
            _txtIngA = new TextBox { PlaceholderText = "İçerik A (örn. Retinol)", Font = new Font("Segoe UI", 9.5f) };
            _txtIngB = new TextBox { PlaceholderText = "İçerik B (örn. AHA)", Font = new Font("Segoe UI", 9.5f) };
            _cmbSeverity = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            _cmbSeverity.Items.AddRange(new object[] { "Yuksek", "Orta", "Dusuk" });
            _cmbSeverity.SelectedIndex = 0;

            _txtRuleDesc = new TextBox { PlaceholderText = "Uyarı / çakışma açıklaması", Font = new Font("Segoe UI", 9.5f) };

            _btnAddRule = SkinMatchTheme.CreatePillButton("+ Kural Ekle", SkinMatchTheme.SageSidebar, Color.White, 9f);
            _btnAddRule.Click += (_, _) => AddRule();

            _gridRules = CreateGrid();

            page.Controls.AddRange(new Control[]
            {
                _txtIngA, _txtIngB, _cmbSeverity, _txtRuleDesc, _btnAddRule, _gridRules
            });
        }

        private void BuildAuditTab(TabPage page)
        {
            _gridAudit = CreateGrid();

            _lblGuideTitle = new Label
            {
                Text = "Bilgilendirme Yazısı Başlığı",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            };
            _txtGuideTitle = new TextBox
            {
                PlaceholderText = "Örn. Retinoid + Bariyer Kremi Kullanım Notu",
                Font = new Font("Segoe UI", 9.5f)
            };

            _lblGuideBody = new Label
            {
                Text = "Kısa Bilgilendirme Metni",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            };
            _txtGuideBody = new RichTextBox
            {
                BackColor = Color.White,
                ForeColor = SkinMatchTheme.InkDark,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f)
            };

            _btnPublishGuide = SkinMatchTheme.CreatePillButton("✓ Yazı Yayımla", SkinMatchTheme.SageSidebar, Color.White, 9f);
            _btnPublishGuide.Click += (_, _) => PublishGuide();

            _lblGuidesList = new Label
            {
                Text = "Yayımlanan Yazılar",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };
            _lstGuides = new ListBox
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.4f)
            };

            page.Controls.AddRange(new Control[]
            {
                _gridAudit, _lblGuideTitle, _txtGuideTitle, _lblGuideBody, _txtGuideBody,
                _btnPublishGuide, _lblGuidesList, _lstGuides
            });
        }

        private void LayoutPage()
        {
            if (_content == null || _headerCard == null || _tabs == null || _sidebar == null) return;

            int sh = _sidebar.ClientSize.Height;
            _btnBack.Bounds = new Rectangle(16, Math.Max(260, sh - 62), _sidebar.Width - 32, 46);
            _btnBackup.Bounds = new Rectangle(16, _btnBack.Top - 54, _sidebar.Width - 32, 42);

            int pad = 16;
            int cw = Math.Max(740, _content.ClientSize.Width - pad * 2);
            int ch = Math.Max(480, _content.ClientSize.Height - pad * 2);

            _headerCard.Bounds = new Rectangle(pad, pad, cw, 74);
            _tabs.Bounds = new Rectangle(pad, pad + 88, cw, Math.Max(360, ch - 88));

            LayoutTabsContent();
            _content.Invalidate();
        }

        private void LayoutTabsContent()
        {
            if (_tabs == null || _tabs.TabPages.Count < 3) return;

            int pad = 16;
            int innerW = Math.Max(680, _tabs.ClientSize.Width - pad * 2);
            int innerH = Math.Max(320, _tabs.ClientSize.Height - pad * 2);

            // Sekme 1: Ürün & Onay
            int formBlockH = 148;
            int prodGridH = Math.Max(150, innerH - formBlockH - 12);
            _gridProducts.Bounds = new Rectangle(pad, pad, innerW, prodGridH);

            int y = pad + prodGridH + 14;
            int gap = 10;
            int expW = 145;
            int catW = 145;
            int remRow1 = Math.Max(260, innerW - expW - catW - gap * 3);
            int nameW = (int)(remRow1 * 0.56);
            int brandW = Math.Max(120, remRow1 - nameW);

            _txtName.Bounds = new Rectangle(pad, y, nameW, 30);
            _txtBrand.Bounds = new Rectangle(_txtName.Right + gap, y, brandW, 30);
            _cmbCategory.Bounds = new Rectangle(_txtBrand.Right + gap, y, catW, 30);
            _dtpExpiry.Bounds = new Rectangle(_cmbCategory.Right + gap, y, expW, 30);

            y += 40;
            _txtActives.Bounds = new Rectangle(pad, y, innerW, 30);

            y += 42;
            int btnGap = 10;
            int btnW = Math.Max(140, (innerW - btnGap * 3) / 4);
            _btnAddProduct.Bounds = new Rectangle(pad, y, btnW, 38);
            _btnUpdateProduct.Bounds = new Rectangle(pad + (btnW + btnGap), y, btnW, 38);
            _btnApprove.Bounds = new Rectangle(pad + (btnW + btnGap) * 2, y, btnW, 38);
            _btnUnapprove.Bounds = new Rectangle(pad + (btnW + btnGap) * 3, y, innerW - (btnW + btnGap) * 3, 38);

            // Sekme 2: Kurallar
            int rGap = 10;
            int sevW = 140;
            int btnRuleW = 150;
            int ingW = Math.Max(160, (innerW - sevW - rGap * 2) / 2);

            _txtIngA.Bounds = new Rectangle(pad, pad, ingW, 30);
            _txtIngB.Bounds = new Rectangle(_txtIngA.Right + rGap, pad, ingW, 30);
            _cmbSeverity.Bounds = new Rectangle(_txtIngB.Right + rGap, pad, sevW, 30);

            int rRow2 = pad + 40;
            _txtRuleDesc.Bounds = new Rectangle(pad, rRow2, Math.Max(260, innerW - btnRuleW - rGap), 32);
            _btnAddRule.Bounds = new Rectangle(_txtRuleDesc.Right + rGap, rRow2 - 1, btnRuleW, 34);

            int rGridTop = rRow2 + 46;
            _gridRules.Bounds = new Rectangle(pad, rGridTop, innerW, Math.Max(160, innerH - rGridTop));

            // Sekme 3: İşlem Geçmişi & Yazılar
            int auditGridH = Math.Max(150, (int)(innerH * 0.36));
            _gridAudit.Bounds = new Rectangle(pad, pad, innerW, auditGridH);

            int lowTop = pad + auditGridH + 16;
            int lowH = Math.Max(190, innerH - lowTop);
            int colGap = 16;
            int leftW = Math.Max(340, (int)(innerW * 0.58));
            int rightW = Math.Max(220, innerW - leftW - colGap);

            _lblGuideTitle.Bounds = new Rectangle(pad, lowTop, leftW, 20);
            _txtGuideTitle.Bounds = new Rectangle(pad, lowTop + 22, leftW, 30);
            _lblGuideBody.Bounds = new Rectangle(pad, lowTop + 60, leftW, 20);
            int bodyH = Math.Max(90, lowH - 134);
            _txtGuideBody.Bounds = new Rectangle(pad, lowTop + 82, leftW, bodyH);
            _btnPublishGuide.Bounds = new Rectangle(pad, lowTop + 82 + bodyH + 10, 165, 38);

            int rightX = pad + leftW + colGap;
            _lblGuidesList.Bounds = new Rectangle(rightX, lowTop, rightW, 24);
            _lstGuides.Bounds = new Rectangle(rightX, lowTop + 28, rightW, Math.Max(130, lowH - 28));
        }

        private static DataGridView CreateGrid() => new()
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
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(250, 243, 245),
                ForeColor = SkinMatchTheme.InkMuted,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            },
            DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = SkinMatchTheme.InkDark,
                SelectionBackColor = SkinMatchTheme.CardRose,
                SelectionForeColor = SkinMatchTheme.InkDark
            },
            GridColor = Color.FromArgb(244, 236, 238),
            RowTemplate = { Height = 30 }
        };

        private Product? SelectedProduct()
        {
            if (_gridProducts.CurrentRow?.Index is not int i || i < 0 || i >= _products.Count) return null;
            return _products[i];
        }

        private void LoadSelectedProductToForm()
        {
            var p = SelectedProduct();
            if (p == null) return;
            _txtName.Text = p.Name;
            _txtBrand.Text = p.Brand;
            int idx = _cmbCategory.Items.IndexOf(p.Category);
            _cmbCategory.SelectedIndex = idx >= 0 ? idx : 0;
            _dtpExpiry.Value = p.ExpirationDate == default ? DateTime.Today.AddMonths(12) : p.ExpirationDate;
            _txtActives.Text = string.Join(", ", p.ActiveIngredients ?? new List<string>());
        }

        private void AddProduct()
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text) || string.IsNullOrWhiteSpace(_txtBrand.Text)) return;
            var p = new Product
            {
                Name = _txtName.Text.Trim(),
                Brand = _txtBrand.Text.Trim(),
                Category = _cmbCategory.SelectedItem?.ToString() ?? "Serum",
                ExpirationDate = _dtpExpiry.Value.Date,
                ActiveIngredients = ParseActives(_txtActives.Text),
                IsApproved = true
            };
            _products.Add(p);
            ExpertAuditService.LogAction("Ürün Eklendi", $"{p.Name} ({p.Brand})", _editorName);
            RefreshAll();
        }

        private void UpdateProduct()
        {
            var p = SelectedProduct();
            if (p == null) return;
            p.Name = string.IsNullOrWhiteSpace(_txtName.Text) ? p.Name : _txtName.Text.Trim();
            p.Brand = string.IsNullOrWhiteSpace(_txtBrand.Text) ? p.Brand : _txtBrand.Text.Trim();
            p.Category = _cmbCategory.SelectedItem?.ToString() ?? p.Category;
            p.ExpirationDate = _dtpExpiry.Value.Date;
            p.ActiveIngredients = ParseActives(_txtActives.Text);
            ExpertAuditService.LogAction("Ürün Güncellendi", $"{p.Name} içerik/bilgi güncellendi", _editorName);
            RefreshAll();
        }

        private void SetApproval(bool approved)
        {
            var p = SelectedProduct();
            if (p == null) return;
            p.IsApproved = approved;
            ExpertAuditService.LogAction(approved ? "Ürün Onaylandı" : "Onay Kaldırıldı", p.Name, _editorName);
            RefreshAll();
        }

        private static string GetRuleProp(ConflictRule r, params string[] names)
        {
            var t = r.GetType();
            foreach (var name in names)
            {
                var prop = t.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (prop != null)
                {
                    var val = prop.GetValue(r);
                    if (val != null) return val.ToString() ?? "";
                }
            }
            return "";
        }

        private static void SetRuleProp(ConflictRule r, object? value, params string[] names)
        {
            var t = r.GetType();
            foreach (var name in names)
            {
                var prop = t.GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (prop != null && prop.CanWrite)
                {
                    try
                    {
                        if (prop.PropertyType.IsEnum && value is string s)
                        {
                            var parsed = Enum.Parse(prop.PropertyType, s, true);
                            prop.SetValue(r, parsed);
                            return;
                        }
                        if (prop.PropertyType == typeof(string))
                        {
                            prop.SetValue(r, value?.ToString() ?? "");
                            return;
                        }
                        prop.SetValue(r, value);
                        return;
                    }
                    catch { }
                }
            }
        }

        private void AddRule()
        {
            string ingA = _txtIngA.Text.Trim();
            string ingB = _txtIngB.Text.Trim();
            if (string.IsNullOrWhiteSpace(ingA) || string.IsNullOrWhiteSpace(ingB)) return;

            string sevText = _cmbSeverity.SelectedItem?.ToString() ?? "Yuksek";
            string desc = string.IsNullOrWhiteSpace(_txtRuleDesc.Text) ? "Aktif içerik uyarısı" : _txtRuleDesc.Text.Trim();

            var rule = new ConflictRule();
            SetRuleProp(rule, ingA, "IngredientA", "Ingredient1", "ActiveA", "ItemA");
            SetRuleProp(rule, ingB, "IngredientB", "Ingredient2", "ActiveB", "ItemB");
            SetRuleProp(rule, sevText, "Severity", "Level", "RiskLevel");
            SetRuleProp(rule, desc, "Description", "Reason", "Message", "Advice");

            _rules.Add(rule);
            ExpertAuditService.LogAction("Kural Eklendi", $"{ingA} × {ingB}", _editorName);
            _txtIngA.Clear();
            _txtIngB.Clear();
            _txtRuleDesc.Clear();
            RefreshAll();
        }

        private void PublishGuide()
        {
            if (string.IsNullOrWhiteSpace(_txtGuideTitle.Text) || string.IsNullOrWhiteSpace(_txtGuideBody.Text)) return;
            ExpertAuditService.PublishGuide(_txtGuideTitle.Text, _txtGuideBody.Text);
            _txtGuideTitle.Clear();
            _txtGuideBody.Clear();
            RefreshAll();
        }

        private void ExportBackup()
        {
            var repo = new JsonSkinMatchRepository();
            string path = repo.ExportBackupBundle("inci");
            ExpertAuditService.LogAction("JSON Yedek Alındı", path, _editorName);
            RefreshAll();
            MessageBox.Show($"Yedek oluşturuldu:\n{path}", "SkinMatch", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static List<string> ParseActives(string raw) =>
            raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
               .Distinct(StringComparer.OrdinalIgnoreCase)
               .ToList();

        private void RefreshAll()
        {
            _gridProducts.DataSource = null;
            _gridProducts.DataSource = _products.Select(p => new
            {
                Urun = p.Name,
                Marka = p.Brand,
                Kategori = p.Category,
                Aktifler = string.Join(", ", p.ActiveIngredients ?? new List<string>()),
                SKT = p.ExpirationDate.ToString("dd.MM.yyyy"),
                Onay = p.IsApproved ? "Onaylı" : "Beklemede"
            }).ToList();

            _gridRules.DataSource = null;
            _gridRules.DataSource = _rules.Select(r => new
            {
                Icerik_A = GetRuleProp(r, "IngredientA", "Ingredient1", "ActiveA", "ItemA"),
                Icerik_B = GetRuleProp(r, "IngredientB", "Ingredient2", "ActiveB", "ItemB"),
                Seviye = GetRuleProp(r, "Severity", "Level", "RiskLevel"),
                Aciklama = GetRuleProp(r, "Description", "Reason", "Message", "Advice")
            }).ToList();

            var audit = ExpertAuditService.LoadAudit();
            _gridAudit.DataSource = null;
            _gridAudit.DataSource = audit.Select(a => new
            {
                Islem = a.Action,
                Aciklama = a.Description,
                Yetkili = a.Editor,
                Tarih = a.Timestamp.ToString("dd.MM.yyyy HH:mm")
            }).ToList();

            _lstGuides.Items.Clear();
            foreach (var g in ExpertAuditService.LoadGuides())
                _lstGuides.Items.Add($"• {g.Title} ({g.PublishedAt:dd.MM.yyyy})");
        }
    }
}
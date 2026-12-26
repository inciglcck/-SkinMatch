using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using SkinMatch.Models;

namespace SkinMatch
{
    public class SkinDiaryEntry
    {
        public string DateKey { get; set; } = "";
        public string Mood { get; set; } = "Sakin";
        public bool Dryness { get; set; }
        public bool Oiliness { get; set; }
        public bool Redness { get; set; }
        public bool RoutineCompleted { get; set; }
        public string Note { get; set; } = "";
    }

    public class WeeklyRoutineState
    {
        public Dictionary<string, bool> MorningDone { get; set; } = new();
        public Dictionary<string, bool> EveningDone { get; set; } = new();
    }

    public class SkinDiaryForm : Form
    {
        private readonly string _username;
        private readonly SkinType _skinType;
        private readonly List<Product> _cabinet;

        private readonly List<SkinDiaryEntry> _entries = new();
        private WeeklyRoutineState _weeklyState = new();

        private readonly MonthCalendar _calendar = new();
        private readonly ComboBox _cmbMood = new();
        private readonly CheckBox _chkDryness = new();
        private readonly CheckBox _chkOiliness = new();
        private readonly CheckBox _chkRedness = new();
        private readonly CheckBox _chkRoutineDone = new();
        private readonly TextBox _txtNote = new();
        private readonly RichTextBox _txtSummary = new();
        private readonly DataGridView _weeklyGrid = new();
        private readonly Label _lblCompletionRate = new();

        private Panel _content = null!;
        private Panel _diaryCard = null!;
        private Panel _weekCard = null!;
        private Label _lblMoodTitle = null!;
        private Button _btnSaveDay = null!;
        private Label _lblWeekTitle = null!;

        private static readonly string[] Days =
            { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };

        private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

        public SkinDiaryForm(string username, SkinType skinType, List<Product> cabinet)
        {
            _username = string.IsNullOrWhiteSpace(username) ? "inci" : username.Trim().ToLowerInvariant();
            _skinType = skinType;
            _cabinet = cabinet ?? new List<Product>();

            LoadState();
            BuildUi();
            LoadSelectedDateEntry();
            BindWeeklyGrid();
            RefreshSummary();
            LayoutCards();
        }

        private string DataDir => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SkinMatch");

        private string SafeUser => string.Concat(_username
            .Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'));

        private string DiaryPath => Path.Combine(DataDir, $"diary_{SafeUser}.json");
        private string WeeklyPath => Path.Combine(DataDir, $"weekly_{SafeUser}.json");

        private void LoadState()
        {
            Directory.CreateDirectory(DataDir);

            if (File.Exists(DiaryPath))
            {
                try
                {
                    var loaded = JsonSerializer.Deserialize<List<SkinDiaryEntry>>(File.ReadAllText(DiaryPath));
                    if (loaded != null) _entries.AddRange(loaded);
                }
                catch { }
            }

            if (File.Exists(WeeklyPath))
            {
                try
                {
                    var loaded = JsonSerializer.Deserialize<WeeklyRoutineState>(File.ReadAllText(WeeklyPath));
                    if (loaded != null) _weeklyState = loaded;
                }
                catch { }
            }

            foreach (var d in Days)
            {
                _weeklyState.MorningDone.TryAdd(d, d is "Pazartesi" or "Salı" or "Çarşamba");
                _weeklyState.EveningDone.TryAdd(d, d is "Pazartesi" or "Salı");
            }
        }

        private void SaveState()
        {
            Directory.CreateDirectory(DataDir);
            File.WriteAllText(DiaryPath, JsonSerializer.Serialize(_entries, JsonOpts));
            File.WriteAllText(WeeklyPath, JsonSerializer.Serialize(_weeklyState, JsonOpts));
        }

        private void BuildUi()
        {
            Controls.Clear();
            SkinMatchTheme.StyleForm(this, "SkinMatch — Cilt Günlüğü & Haftalık Bakım Takvimi");
            ClientSize = new Size(1340, 800);
            DoubleBuffered = true;

            // Dock sırası kritik: Fill önce, Left sonra
            _content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SkinMatchTheme.BgSoft,
                AutoScroll = true
            };
            Controls.Add(_content);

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
                Location = new Point(14, 84),
                Size = new Size(196, 82),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(245, 248, 245),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.TopCenter
            });

            var btnExport = SkinMatchTheme.CreatePillButton("📄 TXT Rapor Al", SkinMatchTheme.CardPeach, SkinMatchTheme.InkDark, 9f);
            btnExport.Location = new Point(18, 650);
            btnExport.Size = new Size(188, 42);
            btnExport.Click += (_, _) => ExportReport();
            sidebar.Controls.Add(btnExport);

            var btnClose = SkinMatchTheme.CreatePillButton("← Ana Sayfaya Dön", Color.White, SkinMatchTheme.InkDark, 9f);
            btnClose.Location = new Point(18, 718);
            btnClose.Size = new Size(188, 46);
            btnClose.Click += (_, _) => Close();
            sidebar.Controls.Add(btnClose);

            // Üst Günlük Kartı
            _diaryCard = new Panel
            {
                Location = new Point(18, 16),
                Size = new Size(1060, 330),
                BackColor = Color.Transparent
            };
            _diaryCard.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 18, Color.White, SkinMatchTheme.BorderSoft);

            _diaryCard.Controls.Add(new Label
            {
                Text = "🫧  Kişisel Cilt Günlüğü (Gün Seç & Kaydet)",
                Location = new Point(18, 14),
                Size = new Size(560, 26),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            });

            _calendar.Location = new Point(18, 52);
            _calendar.MaxSelectionCount = 1;
            _calendar.DateSelected += (_, _) => LoadSelectedDateEntry();
            _diaryCard.Controls.Add(_calendar);

            _lblMoodTitle = new Label
            {
                Text = "Bugün cildim nasıl?",
                Location = new Point(295, 56),
                Size = new Size(155, 24),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };

            _cmbMood.Location = new Point(455, 54);
            _cmbMood.Size = new Size(210, 28);
            _cmbMood.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbMood.Items.AddRange(new object[] { "Sakin", "Gergin", "Kızarık", "Sivilceli", "Parlak" });
            _cmbMood.SelectedIndex = 0;

            _chkDryness.Text = "Kuruluk var";
            _chkDryness.Location = new Point(295, 96);
            _chkDryness.Size = new Size(120, 26);

            _chkOiliness.Text = "Yağlanma var";
            _chkOiliness.Location = new Point(425, 96);
            _chkOiliness.Size = new Size(130, 26);

            _chkRedness.Text = "Kızarıklık / Hassasiyet";
            _chkRedness.Location = new Point(565, 96);
            _chkRedness.Size = new Size(210, 26);

            _chkRoutineDone.Text = "Bugün bakım rutinimi tamamladım";
            _chkRoutineDone.Location = new Point(295, 128);
            _chkRoutineDone.Size = new Size(340, 26);
            _chkRoutineDone.Font = new Font("Segoe UI", 9.3f, FontStyle.Bold);

            _txtNote.Location = new Point(295, 162);
            _txtNote.Size = new Size(740, 92);
            _txtNote.Multiline = true;
            _txtNote.BackColor = Color.FromArgb(252, 249, 250);
            _txtNote.PlaceholderText = "Kısa not (ör. Akşam bariyer kremi kullandım, sabah SPF tazeledim)...";

            _btnSaveDay = SkinMatchTheme.CreatePillButton("✓ Günü Kaydet", SkinMatchTheme.SageSidebar, Color.White, 9.5f);
            _btnSaveDay.Location = new Point(295, 266);
            _btnSaveDay.Size = new Size(170, 42);
            _btnSaveDay.Click += (_, _) => SaveSelectedDateEntry();

            _diaryCard.Controls.AddRange(new Control[]
            {
                _lblMoodTitle, _cmbMood, _chkDryness, _chkOiliness, _chkRedness,
                _chkRoutineDone, _txtNote, _btnSaveDay
            });
            _content.Controls.Add(_diaryCard);

            // Alt Haftalık Bakım Takvimi
            _weekCard = new Panel
            {
                Location = new Point(18, 362),
                Size = new Size(1060, 405),
                BackColor = Color.Transparent
            };
            _weekCard.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 18, SkinMatchTheme.CardRose, SkinMatchTheme.BorderSoft);

            _lblWeekTitle = new Label
            {
                Text = "📅  Haftalık Bakım Takvimi (Sabah / Akşam Tamamlama)",
                Location = new Point(18, 14),
                Size = new Size(560, 26),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            };

            _lblCompletionRate.Location = new Point(720, 14);
            _lblCompletionRate.Size = new Size(320, 26);
            _lblCompletionRate.Font = new Font("Segoe UI", 10.2f, FontStyle.Bold);
            _lblCompletionRate.ForeColor = SkinMatchTheme.InkDark;
            _lblCompletionRate.BackColor = Color.Transparent;
            _lblCompletionRate.TextAlign = ContentAlignment.MiddleRight;
            _weekCard.Controls.AddRange(new Control[] { _lblWeekTitle, _lblCompletionRate });

            _weeklyGrid.Location = new Point(18, 48);
            _weeklyGrid.Size = new Size(1024, 255);
            _weeklyGrid.BackgroundColor = Color.White;
            _weeklyGrid.BorderStyle = BorderStyle.None;
            _weeklyGrid.AllowUserToAddRows = false;
            _weeklyGrid.RowHeadersVisible = false;
            _weeklyGrid.EnableHeadersVisualStyles = false;
            _weeklyGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 243, 245);
            _weeklyGrid.ColumnHeadersDefaultCellStyle.ForeColor = SkinMatchTheme.InkMuted;
            _weeklyGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.2f, FontStyle.Bold);
            _weeklyGrid.DefaultCellStyle.BackColor = Color.White;
            _weeklyGrid.DefaultCellStyle.ForeColor = SkinMatchTheme.InkDark;
            _weeklyGrid.DefaultCellStyle.SelectionBackColor = SkinMatchTheme.CardRose;
            _weeklyGrid.DefaultCellStyle.SelectionForeColor = SkinMatchTheme.InkDark;
            _weeklyGrid.RowTemplate.Height = 31;
            _weeklyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _weeklyGrid.CurrentCellDirtyStateChanged += (_, _) =>
            {
                if (_weeklyGrid.IsCurrentCellDirty)
                    _weeklyGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            _weeklyGrid.CellValueChanged += (_, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= Days.Length) return;
                string day = Days[e.RowIndex];
                _weeklyState.MorningDone[day] = Convert.ToBoolean(_weeklyGrid.Rows[e.RowIndex].Cells[1].Value);
                _weeklyState.EveningDone[day] = Convert.ToBoolean(_weeklyGrid.Rows[e.RowIndex].Cells[2].Value);
                SaveState();
                RefreshSummary();
            };

            _weeklyGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Gün", ReadOnly = true, FillWeight = 90 });
            _weeklyGrid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "☀ Sabah Rutini", FillWeight = 95 });
            _weeklyGrid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "☾ Akşam Rutini", FillWeight = 95 });
            _weeklyGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Önerilen Adımlar", ReadOnly = true, FillWeight = 220 });
            _weekCard.Controls.Add(_weeklyGrid);

            _txtSummary.Location = new Point(18, 315);
            _txtSummary.Size = new Size(1024, 72);
            _txtSummary.ReadOnly = true;
            _txtSummary.BorderStyle = BorderStyle.None;
            _txtSummary.BackColor = SkinMatchTheme.CardPeach;
            _txtSummary.ForeColor = SkinMatchTheme.InkDark;
            _txtSummary.Font = new Font("Segoe UI", 9.4f);
            _weekCard.Controls.Add(_txtSummary);

            _content.Controls.Add(_weekCard);
            Resize += (_, _) => LayoutCards();
        }

        private void LayoutCards()
        {
            if (_content == null || _diaryCard == null || _weekCard == null) return;

            int pad = 18;
            int w = Math.Max(780, _content.ClientSize.Width - pad * 2);

            _diaryCard.Bounds = new Rectangle(pad, 16, w, 332);
            int fx = Math.Max(275, _calendar.Right + 24);
            _lblMoodTitle.Location = new Point(fx, 56);
            _cmbMood.Location = new Point(fx + 160, 54);
            _chkDryness.Location = new Point(fx, 96);
            _chkOiliness.Location = new Point(fx + 130, 96);
            _chkRedness.Location = new Point(fx + 270, 96);
            _chkRoutineDone.Location = new Point(fx, 128);
            _txtNote.Bounds = new Rectangle(fx, 162, Math.Max(240, w - fx - 20), 92);
            _btnSaveDay.Location = new Point(fx, 266);

            _weekCard.Bounds = new Rectangle(pad, 364, w, Math.Max(360, _content.ClientSize.Height - 382));
            _lblCompletionRate.Bounds = new Rectangle(w - 340, 14, 322, 26);
            int gridH = Math.Max(190, _weekCard.Height - 142);
            _weeklyGrid.Bounds = new Rectangle(18, 48, w - 36, gridH);
            _txtSummary.Bounds = new Rectangle(18, 48 + gridH + 12, w - 36, 72);

            _content.Invalidate();
        }

        private string SelectedKey => _calendar.SelectionStart.ToString("yyyy-MM-dd");

        private void LoadSelectedDateEntry()
        {
            var entry = _entries.FirstOrDefault(e => e.DateKey == SelectedKey);
            if (entry == null)
            {
                _cmbMood.SelectedIndex = 0;
                _chkDryness.Checked = false;
                _chkOiliness.Checked = false;
                _chkRedness.Checked = false;
                _chkRoutineDone.Checked = false;
                _txtNote.Text = "";
                return;
            }

            int idx = _cmbMood.Items.IndexOf(entry.Mood);
            _cmbMood.SelectedIndex = idx >= 0 ? idx : 0;
            _chkDryness.Checked = entry.Dryness;
            _chkOiliness.Checked = entry.Oiliness;
            _chkRedness.Checked = entry.Redness;
            _chkRoutineDone.Checked = entry.RoutineCompleted;
            _txtNote.Text = entry.Note;
        }

        private void SaveSelectedDateEntry()
        {
            var existing = _entries.FirstOrDefault(e => e.DateKey == SelectedKey);
            if (existing == null)
            {
                existing = new SkinDiaryEntry { DateKey = SelectedKey };
                _entries.Add(existing);
            }

            existing.Mood = _cmbMood.SelectedItem?.ToString() ?? "Sakin";
            existing.Dryness = _chkDryness.Checked;
            existing.Oiliness = _chkOiliness.Checked;
            existing.Redness = _chkRedness.Checked;
            existing.RoutineCompleted = _chkRoutineDone.Checked;
            existing.Note = _txtNote.Text.Trim();

            SaveState();
            RefreshSummary();
            MessageBox.Show($"{SelectedKey} günlük kaydı kaydedildi.", "SkinMatch", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BindWeeklyGrid()
        {
            _weeklyGrid.Rows.Clear();
            foreach (var day in Days)
            {
                string steps = day is "Çarşamba" or "Cumartesi"
                    ? "Temizleme + Nazik Eksfoliasyon / Nem"
                    : "Temizleme + Aktif/Bariyer + SPF";
                _weeklyGrid.Rows.Add(
                    day,
                    _weeklyState.MorningDone.GetValueOrDefault(day),
                    _weeklyState.EveningDone.GetValueOrDefault(day),
                    steps);
            }
        }

        private void RefreshSummary()
        {
            int totalSlots = Days.Length * 2;
            int doneSlots = Days.Sum(d =>
                (_weeklyState.MorningDone.GetValueOrDefault(d) ? 1 : 0) +
                (_weeklyState.EveningDone.GetValueOrDefault(d) ? 1 : 0));

            int rate = (int)Math.Round(doneSlots * 100.0 / totalSlots);
            _lblCompletionRate.Text = $"Haftalık Tamamlama: %{rate} ({doneSlots}/{totalSlots})";

            int dryDays = _entries.Count(e => e.Dryness);
            int oilDays = _entries.Count(e => e.Oiliness);
            int redDays = _entries.Count(e => e.Redness);

            _txtSummary.Text =
                $"Kayıtlı Gün: {_entries.Count}  |  Kuruluk: {dryDays} gün  |  Yağlanma: {oilDays} gün  |  Kızarıklık: {redDays} gün\n" +
                $"Son Not: {(_entries.LastOrDefault()?.Note is { Length: > 0 } n ? n : "Henüz not eklenmedi.")}";
        }

        private void ExportReport()
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"SkinMatch_Rapor_{_username}_{DateTime.Today:yyyyMMdd}.txt"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            var sb = new StringBuilder();
            sb.AppendLine($"SKINMATCH KİŞİSEL RAPOR — @{_username} ({_skinType})");
            sb.AppendLine($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Dolaptaki Ürün Sayısı: {_cabinet.Count}");
            sb.AppendLine();
            sb.AppendLine("--- DOLAP ---");
            foreach (var p in _cabinet)
                sb.AppendLine($"• {p.Name} ({p.Brand}) — {p.Category} — SKT: {p.ExpirationDate:dd.MM.yyyy}");
            sb.AppendLine();
            sb.AppendLine("--- CİLT GÜNLÜĞÜ ---");
            foreach (var e in _entries.OrderByDescending(x => x.DateKey).Take(15))
                sb.AppendLine($"• {e.DateKey}: {e.Mood} | Kuruluk:{e.Dryness} | Rutin:{e.RoutineCompleted} | {e.Note}");

            File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Rapor başarıyla kaydedildi.", "SkinMatch", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}  
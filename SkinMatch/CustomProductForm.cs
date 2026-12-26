using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SkinMatch.Models;

namespace SkinMatch
{
    public class CustomProductForm : Form
    {
        private readonly TextBox _txtName = new();
        private readonly TextBox _txtBrand = new();
        private readonly ComboBox _cmbCategory = new();
        private readonly TextBox _txtActives = new();
        private readonly DateTimePicker _dtpExpiry = new();
        private readonly CheckBox _chkOpened = new();
        private readonly DateTimePicker _dtpOpened = new();
        private readonly NumericUpDown _numPao = new();
        private readonly TrackBar _trkRemaining = new();
        private readonly ComboBox _cmbFreq = new();
        private readonly TextBox _txtNotes = new();

        public Product? CreatedProduct { get; private set; }
        public ProductTrackingMeta? CreatedMeta { get; private set; }

        public CustomProductForm()
        {
            SkinMatchTheme.StyleForm(this, "SkinMatch — Kendi Ürününü Ekle");
            ClientSize = new Size(520, 560);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            int y = 18;
            AddField("Ürün Adı", _txtName, ref y);
            _txtName.PlaceholderText = "Örn. Bariyer Onarıcı Krem";

            AddField("Marka", _txtBrand, ref y);
            _txtBrand.PlaceholderText = "Örn. Yerli Eczane Markası";

            AddField("Kategori", _cmbCategory, ref y);
            _cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbCategory.Items.AddRange(new object[] { "Temizleyici", "Tonik", "Serum", "Krem", "SPF", "Göz Kremi", "Maske" });
            _cmbCategory.SelectedIndex = 3;

            AddField("Aktif İçerikler (virgülle)", _txtActives, ref y);
            _txtActives.PlaceholderText = "Örn. Seramid, Panthenol, Hyaluronik Asit";

            AddField("Son Kullanma Tarihi (SKT)", _dtpExpiry, ref y);
            _dtpExpiry.Format = DateTimePickerFormat.Short;
            _dtpExpiry.Value = DateTime.Today.AddMonths(12);

            _chkOpened.Text = "Ürün açıldı (PAO / Açıldıktan sonra kullanım süresi takibi)";
            _chkOpened.Location = new Point(24, y);
            _chkOpened.Size = new Size(460, 26);
            _chkOpened.CheckedChanged += (_, _) =>
            {
                _dtpOpened.Enabled = _chkOpened.Checked;
                _numPao.Enabled = _chkOpened.Checked;
            };
            Controls.Add(_chkOpened);
            y += 32;

            AddField("Açılma Tarihi", _dtpOpened, ref y);
            _dtpOpened.Format = DateTimePickerFormat.Short;
            _dtpOpened.Enabled = false;

            AddField("PAO Süresi (Ay)", _numPao, ref y);
            _numPao.Minimum = 1;
            _numPao.Maximum = 36;
            _numPao.Value = 12;
            _numPao.Enabled = false;

            var lblRem = new Label
            {
                Text = "Kalan Miktar (%100)",
                Location = new Point(24, y),
                Size = new Size(200, 22),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark
            };
            _trkRemaining.Location = new Point(220, y - 4);
            _trkRemaining.Size = new Size(270, 36);
            _trkRemaining.Minimum = 0;
            _trkRemaining.Maximum = 100;
            _trkRemaining.Value = 100;
            _trkRemaining.Scroll += (_, _) => lblRem.Text = $"Kalan Miktar (%{_trkRemaining.Value})";
            Controls.AddRange(new Control[] { lblRem, _trkRemaining });
            y += 42;

            AddField("Kullanım Sıklığı", _cmbFreq, ref y);
            _cmbFreq.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbFreq.Items.AddRange(new object[] { "Günlük", "Haftada 2-3", "Haftada 1", "İhtiyaç Halinde" });
            _cmbFreq.SelectedIndex = 0;

            AddField("Not", _txtNotes, ref y);
            _txtNotes.PlaceholderText = "Kısa not (isteğe bağlı)";

            var btnSave = SkinMatchTheme.CreatePillButton("Dolaba Ekle", SkinMatchTheme.SageSidebar, Color.White);
            btnSave.Location = new Point(260, y + 8);
            btnSave.Size = new Size(118, 40);
            btnSave.Click += (_, _) => Save();

            var btnCancel = SkinMatchTheme.CreatePillButton("İptal", SkinMatchTheme.CardRose, SkinMatchTheme.InkDark);
            btnCancel.Location = new Point(386, y + 8);
            btnCancel.Size = new Size(104, 40);
            btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        private void AddField(string label, Control ctrl, ref int y)
        {
            Controls.Add(new Label
            {
                Text = label,
                Location = new Point(24, y + 4),
                Size = new Size(190, 24),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark
            });
            ctrl.Location = new Point(220, y);
            ctrl.Size = new Size(270, 28);
            Controls.Add(ctrl);
            y += 40;
        }

        private void Save()
        {
            string name = _txtName.Text.Trim();
            string brand = _txtBrand.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(brand))
            {
                MessageBox.Show("Lütfen ürün adı ve marka gir.", "SkinMatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var actives = _txtActives.Text
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (actives.Count == 0) actives.Add("Bakım İçeriği");

            CreatedProduct = new Product
            {
                Name = name,
                Brand = brand,
                Category = _cmbCategory.SelectedItem?.ToString() ?? "Krem",
                ActiveIngredients = actives,
                ExpirationDate = _dtpExpiry.Value.Date,
                IsApproved = false
            };

            CreatedMeta = new ProductTrackingMeta
            {
                ProductKey = ProductTrackingHelper.GetKey(CreatedProduct),
                OpenedDate = _chkOpened.Checked ? _dtpOpened.Value.Date : null,
                PaoMonths = (int)_numPao.Value,
                RemainingPercent = _trkRemaining.Value,
                UsageFrequency = _cmbFreq.SelectedItem?.ToString() ?? "Günlük",
                Notes = _txtNotes.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
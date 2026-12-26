using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SkinMatch.Models;

namespace SkinMatch
{
    public class SustainabilityForm : Form
    {
        private readonly List<Product> _products;

        public SustainabilityForm(List<Product> products)
        {
            
            _products = products;
            BuildUi();
        }

        private void BuildUi()
        {
            Controls.Clear();
            Text = "SkinMatch — Sürdürülebilirlik & SKA Raporu";
            BackColor = SkinMatchTheme.BgSoft;
            Size = new Size(920, 620);
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterParent;
            DoubleBuffered = true;

            // Üst Pastel Banner
            var header = new Panel
            {
                Location = new Point(22, 18),
                Size = new Size(860, 96),
                BackColor = Color.Transparent
            };
            header.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 20, SkinMatchTheme.CardSage, SkinMatchTheme.BorderSoft);
            header.Controls.Add(new Label
            {
                Text = "❀  Sürdürülebilirlik & SKA Etki Paneli",
                Location = new Point(22, 16),
                Size = new Size(640, 34),
                Font = new Font("Georgia", 18f),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            });
            header.Controls.Add(new Label
            {
                Text = "SKT takibi, çakışma önleme ve onaylı ürün kullanımıyla oluşan çevresel kazanımların özeti. ♡",
                Location = new Point(24, 54),
                Size = new Size(780, 26),
                Font = new Font("Segoe UI", 9.6f),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            });
            Controls.Add(header);

            // 3 Etki Kartı
            int totalProducts = _products.Count;
            int approvedCount = _products.Count(p => p.IsApproved);
            int safeExpiryCount = _products.Count(p => !p.IsExpiringSoon(30));
            int ecoScore = 140 + (approvedCount * 15);

            AddStatCard(22, 132, 274, 128, SkinMatchTheme.CardRose, "★  Toplam Etki Puanı", $"+{ecoScore} Puan", "SKA-12 aktif");
            AddStatCard(315, 132, 274, 128, SkinMatchTheme.CardLavender, "✓  Uzman Onaylı Ürün", $"{approvedCount} / {totalProducts}", "Güvenli içerik");
            AddStatCard(608, 132, 274, 128, SkinMatchTheme.CardPeach, "◷  Zamanında Tüketim", $"{safeExpiryCount} / {totalProducts}", "İsraf azaltımı");

            // SKA Hedef Kartları
            AddGoalCard(22, 282, 420, 232, "SKA-3: Sağlıklı ve Kaliteli Yaşam",
                "Aktif madde çakışma kuralları (Retinol, AHA/BHA, C Vitamini) rutin analizinde izlenir.",
                0.88f, Color.FromArgb(128, 166, 142));

            AddGoalCard(462, 282, 420, 232, "SKA-12: Sorumlu Üretim ve Tüketim",
                "Son kullanma tarihi yaklaşan ürünler öne çıkarılır; gereksiz ürün alımı ve ambalaj israfı azalır.",
                0.76f, SkinMatchTheme.RoseAccent);

            // Alt Kapat Butonu
            var btnClose = SkinMatchTheme.CreatePillButton("← Ana Sayfaya Dön", SkinMatchTheme.SageSidebar, Color.White, 10f);
            btnClose.Location = new Point(682, 528);
            btnClose.Size = new Size(200, 44);
            btnClose.Click += (_, _) => Close();
            Controls.Add(btnClose);
        }

        private void AddStatCard(int x, int y, int w, int h, Color bg, string title, string value, string sub)
        {
            var card = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = Color.Transparent };
            card.Paint += (s, e) =>
                SkinMatchTheme.DrawRoundedCard(e.Graphics, ((Panel)s!).ClientRectangle, 18, bg, SkinMatchTheme.BorderSoft);

            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(18, 16),
                Size = new Size(w - 36, 24),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            });
            card.Controls.Add(new Label
            {
                Text = value,
                Location = new Point(18, 46),
                Size = new Size(w - 36, 42),
                Font = new Font("Segoe UI", 21f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            });
            card.Controls.Add(new Label
            {
                Text = sub,
                Location = new Point(18, 92),
                Size = new Size(w - 36, 22),
                Font = new Font("Segoe UI", 8.8f),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            });
            Controls.Add(card);
        }

        private void AddGoalCard(int x, int y, int w, int h, string title, string desc, float ratio, Color barColor)
        {
            var card = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = Color.Transparent };
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                SkinMatchTheme.DrawRoundedCard(g, ((Panel)s!).ClientRectangle, 18, Color.White, SkinMatchTheme.BorderSoft);

                int barX = 22;
                int barY = 166;
                int barW = w - 44;
                int barH = 16;

                SkinMatchTheme.DrawRoundedCard(g, new Rectangle(barX, barY, barW, barH), 8, Color.FromArgb(242, 234, 236), Color.Transparent);
                int fillW = Math.Max(18, (int)(barW * Math.Clamp(ratio, 0f, 1f)));
                SkinMatchTheme.DrawRoundedCard(g, new Rectangle(barX, barY, fillW, barH), 8, barColor, Color.Transparent);
            };

            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(22, 20),
                Size = new Size(w - 44, 30),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            });
            card.Controls.Add(new Label
            {
                Text = desc,
                Location = new Point(22, 60),
                Size = new Size(w - 44, 84),
                Font = new Font("Segoe UI", 9.8f),
                ForeColor = SkinMatchTheme.InkMuted,
                BackColor = Color.Transparent
            });
            card.Controls.Add(new Label
            {
                Text = $"Hedef Tamamlama: %{(int)(ratio * 100)}",
                Location = new Point(22, 192),
                Size = new Size(w - 44, 24),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = SkinMatchTheme.InkDark,
                BackColor = Color.Transparent
            });
            Controls.Add(card);
        }
    }
}
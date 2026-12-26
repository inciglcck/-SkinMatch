using System;
using System.Collections.Generic;
using System.Linq;
using SkinMatch.Models;

namespace SkinMatch.Models
{
    public class ProductTrackingMeta
    {
        public string ProductKey { get; set; } = "";
        public DateTime? OpenedDate { get; set; }
        public int PaoMonths { get; set; } = 12;
        public int RemainingPercent { get; set; } = 100;
        public string UsageFrequency { get; set; } = "Günlük";
        public string Notes { get; set; } = "";
        public bool IsFavorite { get; set; }
    }

    public class WishlistItem
    {
        public string Name { get; set; } = "";
        public string Brand { get; set; } = "";
        public string Category { get; set; } = "Serum";
        public decimal EstimatedPrice { get; set; }
        public string Note { get; set; } = "";
    }

    public record RecommendationResult(
        Product Product,
        int MatchScore,
        string Reason,
        string Disclaimer);

    public static class ProductTrackingHelper
    {
        public static string GetKey(Product p) =>
            $"{p.Name.Trim().ToLowerInvariant()}::{p.Brand.Trim().ToLowerInvariant()}";

        public static (string Status, DateTime EffectiveExpiry, int DaysLeft) EvaluateExpiry(
            Product p, ProductTrackingMeta? meta)
        {
            DateTime effective = p.ExpirationDate.Date;
            if (meta?.OpenedDate is DateTime opened)
            {
                int months = Math.Clamp(meta.PaoMonths <= 0 ? 12 : meta.PaoMonths, 1, 36);
                DateTime paoExpiry = opened.Date.AddMonths(months);
                if (paoExpiry < effective)
                    effective = paoExpiry;
            }

            int daysLeft = (effective - DateTime.Today).Days;
            if (daysLeft < 0) return ("Süresi Geçmiş", effective, daysLeft);
            if (daysLeft <= 30) return ("Yaklaşıyor", effective, daysLeft);
            return ("Normal", effective, daysLeft);
        }

        public static List<RecommendationResult> Recommend(
            IEnumerable<Product> catalog,
            IEnumerable<Product> cabinet,
            SkinType skinType,
            string need,
            string texturePref)
        {
            var cabinetKeys = new HashSet<string>(
                cabinet.Where(x => x != null).Select(GetKey),
                StringComparer.OrdinalIgnoreCase);

            string needNorm = (need ?? "").ToLowerInvariant();
            string texNorm = (texturePref ?? "").ToLowerInvariant();

            var results = new List<RecommendationResult>();
            foreach (var p in catalog.Where(x => x != null))
            {
                if (cabinetKeys.Contains(GetKey(p))) continue;

                int score = 60;
                var reasons = new List<string>();
                var actives = (p.ActiveIngredients ?? new List<string>())
                    .Select(a => a.ToLowerInvariant())
                    .ToList();

                if (needNorm.Contains("nem") &&
                    (p.Category == "Krem" || actives.Any(a => a.Contains("seramid") || a.Contains("hyaluronik") || a.Contains("panthenol"))))
                {
                    score += 20;
                    reasons.Add("nemlendirme ihtiyacını destekleyen içerikler taşıyor");
                }

                if (needNorm.Contains("leke") &&
                    actives.Any(a => a.Contains("niacinamide") || a.Contains("vitamin c") || a.Contains("alpha arbutin") || a.Contains("azelaic")))
                {
                    score += 18;
                    reasons.Add("ton eşitleme/leke görünümü hedefleriyle örtüşüyor");
                }

                if (needNorm.Contains("gözenek") &&
                    (p.Category == "Temizleyici" || actives.Any(a => a.Contains("bha") || a.Contains("çinko") || a.Contains("niacinamide"))))
                {
                    score += 18;
                    reasons.Add("gözenek ve sebum dengesine yönelik formüle sahip");
                }

                if (skinType == SkinType.Hassas && actives.Any(a => a.Contains("centella") || a.Contains("panthenol") || a.Contains("seramid")))
                {
                    score += 12;
                    reasons.Add("hassas cilt profilinde yatıştırıcı bariyer desteği sunuyor");
                }
                else if (skinType == SkinType.Kuru && (p.Category == "Krem" || actives.Any(a => a.Contains("seramid") || a.Contains("skualan"))))
                {
                    score += 12;
                    reasons.Add("kuru ciltte nem kaybını azaltmaya yardımcı oluyor");
                }

                if (texNorm.Contains("hafif") && (p.Category == "Serum" || p.Category == "SPF" || p.Name.Contains("Gel", StringComparison.OrdinalIgnoreCase)))
                {
                    score += 8;
                    reasons.Add("hafif doku tercihinle uyumlu");
                }

                if (p.IsApproved) score += 4;
                score = Math.Clamp(score, 10, 99);

                string reasonText = reasons.Count == 0
                    ? "Genel günlük bakım rutiniyle uyumlu alternatif."
                    : "Bu ürün, seçtiğin " + string.Join(", ", reasons.Distinct()) + ".";

                results.Add(new RecommendationResult(
                    p,
                    score,
                    reasonText,
                    "Bilgilendirme amaçlıdır; dermatolojik teşhis veya herkese kesin uygunluk garantisi vermez."));
            }

            return results
                .OrderByDescending(r => r.MatchScore)
                .Take(8)
                .ToList();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using SkinMatch.Models;

namespace SkinMatch.Services
{
    public static class ConflictAnalyzer
    {
        public static List<ConflictRule> GetDefaultRules() => new()
        {
            new ConflictRule
            {
                Ingredient1 = "Retinol",
                Ingredient2 = "AHA/BHA",
                Risk = RiskLevel.Yuksek,
                WarningMessage = "Retinol ve AHA/BHA aynı akşam rutininde kullanılamaz! (Yüksek Tahriş Riski - SKA-3 Uyarısı)"
            },
            new ConflictRule
            {
                Ingredient1 = "Retinol",
                Ingredient2 = "C Vitamini",
                Risk = RiskLevel.Orta,
                WarningMessage = "Retinol ve C Vitamini aynı anda hassasiyet yapabilir. C Vitaminini sabah, Retinolü akşam kullanın."
            },
            new ConflictRule
            {
                Ingredient1 = "AHA/BHA",
                Ingredient2 = "C Vitamini",
                Risk = RiskLevel.Orta,
                WarningMessage = "Asitler ve yüksek doz C Vitamini cilt bariyerini yorabilir. Farklı günlerde kullanın."
            }
        };

        public static List<string> AnalyzeRoutine(List<Product> routineProducts, List<ConflictRule> rules)
        {
            var warnings = new List<string>();
            var allIngredients = routineProducts
                .SelectMany(p => p.ActiveIngredients)
                .Select(i => i.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var rule in rules)
            {
                bool hasFirst = allIngredients.Any(i => i.Equals(rule.Ingredient1, StringComparison.OrdinalIgnoreCase));
                bool hasSecond = allIngredients.Any(i => i.Equals(rule.Ingredient2, StringComparison.OrdinalIgnoreCase));

                if (hasFirst && hasSecond)
                {
                    warnings.Add($"⚠ {rule.WarningMessage}");
                }
            }

            return warnings;
        }
    }
}
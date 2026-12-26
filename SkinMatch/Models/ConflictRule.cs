using System;

namespace SkinMatch.Models
{
    public class ConflictRule
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Ingredient1 { get; set; } = string.Empty;
        public string Ingredient2 { get; set; } = string.Empty;
        public RiskLevel Risk { get; set; } = RiskLevel.Yuksek;
        public string WarningMessage { get; set; } = string.Empty;
    }
}
using System;
using System.Collections.Generic;
using System.Linq;

namespace SkinMatch.Models
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public List<string> ActiveIngredients { get; set; } = new();
        public DateTime ExpirationDate { get; set; } = DateTime.Today.AddMonths(6);
        public bool IsApproved { get; set; } = false;

        public string StatusText => IsApproved ? "Onaylandı" : "Beklemede";
        public string IngredientsText => string.Join(", ", ActiveIngredients);

        public bool IsExpiringSoon(int days = 30)
        {
            return (ExpirationDate - DateTime.Today).TotalDays <= days;
        }
    }
}
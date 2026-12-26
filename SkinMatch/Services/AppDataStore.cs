using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using SkinMatch.Models;

namespace SkinMatch.Services
{
    public class AccountRecord
    {
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public UserRole Role { get; set; } = UserRole.StandartKullanici;
        public SkinType SkinType { get; set; } = SkinType.Karma;
    }

    public static class AppDataStore
    {
        private static readonly string DataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SkinMatch");

        private static readonly string UsersPath = Path.Combine(DataDir, "users.json");
        private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes("SkinMatchSalt::" + password));
            return Convert.ToHexString(bytes);
        }

        public static List<AccountRecord> LoadUsers()
        {
            Directory.CreateDirectory(DataDir);

            if (!File.Exists(UsersPath))
            {
                var defaults = new List<AccountRecord>
                {
                    new()
                    {
                        Username = "inci",
                        FullName = "İnci Gülçiçek",
                        PasswordHash = HashPassword("1234"),
                        Role = UserRole.StandartKullanici,
                        SkinType = SkinType.Kuru
                    },
                    new()
                    {
                        Username = "uzman",
                        FullName = "İnci Gülçiçek",
                        PasswordHash = HashPassword("1234"),
                        Role = UserRole.UzmanEditor,
                        SkinType = SkinType.Karma
                    }
                };
                SaveUsers(defaults);
                return defaults;
            }

            try
            {
                string json = File.ReadAllText(UsersPath);
                return JsonSerializer.Deserialize<List<AccountRecord>>(json) ?? new List<AccountRecord>();
            }
            catch
            {
                return new List<AccountRecord>();
            }
        }

        public static void SaveUsers(List<AccountRecord> users)
        {
            Directory.CreateDirectory(DataDir);
            File.WriteAllText(UsersPath, JsonSerializer.Serialize(users, JsonOpts));
        }

        public static (bool ok, string message, AccountRecord? account) Register(
            string username, string fullName, string password, UserRole role, SkinType skinType)
        {
            username = username.Trim().ToLowerInvariant();
            fullName = fullName.Trim();

            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                return (false, "Kullanıcı adı en az 3 karakter olmalı.", null);
            if (string.IsNullOrWhiteSpace(fullName))
                return (false, "Lütfen Ad Soyad gir.", null);
            if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
                return (false, "Şifre en az 4 karakter olmalı.", null);

            var users = LoadUsers();
            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                return (false, "Bu kullanıcı adı zaten kayıtlı.", null);

            var record = new AccountRecord
            {
                Username = username,
                FullName = fullName,
                PasswordHash = HashPassword(password),
                Role = role,
                SkinType = skinType
            };

            users.Add(record);
            SaveUsers(users);
            return (true, "Hesap başarıyla oluşturuldu!", record);
        }

        public static AccountRecord? Authenticate(string username, string password)
        {
            username = username.Trim().ToLowerInvariant();
            string hash = HashPassword(password);
            return LoadUsers().FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.PasswordHash == hash);
        }

        private static string GetCabinetPath(string username)
        {
            string safeName = string.Concat(username.Trim().ToLowerInvariant()
                .Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'));
            if (string.IsNullOrWhiteSpace(safeName)) safeName = "default";
            return Path.Combine(DataDir, $"cabinet_{safeName}.json");
        }

        public static List<Product> LoadCabinet(string username)
        {
            Directory.CreateDirectory(DataDir);
            string path = GetCabinetPath(username);

            if (!File.Exists(path))
            {
                var starter = GetSeedCatalog().Take(6).ToList();
                SaveCabinet(username, starter);
                return starter;
            }

            try
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
            }
            catch
            {
                return GetSeedCatalog().Take(6).ToList();
            }
        }

        public static void SaveCabinet(string username, List<Product> products)
        {
            Directory.CreateDirectory(DataDir);
            File.WriteAllText(GetCabinetPath(username), JsonSerializer.Serialize(products, JsonOpts));
        }

        public static List<Product> GetSeedCatalog()
        {
            var baseDate = DateTime.Today;
            return new List<Product>
            {
                // Temizleyiciler (8)
                P("Hydrating Facial Cleanser", "CeraVe", "Temizleyici", new[] { "Seramid", "Hyaluronik Asit" }, baseDate.AddDays(240), true),
                P("Foaming Facial Cleanser", "CeraVe", "Temizleyici", new[] { "Niacinamide", "Seramid" }, baseDate.AddDays(190), true),
                P("SA Smoothing Cleanser", "CeraVe", "Temizleyici", new[] { "BHA", "Seramid" }, baseDate.AddDays(160), true),
                P("Toleriane Dermo-Cleanser", "La Roche-Posay", "Temizleyici", new[] { "Gliserin", "Termal Su" }, baseDate.AddDays(210), true),
                P("Effaclar Gel Moussant", "La Roche-Posay", "Temizleyici", new[] { "Çinko", "Termal Su" }, baseDate.AddDays(18), true),
                P("Sensibio Foaming Gel", "Bioderma", "Temizleyici", new[] { "Gliserin" }, baseDate.AddDays(300), true),
                P("Low pH Good Morning Gel", "COSRX", "Temizleyici", new[] { "BHA", "Çay Ağacı" }, baseDate.AddDays(145), true),
                P("Squalane Cleanser", "The Ordinary", "Temizleyici", new[] { "Skualan" }, baseDate.AddDays(220), false),

                // Tonikler (6)
                P("Glycolic Acid 7% Toning", "The Ordinary", "Tonik", new[] { "AHA" }, baseDate.AddDays(175), true),
                P("AHA/BHA Clarifying Toner", "COSRX", "Tonik", new[] { "AHA", "BHA" }, baseDate.AddDays(20), true),
                P("Supple Preparation Toner", "Klairs", "Tonik", new[] { "Hyaluronik Asit", "Centella" }, baseDate.AddDays(260), true),
                P("Heartleaf 77% Soothing Toner", "Anua", "Tonik", new[] { "Heartleaf", "Panthenol" }, baseDate.AddDays(280), true),
                P("Glow Tonic", "Pixi", "Tonik", new[] { "AHA", "Aloe Vera" }, baseDate.AddDays(130), false),
                P("BHA Liquid Exfoliant 2%", "Paula's Choice", "Tonik", new[] { "BHA" }, baseDate.AddDays(215), true),

                // Serumlar (14)
                P("Niacinamide 10% + Zinc 1%", "The Ordinary", "Serum", new[] { "Niacinamide", "Çinko" }, baseDate.AddDays(230), true),
                P("Hyaluronic Acid 2% + B5", "The Ordinary", "Serum", new[] { "Hyaluronik Asit", "Panthenol" }, baseDate.AddDays(200), true),
                P("Retinol 0.5% in Squalane", "The Ordinary", "Serum", new[] { "Retinol", "Skualan" }, baseDate.AddDays(120), true),
                P("Alpha Arbutin 2% + HA", "The Ordinary", "Serum", new[] { "Alpha Arbutin", "Hyaluronik Asit" }, baseDate.AddDays(185), true),
                P("Azelaic Acid Suspension 10%", "The Ordinary", "Serum", new[] { "Azelaic Acid" }, baseDate.AddDays(15), true),
                P("Vitamin C Suspension 23%", "The Ordinary", "Serum", new[] { "Vitamin C" }, baseDate.AddDays(95), true),
                P("C-Firma Fresh Day Serum", "Drunk Elephant", "Serum", new[] { "Vitamin C" }, baseDate.AddDays(110), false),
                P("Hyalu B5 Serum", "La Roche-Posay", "Serum", new[] { "Hyaluronik Asit", "Panthenol" }, baseDate.AddDays(245), true),
                P("Retinol B3 Serum", "La Roche-Posay", "Serum", new[] { "Retinol", "Niacinamide" }, baseDate.AddDays(150), true),
                P("Snail 96 Mucin Power Essence", "COSRX", "Serum", new[] { "Snail Mucin", "Panthenol" }, baseDate.AddDays(290), true),
                P("Glow Serum Propolis+Niacin", "Beauty of Joseon", "Serum", new[] { "Niacinamide", "Propolis" }, baseDate.AddDays(205), true),
                P("Revive Serum Ginseng+Snail", "Beauty of Joseon", "Serum", new[] { "Ginseng", "Snail Mucin" }, baseDate.AddDays(195), false),
                P("Centella Ampoule", "SKIN1004", "Serum", new[] { "Centella" }, baseDate.AddDays(310), true),
                P("Blemish & Age Defense", "SkinCeuticals", "Serum", new[] { "AHA", "BHA" }, baseDate.AddDays(105), true),

                // Nemlendiriciler (10)
                P("Moisturizing Lotion", "CeraVe", "Krem", new[] { "Seramid", "Hyaluronik Asit" }, baseDate.AddDays(320), true),
                P("Moisturizing Cream", "CeraVe", "Krem", new[] { "Seramid", "Gliserin" }, baseDate.AddDays(275), true),
                P("Cicaplast Baume B5+", "La Roche-Posay", "Krem", new[] { "Panthenol", "Centella" }, baseDate.AddDays(25), true),
                P("Toleriane Sensitive Creme", "La Roche-Posay", "Krem", new[] { "Niacinamide", "Seramid" }, baseDate.AddDays(210), true),
                P("Natural Moisturizing Factors", "The Ordinary", "Krem", new[] { "Hyaluronik Asit", "Seramid" }, baseDate.AddDays(180), true),
                P("Atoderm Creme Ultra", "Bioderma", "Krem", new[] { "Niacinamide", "Gliserin" }, baseDate.AddDays(265), true),
                P("Hydro Boost Water Gel", "Neutrogena", "Krem", new[] { "Hyaluronik Asit" }, baseDate.AddDays(140), true),
                P("Dynasty Cream", "Beauty of Joseon", "Krem", new[] { "Niacinamide", "Skualan" }, baseDate.AddDays(230), false),
                P("Dramatically Different Gel", "Clinique", "Krem", new[] { "Gliserin", "Üre" }, baseDate.AddDays(190), true),
                P("Barrier Repair Cream", "First Aid Beauty", "Krem", new[] { "Seramid", "Panthenol" }, baseDate.AddDays(170), false),

                // Güneş Koruyucular (7)
                P("Relief Sun Rice+Probiotics", "Beauty of Joseon", "SPF", new[] { "SPF 50+", "Niacinamide" }, baseDate.AddDays(12), true),
                P("Anthelios UVMune 400 Fluid", "La Roche-Posay", "SPF", new[] { "SPF 50+" }, baseDate.AddDays(285), true),
                P("Anthelios Oil Control Gel", "La Roche-Posay", "SPF", new[] { "SPF 50+", "Niacinamide" }, baseDate.AddDays(225), true),
                P("Photoderm Aquafluide", "Bioderma", "SPF", new[] { "SPF 50+" }, baseDate.AddDays(195), true),
                P("UV Defender Matte Fluid", "L'Oréal", "SPF", new[] { "SPF 50+", "Niacinamide" }, baseDate.AddDays(155), false),
                P("Aloe Soothing Sun Cream", "COSRX", "SPF", new[] { "SPF 50+", "Aloe Vera" }, baseDate.AddDays(165), true),
                P("Hyalu-Cica Water-Fit Sun", "SKIN1004", "SPF", new[] { "SPF 50+", "Centella" }, baseDate.AddDays(250), true),

                // Göz Çevresi & Maske (5)
                P("Caffeine Solution 5% + EGCG", "The Ordinary", "Göz Kremi", new[] { "Kafein" }, baseDate.AddDays(160), true),
                P("Eye Repair Cream", "CeraVe", "Göz Kremi", new[] { "Seramid", "Niacinamide" }, baseDate.AddDays(210), true),
                P("Revive Eye Serum Retinal", "Beauty of Joseon", "Göz Kremi", new[] { "Retinol", "Ginseng" }, baseDate.AddDays(135), false),
                P("Salicylic Acid 2% Masque", "The Ordinary", "Maske", new[] { "BHA" }, baseDate.AddDays(115), true),
                P("Overnight Hydrating Mask", "Laneige", "Maske", new[] { "Hyaluronik Asit", "Skualan" }, baseDate.AddDays(240), true)
            };
        }

        private static Product P(string name, string brand, string category, string[] actives, DateTime exp, bool approved) => new()
        {
            Name = name,
            Brand = brand,
            Category = category,
            ActiveIngredients = actives.ToList(),
            ExpirationDate = exp,
            IsApproved = approved
        };
    }
}
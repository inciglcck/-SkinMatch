using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SkinMatch.Models;

namespace SkinMatch.Services
{
    public static class AppDataStoreExtensions
    {
        private static readonly string DataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SkinMatch");

        private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

        private static string SafeUser(string username)
        {
            string s = string.Concat((username ?? "inci").Trim().ToLowerInvariant()
                .Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'));
            return string.IsNullOrWhiteSpace(s) ? "default" : s;
        }

        public static Dictionary<string, ProductTrackingMeta> LoadTrackingMeta(string username)
        {
            Directory.CreateDirectory(DataDir);
            string path = Path.Combine(DataDir, $"meta_{SafeUser(username)}.json");
            if (!File.Exists(path)) return new Dictionary<string, ProductTrackingMeta>(StringComparer.OrdinalIgnoreCase);

            try
            {
                var list = JsonSerializer.Deserialize<List<ProductTrackingMeta>>(File.ReadAllText(path)) ?? new();
                return list.ToDictionary(x => x.ProductKey, x => x, StringComparer.OrdinalIgnoreCase);
            }
            catch
            {
                return new Dictionary<string, ProductTrackingMeta>(StringComparer.OrdinalIgnoreCase);
            }
        }

        public static void SaveTrackingMeta(string username, IDictionary<string, ProductTrackingMeta> meta)
        {
            Directory.CreateDirectory(DataDir);
            string path = Path.Combine(DataDir, $"meta_{SafeUser(username)}.json");
            File.WriteAllText(path, JsonSerializer.Serialize(meta.Values.ToList(), JsonOpts));
        }

        public static List<WishlistItem> LoadWishlist(string username)
        {
            Directory.CreateDirectory(DataDir);
            string path = Path.Combine(DataDir, $"wishlist_{SafeUser(username)}.json");
            if (!File.Exists(path)) return new List<WishlistItem>();

            try
            {
                return JsonSerializer.Deserialize<List<WishlistItem>>(File.ReadAllText(path)) ?? new();
            }
            catch
            {
                return new();
            }
        }

        public static void SaveWishlist(string username, List<WishlistItem> items)
        {
            Directory.CreateDirectory(DataDir);
            string path = Path.Combine(DataDir, $"wishlist_{SafeUser(username)}.json");
            File.WriteAllText(path, JsonSerializer.Serialize(items, JsonOpts));
        }
    }
}
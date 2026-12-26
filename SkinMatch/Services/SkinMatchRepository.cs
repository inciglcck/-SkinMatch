using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SkinMatch.Models;

namespace SkinMatch.Services
{
    public interface ISkinMatchRepository
    {
        List<Product> LoadCabinet(string username);
        void SaveCabinet(string username, List<Product> products);
        string ExportBackupBundle(string username);
    }

    public sealed class JsonSkinMatchRepository : ISkinMatchRepository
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

        public List<Product> LoadCabinet(string username) =>
            AppDataStore.LoadCabinet(SafeUser(username)) ?? new List<Product>();

        public void SaveCabinet(string username, List<Product> products) =>
            AppDataStore.SaveCabinet(SafeUser(username), products ?? new List<Product>());

        public string ExportBackupBundle(string username)
        {
            string user = SafeUser(username);
            Directory.CreateDirectory(DataDir);

            string backupDir = Path.Combine(DataDir, "Backups");
            Directory.CreateDirectory(backupDir);

            var payload = new
            {
                ExportedAt = DateTime.Now,
                Username = user,
                Cabinet = LoadCabinet(user),
                TrackingMeta = AppDataStoreExtensions.LoadTrackingMeta(user).Values.ToList(),
                Wishlist = AppDataStoreExtensions.LoadWishlist(user),
                AuditLog = ExpertAuditService.LoadAudit(),
                Guides = ExpertAuditService.LoadGuides()
            };

            string path = Path.Combine(backupDir, $"skinmatch_backup_{user}_{DateTime.Now:yyyyMMdd_HHmmss}.json");
            File.WriteAllText(path, JsonSerializer.Serialize(payload, JsonOpts));
            return path;
        }
    }
}
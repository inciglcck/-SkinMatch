using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SkinMatch.Services
{
    public class ExpertAuditRecord
    {
        public string Action { get; set; } = "";
        public string Description { get; set; } = "";
        public string Editor { get; set; } = "Uzman";
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    public class ExpertGuideNote
    {
        public string Title { get; set; } = "";
        public string Body { get; set; } = "";
        public DateTime PublishedAt { get; set; } = DateTime.Now;
    }

    public static class ExpertAuditService
    {
        private static readonly string DataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SkinMatch");

        private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };
        private static string AuditPath => Path.Combine(DataDir, "expert_audit_log.json");
        private static string GuidesPath => Path.Combine(DataDir, "expert_guides.json");

        public static List<ExpertAuditRecord> LoadAudit()
        {
            Directory.CreateDirectory(DataDir);
            if (!File.Exists(AuditPath)) return new();
            try { return JsonSerializer.Deserialize<List<ExpertAuditRecord>>(File.ReadAllText(AuditPath)) ?? new(); }
            catch { return new(); }
        }

        public static void LogAction(string action, string description, string editor = "Uzman Editör")
        {
            var list = LoadAudit();
            list.Insert(0, new ExpertAuditRecord
            {
                Action = action,
                Description = description,
                Editor = editor,
                Timestamp = DateTime.Now
            });
            File.WriteAllText(AuditPath, JsonSerializer.Serialize(list, JsonOpts));
        }

        public static List<ExpertGuideNote> LoadGuides()
        {
            Directory.CreateDirectory(DataDir);
            if (!File.Exists(GuidesPath)) return new();
            try { return JsonSerializer.Deserialize<List<ExpertGuideNote>>(File.ReadAllText(GuidesPath)) ?? new(); }
            catch { return new(); }
        }

        public static void PublishGuide(string title, string body)
        {
            var list = LoadGuides();
            list.Insert(0, new ExpertGuideNote
            {
                Title = title.Trim(),
                Body = body.Trim(),
                PublishedAt = DateTime.Now
            });
            File.WriteAllText(GuidesPath, JsonSerializer.Serialize(list, JsonOpts));
            LogAction("Yazı Yayımlandı", title.Trim());
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace SkinMatch.Models
{
    public abstract class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FullName { get; set; } = string.Empty;
        public UserRole Role { get; protected set; }

        public abstract List<string> GetPermissions();
        public virtual bool CanApproveProducts() => false;
    }

    public class StandardUser : User
    {
        public SkinType SkinType { get; set; } = SkinType.Karma;

        public StandardUser()
        {
            Role = UserRole.StandartKullanici;
        }

        public override List<string> GetPermissions() =>
            new() { "RutinOlustur", "UrunEkle", "CakismaAnalizEt" };
    }

    public class ExpertEditor : User
    {
        public ExpertEditor()
        {
            Role = UserRole.UzmanEditor;
        }

        public override List<string> GetPermissions() =>
            new() { "RutinOlustur", "UrunEkle", "CakismaAnalizEt", "UrunOnayla", "KuralEkle" };

        public override bool CanApproveProducts() => true;
    }
}
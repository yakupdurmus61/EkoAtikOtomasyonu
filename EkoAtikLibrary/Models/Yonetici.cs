namespace EkoAtikLibrary.Models
{
    public sealed class Yonetici : Kullanici
    {
        public string Departman { get; set; } = "";

        public override string Rol
        {
            get { return "Yönetici"; }
        }

        public Yonetici(string adSoyad, string kullaniciAdi, string sifre, string departman)
            : base(adSoyad, kullaniciAdi, sifre)
        {
            this.Departman = departman;
        }

        public override string CikisMesaji()
        {
            return base.CikisMesaji() + " Yönetici güvenlik kayıtları temizlendi.";
        }
    }
}
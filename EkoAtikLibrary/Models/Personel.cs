namespace EkoAtikLibrary.Models
{
    public class Personel : Kullanici
    {
        public string GorevBolgesi { get; set; } = "";

        public override string Rol
        {
            get { return "Saha Personeli"; }
        }

        public Personel(string adSoyad, string kullaniciAdi, string sifre, string gorevBolgesi)
            : base(adSoyad, kullaniciAdi, sifre)
        {
            this.GorevBolgesi = gorevBolgesi;
        }

        public override string CikisMesaji()
        {
            return base.CikisMesaji() + " (" + GorevBolgesi + " vardiyası sonlandırıldı.)";
        }
    }
}
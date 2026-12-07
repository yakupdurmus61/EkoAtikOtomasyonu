using System;

namespace EkoAtikLibrary.Models
{
    public abstract class Kullanici
    {
        protected string adSoyad = "";
        protected string kullaniciAdi = "";
        protected string sifre = "";

        public string AdSoyad
        {
            get { return adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Ad Soyad boş bırakılamaz!");
                adSoyad = value.Trim();
            }
        }

        public string KullaniciAdi
        {
            get { return kullaniciAdi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Kullanıcı adı boş bırakılamaz!");
                kullaniciAdi = value.Trim();
            }
        }

        public string Sifre
        {
            get { return sifre; }
            set
            {
                if (value.Length < 4)
                    throw new Exception("Şifre en az 4 karakter olmalıdır!");
                sifre = value;
            }
        }

        public abstract string Rol { get; }

        public Kullanici(string adSoyad, string kullaniciAdi, string sifre)
        {
            this.AdSoyad = adSoyad;
            this.KullaniciAdi = kullaniciAdi;
            this.Sifre = sifre;
        }

        public bool GirisDogrula(string kAdi, string girilenSifre)
        {
            return this.kullaniciAdi == kAdi.Trim() && this.sifre == girilenSifre;
        }

        public virtual string CikisMesaji()
        {
            return AdSoyad + " (" + Rol + ") oturumu kapatıldı.";
        }
    }
}
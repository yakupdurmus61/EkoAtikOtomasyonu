using System;
using EkoAtikLibrary.Interfaces;

namespace EkoAtikLibrary.Models
{
    public class Vatandas : Kullanici, IOdulSistemi
    {
        private string tcNo = "";
        private double toplamPuan;

        public string TcNo
        {
            get { return tcNo; }
            set
            {
                if (value.Length != 11)
                    throw new Exception("HATA! TC Kimlik Numarası 11 haneli olmalıdır.");
                tcNo = value;
                this.KullaniciAdi = value;
            }
        }

        public double ToplamPuan
        {
            get { return toplamPuan; }
        }

        public override string Rol
        {
            get { return "Vatandaş"; }
        }

        public Vatandas(string adSoyad, string tcNo, string sifre = "1234")
            : base(adSoyad, tcNo, sifre)
        {
            this.TcNo = tcNo;
            this.toplamPuan = 0;
        }

        public void PuanEkle(double puan)
        {
            if (puan > 0)
                toplamPuan += puan;
        }

        public void PuanHarca(double gerekenPuan)
        {
            if (gerekenPuan > toplamPuan)
                throw new Exception("Yetersiz puan! Mevcut puanınız: " + toplamPuan);

            toplamPuan -= gerekenPuan;
        }

        public string BilgiGetir()
        {
            return AdSoyad + " (TC: " + TcNo + ") - Puan: " + ToplamPuan;
        }
    }
}
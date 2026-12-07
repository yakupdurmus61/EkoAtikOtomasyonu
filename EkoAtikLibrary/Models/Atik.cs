using EkoAtikLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EkoAtikLibrary.Models
{
    public abstract class Atik : IGeriDonusum
    {
        protected string kutuKodu;
        protected double agirlikKg;
        protected int dolulukOrani;

        public static double ToplamGeriDonusenKg = 0;

        public string AtikTuru { get; protected set; }

        public string KutuKodu
        {
            get { return kutuKodu; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Kutu kodu boş bırakılamaz!");
                kutuKodu = value.Trim().ToUpper();
            }
        }

        public double AgirlikKg
        {
            get { return agirlikKg; }
            set
            {
                if (value <= 0)
                    throw new Exception("Atık ağırlığı 0'dan büyük olmalıdır!");
                agirlikKg = value;
            }
        }

        public int DolulukOrani
        {
            get { return dolulukOrani; }
            set
            {
                if (value < 0 || value > 100)
                    throw new Exception("Doluluk oranı 0 ile 100 arasında olmalıdır!");
                dolulukOrani = value;
            }
        }

        public Atik(string kutuKodu, double agirlikKg, int dolulukOrani)
        {
            this.KutuKodu = kutuKodu;
            this.AgirlikKg = agirlikKg;
            this.DolulukOrani = dolulukOrani;

            ToplamGeriDonusenKg += this.agirlikKg;
        }

        public abstract double PuanHesapla();
        public abstract double CevreKatkisiHesapla();

        public bool ToplamaGerekliMi()
        {
            return dolulukOrani >= 80;
        }

        public virtual string BilgiYazdir()
        {
            return "[" + kutuKodu + "] " + AtikTuru + " - " + agirlikKg + " kg | Doluluk: %" + dolulukOrani + " | Puan: " + PuanHesapla();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace EkoAtikLibrary.Models
{
    public class CamAtik : Atik
    {
        public CamAtik(string kutuKodu, double agirlikKg, int dolulukOrani)
            : base(kutuKodu, agirlikKg, dolulukOrani)
        {
            this.AtikTuru = "Cam";
        }

        public override double PuanHesapla()
        {
            return agirlikKg * 15;
        }

        public override double CevreKatkisiHesapla()
        {
            return agirlikKg * 1.2;
        }

        public override string BilgiYazdir()
        {
            return base.BilgiYazdir() + " | %100 Geri Dönüşüm";
        }
    }
}

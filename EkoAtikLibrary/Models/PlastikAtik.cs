using System;
using System.Collections.Generic;
using System.Text;

namespace EkoAtikLibrary.Models
{
    public class PlastikAtik : Atik
    {
        public PlastikAtik(string kutuKodu, double agirlikKg, int dolulukOrani)
            : base(kutuKodu, agirlikKg, dolulukOrani)
        {
            this.AtikTuru = "Plastik";
        }

        public override double PuanHesapla()
        {
            return agirlikKg * 10;
        }

        public override double CevreKatkisiHesapla()
        {
            return agirlikKg * 2.5;
        }

        public override string BilgiYazdir()
        {
            return base.BilgiYazdir() + " | CO2 Tasarrufu: " + CevreKatkisiHesapla() + " kg";
        }
    }
}
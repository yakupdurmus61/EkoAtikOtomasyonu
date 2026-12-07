using System;
using System.Collections.Generic;
using System.Text;

namespace EkoAtikLibrary.Models
{
    public sealed class ElektronikAtik : Atik
    {
        public bool PilIceriyorMu { get; set; }

        public ElektronikAtik(string kutuKodu, double agirlikKg, int dolulukOrani, bool pilIceriyorMu)
            : base(kutuKodu, agirlikKg, dolulukOrani)
        {
            this.AtikTuru = "Elektronik";
            this.PilIceriyorMu = pilIceriyorMu;
        }

        public override double PuanHesapla()
        {
            double puan = agirlikKg * 50;
            if (PilIceriyorMu)
                puan += 20;
            return puan;
        }

        public override double CevreKatkisiHesapla()
        {
            return agirlikKg * 8.0;
        }

        public override string BilgiYazdir()
        {
            string pilDurumu = PilIceriyorMu ? "Pil: VAR (Özel İşlem)" : "Pil: YOK";
            return base.BilgiYazdir() + " | " + pilDurumu;
        }
    }
}

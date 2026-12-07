using System;
using System.Collections.Generic;
using System.Text;

namespace EkoAtikLibrary.Models
{
    public class Odul
    {
        private string ad;
        private double gerekenPuan;

        public string Ad
        {
            get { return ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Ödül adı boş olamaz!");
                ad = value.Trim();
            }
        }

        public double GerekenPuan
        {
            get { return gerekenPuan; }
            set
            {
                if (value <= 0)
                    throw new Exception("Ödül puanı 0'dan büyük olmalıdır!");
                gerekenPuan = value;
            }
        }

        public Odul(string ad, double gerekenPuan)
        {
            this.Ad = ad;
            this.GerekenPuan = gerekenPuan;
        }

        public string BilgiGetir()
        {
            return Ad + " - " + GerekenPuan + " Puan";
        }
    }
}

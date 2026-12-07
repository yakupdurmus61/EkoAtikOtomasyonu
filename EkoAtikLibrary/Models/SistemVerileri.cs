using System;
using System.Collections.Generic;
using System.Text;

namespace EkoAtikLibrary.Models
{
    public static class SistemVerileri
    {
        public static List<Atik> Atiklar = new List<Atik>();
        public static List<Vatandas> Vatandaslar = new List<Vatandas>();
        public static List<Kullanici> Kullanicilar = new List<Kullanici>();
        public static List<Odul> Oduller = new List<Odul>();
        public static Kullanici? AktifKullanici = null;

        private static bool yuklendiMi = false;

        public static void BaslangicVerileriniYukle()
        {
            if (yuklendiMi)
                return;

            Kullanicilar.Add(new Yonetici("Sistem Yöneticisi", "admin", "1234", "Çevre Koruma Dairesi"));
            Kullanicilar.Add(new Personel("Ali Kaya", "personel", "1234", "Merkez Bölge"));

            Vatandas ornekVatandas = new Vatandas("Örnek Vatandaş", "11111111111", "1234");
            VatandasEkle(ornekVatandas);

            Oduller.Add(new Odul("Ücretsiz Toplu Taşıma Binişi", 50));
            Oduller.Add(new Odul("Adına Fidan Dikimi", 100));
            Oduller.Add(new Odul("Belediye Kültür Etkinliği Bileti", 150));

            yuklendiMi = true;
        }

        public static void VatandasEkle(Vatandas yeniVatandas)
        {
            Vatandaslar.Add(yeniVatandas);
            Kullanicilar.Add(yeniVatandas);
        }

        public static Kullanici? GirisYap(string kullaniciAdi, string sifre)
        {
            foreach (Kullanici k in Kullanicilar)
            {
                if (k.GirisDogrula(kullaniciAdi, sifre))
                {
                    AktifKullanici = k;
                    return k;
                }
            }
            return null;
        }
    }
}

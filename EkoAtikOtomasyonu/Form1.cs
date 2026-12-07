using System;
using System.Linq;
using System.Windows.Forms;
using EkoAtikLibrary.Models;

namespace EkoAtikOtomasyonu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SistemVerileri.BaslangicVerileriniYukle();

            string[] turler = { "Plastik", "Cam", "Elektronik" };
            cmbAtikTuru.Items.Clear();
            cmbFiltreTur.Items.Clear();
            cmbAtikTuru.Items.AddRange(turler);
            cmbFiltreTur.Items.AddRange(turler);
            cmbAtikTuru.SelectedIndex = 0;
            cmbFiltreTur.SelectedIndex = 0;

            cmbOdulSec.Items.Clear();
            foreach (Odul odul in SistemVerileri.Oduller)
            {
                cmbOdulSec.Items.Add(odul.BilgiGetir());
            }
            if (cmbOdulSec.Items.Count > 0)
                cmbOdulSec.SelectedIndex = 0;

            lstAtiklar.Items.Clear();
            foreach (Atik a in SistemVerileri.Atiklar)
            {
                lstAtiklar.Items.Add(a.BilgiYazdir());
            }
            lblToplamKg.Text = "Toplam Geri Dönüşen: " + Atik.ToplamGeriDonusenKg + " kg";

            YetkileriUygula();
            VatandasListeleriniGuncelle();
        }

        private void YetkileriUygula()
        {
            Kullanici? aktif = SistemVerileri.AktifKullanici;
            if (aktif == null)
                return;

            lblAktifKullanici.Text = "Aktif Kullanıcı: " + aktif.AdSoyad + " (" + aktif.Rol + ")";

            if (aktif is Personel)
            {
                tabControl1.TabPages.Remove(tabPuanOdul);
            }
            else if (aktif is Vatandas)
            {
                tabControl1.TabPages.Remove(tabAtikGiris);
                tabControl1.TabPages.Remove(tabRaporlar);
                grpYeniVatandas.Visible = false;
            }
        }

        private void VatandasListeleriniGuncelle()
        {
            lstVatandaslar.Items.Clear();
            cmbVatandasSec.Items.Clear();

            if (SistemVerileri.AktifKullanici is Vatandas aktifVatandas)
            {
                lstVatandaslar.Items.Add(aktifVatandas.BilgiGetir());
                lstVatandaslar.SelectedIndex = 0;
                return;
            }

            foreach (Vatandas v in SistemVerileri.Vatandaslar)
            {
                lstVatandaslar.Items.Add(v.BilgiGetir());
                cmbVatandasSec.Items.Add(v.AdSoyad + " (" + v.ToplamPuan + " Puan)");
            }

            if (cmbVatandasSec.Items.Count > 0)
                cmbVatandasSec.SelectedIndex = 0;
        }

        private void AlanlariTemizle(Control kapsayici)
        {
            foreach (Control nesne in kapsayici.Controls)
            {
                if (nesne is TextBox)
                {
                    nesne.Text = "";
                }
                else if (nesne is GroupBox)
                {
                    AlanlariTemizle(nesne);
                }
            }
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            if (SistemVerileri.AktifKullanici != null)
            {
                MessageBox.Show(SistemVerileri.AktifKullanici.CikisMesaji(), "Oturum Kapatıldı");
                SistemVerileri.AktifKullanici = null;
            }

            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private void btnAtikKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbVatandasSec.SelectedIndex == -1)
                {
                    MessageBox.Show("Lütfen önce bir vatandaş seçin!");
                    return;
                }

                string kod = txtKutuKodu.Text.Trim().ToUpper();
                double agirlik = Convert.ToDouble(txtAgirlik.Text);
                int doluluk = Convert.ToInt32(txtDoluluk.Text);
                string secilenTur = cmbAtikTuru.SelectedItem?.ToString() ?? "";

                Atik? yeniAtik = null;

                if (secilenTur == "Plastik")
                {
                    if (!kod.StartsWith("PLS-"))
                        throw new Exception("Plastik kutu kodu 'PLS-' ile başlamalıdır! (Örn: PLS-01)");
                    yeniAtik = new PlastikAtik(kod, agirlik, doluluk);
                }
                else if (secilenTur == "Cam")
                {
                    if (!kod.StartsWith("CAM-"))
                        throw new Exception("Cam kutu kodu 'CAM-' ile başlamalıdır! (Örn: CAM-01)");
                    yeniAtik = new CamAtik(kod, agirlik, doluluk);
                }
                else if (secilenTur == "Elektronik")
                {
                    if (!kod.StartsWith("ELK-"))
                        throw new Exception("Elektronik kutu kodu 'ELK-' ile başlamalıdır! (Örn: ELK-01)");
                    yeniAtik = new ElektronikAtik(kod, agirlik, doluluk, chkPilVarMi.Checked);
                }

                if (yeniAtik == null)
                    return;

                SistemVerileri.Atiklar.Add(yeniAtik);
                Vatandas seciliVatandas = SistemVerileri.Vatandaslar[cmbVatandasSec.SelectedIndex];
                double kazanilanPuan = yeniAtik.PuanHesapla();
                seciliVatandas.PuanEkle(kazanilanPuan);

                lstAtiklar.Items.Add(yeniAtik.BilgiYazdir());
                lblToplamKg.Text = "Toplam Geri Dönüşen: " + Atik.ToplamGeriDonusenKg + " kg";
                VatandasListeleriniGuncelle();
                AlanlariTemizle(tabAtikGiris);
                chkPilVarMi.Checked = false;

                MessageBox.Show(seciliVatandas.AdSoyad + " hesabına " + kazanilanPuan + " Yeşil Puan eklendi!", "İşlem Başarılı");
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen ağırlık ve doluluk oranına geçerli sayısal değerler girin!", "Format Hatası");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı");
            }
        }

        private void btnVatandasEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Vatandas yeniVatandas = new Vatandas(txtAdSoyad.Text, txtTcNo.Text);
                SistemVerileri.VatandasEkle(yeniVatandas);
                VatandasListeleriniGuncelle();
                AlanlariTemizle(tabPuanOdul);
                MessageBox.Show("Vatandaş kaydedildi. Giriş şifresi: 1234", "Bilgi");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Hatası");
            }
        }

        private void btnOdulAl_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbOdulSec.SelectedIndex == -1)
                {
                    MessageBox.Show("Lütfen bir ödül seçin!");
                    return;
                }

                Vatandas seciliVatandas;

                if (SistemVerileri.AktifKullanici is Vatandas aktifVatandas)
                {
                    seciliVatandas = aktifVatandas;
                }
                else
                {
                    if (lstVatandaslar.SelectedIndex == -1)
                    {
                        MessageBox.Show("Lütfen listeden bir vatandaş seçin!");
                        return;
                    }
                    seciliVatandas = SistemVerileri.Vatandaslar[lstVatandaslar.SelectedIndex];
                }

                Odul seciliOdul = SistemVerileri.Oduller[cmbOdulSec.SelectedIndex];

                seciliVatandas.PuanHarca(seciliOdul.GerekenPuan);
                lblOdulDurum.Text = seciliVatandas.AdSoyad + ", '" + seciliOdul.Ad + "' ödülünü aldı! Kalan puan: " + seciliVatandas.ToplamPuan;
                VatandasListeleriniGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Puan Yetersiz");
            }
        }

        private void btnAcilKutular_Click(object sender, EventArgs e)
        {
            lstRapor.Items.Clear();

            var acilKutular = from a in SistemVerileri.Atiklar
                              where a.ToplamaGerekliMi() == true
                              select a;

            foreach (Atik a in acilKutular)
            {
                lstRapor.Items.Add("[ACİL TOPLAMA] " + a.BilgiYazdir());
            }

            if (lstRapor.Items.Count == 0)
                lstRapor.Items.Add("Şu an doluluk oranı %80 ve üzerinde kutu bulunmuyor.");
        }

        private void btnHakKazananlar_Click(object sender, EventArgs e)
        {
            lstRapor.Items.Clear();

            var hakKazananlar = from v in SistemVerileri.Vatandaslar
                                where v.ToplamPuan >= 50
                                select v;

            foreach (Vatandas v in hakKazananlar)
            {
                lstRapor.Items.Add("[ÖDÜL HAKKI] " + v.BilgiGetir());
            }

            if (lstRapor.Items.Count == 0)
                lstRapor.Items.Add("Henüz 50 puan ve üzerine ulaşan vatandaş yok.");
        }

        private void btnFiltre_Click(object sender, EventArgs e)
        {
            lstRapor.Items.Clear();
            string arananTur = cmbFiltreTur.SelectedItem?.ToString() ?? "";

            var filtrelenenler = from a in SistemVerileri.Atiklar
                                 where a.AtikTuru == arananTur
                                 select a;

            foreach (Atik a in filtrelenenler)
            {
                lstRapor.Items.Add(a.BilgiYazdir());
            }

            if (lstRapor.Items.Count == 0)
                lstRapor.Items.Add(arananTur + " türünde kayıtlı atık bulunamadı.");
        }

        private void btnCikisYap_Click_1(object sender, EventArgs e)
        {
            if (SistemVerileri.AktifKullanici != null)
            {
                MessageBox.Show(SistemVerileri.AktifKullanici.CikisMesaji(), "Oturum Kapatıldı");
                SistemVerileri.AktifKullanici = null;
            }

            this.DialogResult = DialogResult.Retry;
            this.Close();   
        }
    }
}
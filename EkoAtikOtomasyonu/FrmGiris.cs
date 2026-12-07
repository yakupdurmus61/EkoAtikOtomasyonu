using System;
using System.Windows.Forms;
using EkoAtikLibrary.Models;

namespace EkoAtikOtomasyonu
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
            SistemVerileri.BaslangicVerileriniYukle();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            Kullanici? girisYapan = SistemVerileri.GirisYap(kullaniciAdi, sifre);

            if (girisYapan == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız");
                return;
            }

            this.Hide();
            Form1 anaForm = new Form1();
            DialogResult sonuc = anaForm.ShowDialog();

            if (sonuc == DialogResult.Retry)
            {
                txtKullaniciAdi.Text = "";
                txtSifre.Text = "";
                this.Show();
                txtKullaniciAdi.Focus();
            }
            else
            {
                Application.Exit();
            }
        }

        private void btnGirisYap_Click_1(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            Kullanici? girisYapan = SistemVerileri.GirisYap(kullaniciAdi, sifre);

            if (girisYapan == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız");
                return;
            }

            this.Hide();
            Form1 anaForm = new Form1();
            DialogResult sonuc = anaForm.ShowDialog();

            if (sonuc == DialogResult.Retry)
            {
                txtKullaniciAdi.Text = "";
                txtSifre.Text = "";
                this.Show();
                txtKullaniciAdi.Focus();
            }
            else
            {
                Application.Exit();
            }
        }
    }
}
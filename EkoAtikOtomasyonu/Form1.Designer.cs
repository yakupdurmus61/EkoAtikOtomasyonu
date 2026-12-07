namespace EkoAtikOtomasyonu
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPuanOdul = new TabPage();
            lblOdulDurum = new Label();
            label11 = new Label();
            btnOdulAl = new Button();
            cmbOdulSec = new ComboBox();
            label10 = new Label();
            lstVatandaslar = new ListBox();
            label9 = new Label();
            grpYeniVatandas = new GroupBox();
            btnVatandasEkle = new Button();
            txtTcNo = new TextBox();
            label8 = new Label();
            txtAdSoyad = new TextBox();
            label7 = new Label();
            tabRaporlar = new TabPage();
            lstRapor = new ListBox();
            label13 = new Label();
            btnFiltre = new Button();
            cmbFiltreTur = new ComboBox();
            label12 = new Label();
            btnHakKazananlar = new Button();
            btnAcilKutular = new Button();
            tabAtikGiris = new TabPage();
            lblToplamKg = new Label();
            lstAtiklar = new ListBox();
            label6 = new Label();
            btnAtikKaydet = new Button();
            chkPilVarMi = new CheckBox();
            txtDoluluk = new TextBox();
            label5 = new Label();
            txtAgirlik = new TextBox();
            label4 = new Label();
            cmbAtikTuru = new ComboBox();
            label3 = new Label();
            txtKutuKodu = new TextBox();
            label2 = new Label();
            cmbVatandasSec = new ComboBox();
            label1 = new Label();
            pnlUstBilgi = new Panel();
            btnCikisYap = new Button();
            lblAktifKullanici = new Label();
            tabControl1.SuspendLayout();
            tabPuanOdul.SuspendLayout();
            grpYeniVatandas.SuspendLayout();
            tabRaporlar.SuspendLayout();
            tabAtikGiris.SuspendLayout();
            pnlUstBilgi.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPuanOdul);
            tabControl1.Controls.Add(tabRaporlar);
            tabControl1.Controls.Add(tabAtikGiris);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 42);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(504, 544);
            tabControl1.TabIndex = 0;
            // 
            // tabPuanOdul
            // 
            tabPuanOdul.Controls.Add(lblOdulDurum);
            tabPuanOdul.Controls.Add(label11);
            tabPuanOdul.Controls.Add(btnOdulAl);
            tabPuanOdul.Controls.Add(cmbOdulSec);
            tabPuanOdul.Controls.Add(label10);
            tabPuanOdul.Controls.Add(lstVatandaslar);
            tabPuanOdul.Controls.Add(label9);
            tabPuanOdul.Controls.Add(grpYeniVatandas);
            tabPuanOdul.Location = new Point(4, 24);
            tabPuanOdul.Name = "tabPuanOdul";
            tabPuanOdul.Padding = new Padding(3);
            tabPuanOdul.Size = new Size(496, 516);
            tabPuanOdul.TabIndex = 1;
            tabPuanOdul.Text = "Vatandaş & Ödül";
            tabPuanOdul.UseVisualStyleBackColor = true;
            // 
            // lblOdulDurum
            // 
            lblOdulDurum.Location = new Point(20, 455);
            lblOdulDurum.Name = "lblOdulDurum";
            lblOdulDurum.Size = new Size(450, 40);
            lblOdulDurum.TabIndex = 7;
            lblOdulDurum.Text = "Henüz işlem yapılmadı.";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(20, 435);
            label11.Name = "label11";
            label11.Size = new Size(47, 15);
            label11.TabIndex = 6;
            label11.Text = "Durum:";
            // 
            // btnOdulAl
            // 
            btnOdulAl.BackColor = Color.DarkGray;
            btnOdulAl.FlatStyle = FlatStyle.Flat;
            btnOdulAl.ForeColor = Color.White;
            btnOdulAl.Location = new Point(20, 382);
            btnOdulAl.Name = "btnOdulAl";
            btnOdulAl.Size = new Size(450, 38);
            btnOdulAl.TabIndex = 5;
            btnOdulAl.Text = "SEÇİLİ ÖDÜLÜ AL";
            btnOdulAl.UseVisualStyleBackColor = false;
            // 
            // cmbOdulSec
            // 
            cmbOdulSec.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOdulSec.FormattingEnabled = true;
            cmbOdulSec.Location = new Point(20, 345);
            cmbOdulSec.Name = "cmbOdulSec";
            cmbOdulSec.Size = new Size(450, 23);
            cmbOdulSec.TabIndex = 4;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(20, 325);
            label10.Name = "label10";
            label10.Size = new Size(54, 15);
            label10.TabIndex = 3;
            label10.Text = "Ödül Seç";
            // 
            // lstVatandaslar
            // 
            lstVatandaslar.FormattingEnabled = true;
            lstVatandaslar.Location = new Point(20, 165);
            lstVatandaslar.Name = "lstVatandaslar";
            lstVatandaslar.Size = new Size(450, 139);
            lstVatandaslar.TabIndex = 2;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(20, 145);
            label9.Name = "label9";
            label9.Size = new Size(102, 15);
            label9.TabIndex = 1;
            label9.Text = "Kayıtlı Vatandaşlar";
            // 
            // grpYeniVatandas
            // 
            grpYeniVatandas.Controls.Add(btnVatandasEkle);
            grpYeniVatandas.Controls.Add(txtTcNo);
            grpYeniVatandas.Controls.Add(label8);
            grpYeniVatandas.Controls.Add(txtAdSoyad);
            grpYeniVatandas.Controls.Add(label7);
            grpYeniVatandas.Location = new Point(20, 15);
            grpYeniVatandas.Name = "grpYeniVatandas";
            grpYeniVatandas.Size = new Size(450, 115);
            grpYeniVatandas.TabIndex = 0;
            grpYeniVatandas.TabStop = false;
            grpYeniVatandas.Text = "Yeni Vatandaş Kaydı";
            // 
            // btnVatandasEkle
            // 
            btnVatandasEkle.BackColor = Color.DarkGray;
            btnVatandasEkle.FlatStyle = FlatStyle.Flat;
            btnVatandasEkle.ForeColor = Color.White;
            btnVatandasEkle.Location = new Point(285, 62);
            btnVatandasEkle.Name = "btnVatandasEkle";
            btnVatandasEkle.Size = new Size(145, 34);
            btnVatandasEkle.TabIndex = 4;
            btnVatandasEkle.Text = "VATANDAŞ KAYDET";
            btnVatandasEkle.UseVisualStyleBackColor = false;
            // 
            // txtTcNo
            // 
            txtTcNo.Location = new Point(95, 67);
            txtTcNo.Name = "txtTcNo";
            txtTcNo.Size = new Size(175, 23);
            txtTcNo.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 70);
            label8.Name = "label8";
            label8.Size = new Size(40, 15);
            label8.TabIndex = 2;
            label8.Text = "TC No";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(95, 27);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(335, 23);
            txtAdSoyad.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 30);
            label7.Name = "label7";
            label7.Size = new Size(57, 15);
            label7.TabIndex = 0;
            label7.Text = "Ad Soyad";
            // 
            // tabRaporlar
            // 
            tabRaporlar.Controls.Add(lstRapor);
            tabRaporlar.Controls.Add(label13);
            tabRaporlar.Controls.Add(btnFiltre);
            tabRaporlar.Controls.Add(cmbFiltreTur);
            tabRaporlar.Controls.Add(label12);
            tabRaporlar.Controls.Add(btnHakKazananlar);
            tabRaporlar.Controls.Add(btnAcilKutular);
            tabRaporlar.Location = new Point(4, 24);
            tabRaporlar.Name = "tabRaporlar";
            tabRaporlar.Size = new Size(496, 516);
            tabRaporlar.TabIndex = 2;
            tabRaporlar.Text = "Akıllı Raporlar";
            tabRaporlar.UseVisualStyleBackColor = true;
            // 
            // lstRapor
            // 
            lstRapor.FormattingEnabled = true;
            lstRapor.Location = new Point(20, 212);
            lstRapor.Name = "lstRapor";
            lstRapor.Size = new Size(450, 274);
            lstRapor.TabIndex = 6;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(20, 192);
            label13.Name = "label13";
            label13.Size = new Size(90, 15);
            label13.TabIndex = 5;
            label13.Text = "Rapor Sonuçları";
            // 
            // btnFiltre
            // 
            btnFiltre.BackColor = Color.DarkGray;
            btnFiltre.FlatStyle = FlatStyle.Flat;
            btnFiltre.ForeColor = Color.White;
            btnFiltre.Location = new Point(365, 144);
            btnFiltre.Name = "btnFiltre";
            btnFiltre.Size = new Size(105, 30);
            btnFiltre.TabIndex = 4;
            btnFiltre.Text = "Filtrele";
            btnFiltre.UseVisualStyleBackColor = false;
            // 
            // cmbFiltreTur
            // 
            cmbFiltreTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreTur.FormattingEnabled = true;
            cmbFiltreTur.Location = new Point(20, 148);
            cmbFiltreTur.Name = "cmbFiltreTur";
            cmbFiltreTur.Size = new Size(330, 23);
            cmbFiltreTur.TabIndex = 3;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(20, 128);
            label12.Name = "label12";
            label12.Size = new Size(97, 15);
            label12.TabIndex = 2;
            label12.Text = "Türe Göre Filtrele";
            // 
            // btnHakKazananlar
            // 
            btnHakKazananlar.BackColor = Color.DarkGray;
            btnHakKazananlar.FlatStyle = FlatStyle.Flat;
            btnHakKazananlar.ForeColor = Color.White;
            btnHakKazananlar.Location = new Point(20, 72);
            btnHakKazananlar.Name = "btnHakKazananlar";
            btnHakKazananlar.Size = new Size(450, 40);
            btnHakKazananlar.TabIndex = 1;
            btnHakKazananlar.Text = "ÖDÜL HAKKI KAZANANLAR (50+ Puan)";
            btnHakKazananlar.UseVisualStyleBackColor = false;
            // 
            // btnAcilKutular
            // 
            btnAcilKutular.BackColor = Color.ForestGreen;
            btnAcilKutular.FlatStyle = FlatStyle.Flat;
            btnAcilKutular.ForeColor = Color.White;
            btnAcilKutular.Location = new Point(20, 20);
            btnAcilKutular.Name = "btnAcilKutular";
            btnAcilKutular.Size = new Size(450, 40);
            btnAcilKutular.TabIndex = 0;
            btnAcilKutular.Text = "ACİL TOPLANACAK KUTULAR (%80+)";
            btnAcilKutular.UseVisualStyleBackColor = false;
            // 
            // tabAtikGiris
            // 
            tabAtikGiris.Controls.Add(lblToplamKg);
            tabAtikGiris.Controls.Add(lstAtiklar);
            tabAtikGiris.Controls.Add(label6);
            tabAtikGiris.Controls.Add(btnAtikKaydet);
            tabAtikGiris.Controls.Add(chkPilVarMi);
            tabAtikGiris.Controls.Add(txtDoluluk);
            tabAtikGiris.Controls.Add(label5);
            tabAtikGiris.Controls.Add(txtAgirlik);
            tabAtikGiris.Controls.Add(label4);
            tabAtikGiris.Controls.Add(cmbAtikTuru);
            tabAtikGiris.Controls.Add(label3);
            tabAtikGiris.Controls.Add(txtKutuKodu);
            tabAtikGiris.Controls.Add(label2);
            tabAtikGiris.Controls.Add(cmbVatandasSec);
            tabAtikGiris.Controls.Add(label1);
            tabAtikGiris.Location = new Point(4, 24);
            tabAtikGiris.Name = "tabAtikGiris";
            tabAtikGiris.Padding = new Padding(3);
            tabAtikGiris.Size = new Size(496, 516);
            tabAtikGiris.TabIndex = 0;
            tabAtikGiris.Text = "Atık Girişi";
            tabAtikGiris.UseVisualStyleBackColor = true;
            // 
            // lblToplamKg
            // 
            lblToplamKg.AutoSize = true;
            lblToplamKg.Location = new Point(20, 472);
            lblToplamKg.Name = "lblToplamKg";
            lblToplamKg.Size = new Size(149, 15);
            lblToplamKg.TabIndex = 14;
            lblToplamKg.Text = "Toplam Geri Dönüşen: 0 kg";
            // 
            // lstAtiklar
            // 
            lstAtiklar.FormattingEnabled = true;
            lstAtiklar.Location = new Point(20, 265);
            lstAtiklar.Name = "lstAtiklar";
            lstAtiklar.Size = new Size(450, 184);
            lstAtiklar.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 245);
            label6.Name = "label6";
            label6.Size = new Size(76, 15);
            label6.TabIndex = 12;
            label6.Text = "Kayıtlı Atıklar";
            // 
            // btnAtikKaydet
            // 
            btnAtikKaydet.BackColor = Color.ForestGreen;
            btnAtikKaydet.FlatStyle = FlatStyle.Flat;
            btnAtikKaydet.ForeColor = Color.White;
            btnAtikKaydet.Location = new Point(20, 190);
            btnAtikKaydet.Name = "btnAtikKaydet";
            btnAtikKaydet.Size = new Size(450, 40);
            btnAtikKaydet.TabIndex = 11;
            btnAtikKaydet.Text = "ATIK KAYDET VE PUAN EKLE";
            btnAtikKaydet.UseVisualStyleBackColor = false;
            // 
            // chkPilVarMi
            // 
            chkPilVarMi.AutoSize = true;
            chkPilVarMi.Location = new Point(335, 150);
            chkPilVarMi.Name = "chkPilVarMi";
            chkPilVarMi.Size = new Size(81, 19);
            chkPilVarMi.TabIndex = 10;
            chkPilVarMi.Text = "Pil İçeriyor";
            chkPilVarMi.UseVisualStyleBackColor = true;
            // 
            // txtDoluluk
            // 
            txtDoluluk.Location = new Point(175, 148);
            txtDoluluk.Name = "txtDoluluk";
            txtDoluluk.Size = new Size(140, 23);
            txtDoluluk.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(175, 128);
            label5.Name = "label5";
            label5.Size = new Size(69, 15);
            label5.TabIndex = 8;
            label5.Text = "Doluluk (%)";
            // 
            // txtAgirlik
            // 
            txtAgirlik.Location = new Point(20, 148);
            txtAgirlik.Name = "txtAgirlik";
            txtAgirlik.Size = new Size(140, 23);
            txtAgirlik.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 128);
            label4.Name = "label4";
            label4.Size = new Size(65, 15);
            label4.TabIndex = 6;
            label4.Text = "Ağırlık (kg)";
            // 
            // cmbAtikTuru
            // 
            cmbAtikTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAtikTuru.FormattingEnabled = true;
            cmbAtikTuru.Location = new Point(255, 92);
            cmbAtikTuru.Name = "cmbAtikTuru";
            cmbAtikTuru.Size = new Size(215, 23);
            cmbAtikTuru.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(255, 72);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 4;
            label3.Text = "Atık Türü";
            // 
            // txtKutuKodu
            // 
            txtKutuKodu.Location = new Point(20, 92);
            txtKutuKodu.Name = "txtKutuKodu";
            txtKutuKodu.Size = new Size(215, 23);
            txtKutuKodu.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 72);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 2;
            label2.Text = "Kutu Kodu";
            // 
            // cmbVatandasSec
            // 
            cmbVatandasSec.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVatandasSec.FormattingEnabled = true;
            cmbVatandasSec.Location = new Point(20, 35);
            cmbVatandasSec.Name = "cmbVatandasSec";
            cmbVatandasSec.Size = new Size(450, 23);
            cmbVatandasSec.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 15);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 0;
            label1.Text = "Vatandaş Seç";
            // 
            // pnlUstBilgi
            // 
            pnlUstBilgi.Controls.Add(btnCikisYap);
            pnlUstBilgi.Controls.Add(lblAktifKullanici);
            pnlUstBilgi.Dock = DockStyle.Top;
            pnlUstBilgi.Location = new Point(0, 0);
            pnlUstBilgi.Name = "pnlUstBilgi";
            pnlUstBilgi.Size = new Size(504, 42);
            pnlUstBilgi.TabIndex = 1;
            // 
            // btnCikisYap
            // 
            btnCikisYap.BackColor = Color.Firebrick;
            btnCikisYap.FlatStyle = FlatStyle.Flat;
            btnCikisYap.ForeColor = Color.White;
            btnCikisYap.Location = new Point(385, 7);
            btnCikisYap.Name = "btnCikisYap";
            btnCikisYap.Size = new Size(100, 28);
            btnCikisYap.TabIndex = 1;
            btnCikisYap.Text = "Çıkış Yap";
            btnCikisYap.UseVisualStyleBackColor = false;
            btnCikisYap.Click += btnCikisYap_Click_1;
            // 
            // lblAktifKullanici
            // 
            lblAktifKullanici.AutoSize = true;
            lblAktifKullanici.Location = new Point(15, 13);
            lblAktifKullanici.Name = "lblAktifKullanici";
            lblAktifKullanici.Size = new Size(83, 15);
            lblAktifKullanici.TabIndex = 0;
            lblAktifKullanici.Text = "Aktif Kullanıcı:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(504, 586);
            Controls.Add(tabControl1);
            Controls.Add(pnlUstBilgi);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EkoAtık - Akıllı Geri Dönüşüm ve Atık Yönetimi";
            tabControl1.ResumeLayout(false);
            tabPuanOdul.ResumeLayout(false);
            tabPuanOdul.PerformLayout();
            grpYeniVatandas.ResumeLayout(false);
            grpYeniVatandas.PerformLayout();
            tabRaporlar.ResumeLayout(false);
            tabRaporlar.PerformLayout();
            tabAtikGiris.ResumeLayout(false);
            tabAtikGiris.PerformLayout();
            pnlUstBilgi.ResumeLayout(false);
            pnlUstBilgi.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabAtikGiris;
        private TabPage tabPuanOdul;
        private TabPage tabRaporlar;
        private Label label4;
        private ComboBox cmbAtikTuru;
        private Label label3;
        private TextBox txtKutuKodu;
        private Label label2;
        private ComboBox cmbVatandasSec;
        private Label label1;
        private Label lblToplamKg;
        private ListBox lstAtiklar;
        private Label label6;
        private Button btnAtikKaydet;
        private CheckBox chkPilVarMi;
        private TextBox txtDoluluk;
        private Label label5;
        private TextBox txtAgirlik;
        private GroupBox grpYeniVatandas;
        private ComboBox cmbOdulSec;
        private Label label10;
        private ListBox lstVatandaslar;
        private Label label9;
        private Button btnVatandasEkle;
        private TextBox txtTcNo;
        private Label label8;
        private TextBox txtAdSoyad;
        private Label label7;
        private Label lblOdulDurum;
        private Label label11;
        private Button btnOdulAl;
        private Button btnFiltre;
        private ComboBox cmbFiltreTur;
        private Label label12;
        private Button btnHakKazananlar;
        private Button btnAcilKutular;
        private ListBox lstRapor;
        private Label label13;
        private Panel pnlUstBilgi;
        private Button btnCikisYap;
        private Label lblAktifKullanici;
    }
}

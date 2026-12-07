namespace EkoAtikOtomasyonu
{
    partial class FrmGiris
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtKullaniciAdi = new TextBox();
            label4 = new Label();
            txtSifre = new TextBox();
            btnGirisYap = new Button();
            lblTestBilgi = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.ForestGreen;
            label1.Location = new Point(30, 22);
            label1.Name = "label1";
            label1.Size = new Size(227, 25);
            label1.TabIndex = 0;
            label1.Text = "EKOATIK OTOMASYONU";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(30, 52);
            label2.Name = "label2";
            label2.Size = new Size(230, 15);
            label2.TabIndex = 1;
            label2.Text = "Sürdürülebilir Şehirler Atık ve Puan Sistemi";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 92);
            label3.Name = "label3";
            label3.Size = new Size(117, 15);
            label3.TabIndex = 2;
            label3.Text = "Kullanıcı Adı / TC No";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(30, 112);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.PlaceholderText = "admin, personel veya TC No";
            txtKullaniciAdi.Size = new Size(320, 23);
            txtKullaniciAdi.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 148);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 4;
            label4.Text = "Şifre";
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(30, 168);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(320, 23);
            txtSifre.TabIndex = 5;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.ForestGreen;
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.ForeColor = Color.White;
            btnGirisYap.Location = new Point(30, 210);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(320, 38);
            btnGirisYap.TabIndex = 6;
            btnGirisYap.Text = "GİRİŞ YAP";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click_1;
            // 
            // lblTestBilgi
            // 
            lblTestBilgi.AutoSize = true;
            lblTestBilgi.ForeColor = Color.Gray;
            lblTestBilgi.Location = new Point(30, 262);
            lblTestBilgi.Name = "lblTestBilgi";
            lblTestBilgi.Size = new Size(265, 15);
            lblTestBilgi.TabIndex = 7;
            lblTestBilgi.Text = "Test: admin / personel / 11111111111 (Şifre: 1234)";
            // 
            // FrmGiris
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 306);
            Controls.Add(lblTestBilgi);
            Controls.Add(btnGirisYap);
            Controls.Add(txtSifre);
            Controls.Add(label4);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EkoAtık - Kullanıcı Girişi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtKullaniciAdi;
        private Label label4;
        private TextBox txtSifre;
        private Button btnGirisYap;
        private Label lblTestBilgi;
    }
}
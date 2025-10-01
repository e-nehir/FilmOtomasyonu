namespace FilmOtomasyonu
{
    partial class frAnaSayfa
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
            panel1 = new Panel();
            btnSalon = new Button();
            btnFilm = new Button();
            btnSeans = new Button();
            btnListe = new Button();
            btnCikis = new Button();
            btnSatis = new Button();
            panel2 = new Panel();
            comFiyat = new ComboBox();
            comFilmTarih = new ComboBox();
            comSeans = new ComboBox();
            dSatisTarih = new DateTimePicker();
            label2 = new Label();
            btnEkle = new Button();
            cbFilm = new ComboBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            txtKontuk = new TextBox();
            cbSalon = new ComboBox();
            lbUcret = new Label();
            lbSoyad = new Label();
            lbAd = new Label();
            lbKoltuk = new Label();
            lbSeans = new Label();
            lbTarih = new Label();
            lbSalon = new Label();
            lbFilm = new Label();
            panel3 = new Panel();
            label1 = new Label();
            comKoltukiptal = new ComboBox();
            btniptal = new Button();
            panel4 = new Panel();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            pResim = new PictureBox();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pResim).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.WindowFrame;
            panel1.BackgroundImageLayout = ImageLayout.Center;
            panel1.Location = new Point(3, 69);
            panel1.Name = "panel1";
            panel1.Size = new Size(292, 288);
            panel1.TabIndex = 0;
            // 
            // btnSalon
            // 
            btnSalon.BackColor = Color.FromArgb(255, 128, 0);
            btnSalon.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSalon.Location = new Point(32, 14);
            btnSalon.Name = "btnSalon";
            btnSalon.Size = new Size(75, 47);
            btnSalon.TabIndex = 1;
            btnSalon.Text = "Salon Ekle";
            btnSalon.UseVisualStyleBackColor = false;
            btnSalon.Click += btnSalon_Click;
            // 
            // btnFilm
            // 
            btnFilm.BackColor = Color.FromArgb(255, 128, 0);
            btnFilm.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnFilm.Location = new Point(132, 14);
            btnFilm.Name = "btnFilm";
            btnFilm.Size = new Size(75, 47);
            btnFilm.TabIndex = 2;
            btnFilm.Text = "Film Ekle";
            btnFilm.UseVisualStyleBackColor = false;
            btnFilm.Click += btnFilm_Click;
            // 
            // btnSeans
            // 
            btnSeans.BackColor = Color.FromArgb(255, 128, 0);
            btnSeans.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSeans.Location = new Point(222, 14);
            btnSeans.Name = "btnSeans";
            btnSeans.Size = new Size(75, 47);
            btnSeans.TabIndex = 3;
            btnSeans.Text = "Seans Ekle";
            btnSeans.UseVisualStyleBackColor = false;
            btnSeans.Click += btnSeans_Click;
            // 
            // btnListe
            // 
            btnListe.BackColor = Color.FromArgb(255, 128, 0);
            btnListe.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnListe.Location = new Point(313, 14);
            btnListe.Name = "btnListe";
            btnListe.Size = new Size(75, 42);
            btnListe.TabIndex = 4;
            btnListe.Text = "Senas Liste";
            btnListe.UseVisualStyleBackColor = false;
            btnListe.Click += btnListe_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.FromArgb(255, 128, 0);
            btnCikis.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnCikis.Location = new Point(485, 14);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(75, 42);
            btnCikis.TabIndex = 5;
            btnCikis.Text = "Çıkış";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // btnSatis
            // 
            btnSatis.BackColor = Color.FromArgb(255, 128, 0);
            btnSatis.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSatis.Location = new Point(404, 14);
            btnSatis.Name = "btnSatis";
            btnSatis.Size = new Size(75, 42);
            btnSatis.TabIndex = 6;
            btnSatis.Text = "Satışlar";
            btnSatis.UseVisualStyleBackColor = false;
            btnSatis.Click += btnSatis_Click;
            // 
            // panel2
            // 
            panel2.BackgroundImage = Properties.Resources.fim;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(comFiyat);
            panel2.Controls.Add(comFilmTarih);
            panel2.Controls.Add(comSeans);
            panel2.Controls.Add(dSatisTarih);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnEkle);
            panel2.Controls.Add(cbFilm);
            panel2.Controls.Add(txtSoyad);
            panel2.Controls.Add(txtAd);
            panel2.Controls.Add(txtKontuk);
            panel2.Controls.Add(cbSalon);
            panel2.Controls.Add(lbUcret);
            panel2.Controls.Add(lbSoyad);
            panel2.Controls.Add(lbAd);
            panel2.Controls.Add(lbKoltuk);
            panel2.Controls.Add(lbSeans);
            panel2.Controls.Add(lbTarih);
            panel2.Controls.Add(lbSalon);
            panel2.Controls.Add(lbFilm);
            panel2.Location = new Point(566, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(231, 326);
            panel2.TabIndex = 7;
            // 
            // comFiyat
            // 
            comFiyat.FormattingEnabled = true;
            comFiyat.Location = new Point(109, 228);
            comFiyat.Name = "comFiyat";
            comFiyat.Size = new Size(121, 23);
            comFiyat.Sorted = true;
            comFiyat.TabIndex = 18;
            // 
            // comFilmTarih
            // 
            comFilmTarih.FormattingEnabled = true;
            comFilmTarih.Location = new Point(105, 86);
            comFilmTarih.Name = "comFilmTarih";
            comFilmTarih.Size = new Size(121, 23);
            comFilmTarih.Sorted = true;
            comFilmTarih.TabIndex = 17;
            comFilmTarih.SelectedIndexChanged += comFilmTarih_SelectedIndexChanged;
            // 
            // comSeans
            // 
            comSeans.FormattingEnabled = true;
            comSeans.Location = new Point(105, 115);
            comSeans.Name = "comSeans";
            comSeans.Size = new Size(121, 23);
            comSeans.Sorted = true;
            comSeans.TabIndex = 16;
            comSeans.SelectedIndexChanged += comSeans_SelectedIndexChanged;
            // 
            // dSatisTarih
            // 
            dSatisTarih.Format = DateTimePickerFormat.Short;
            dSatisTarih.Location = new Point(109, 257);
            dSatisTarih.Name = "dSatisTarih";
            dSatisTarih.Size = new Size(117, 23);
            dSatisTarih.TabIndex = 13;
            dSatisTarih.Value = new DateTime(2025, 10, 1, 15, 45, 22, 0);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(11, 258);
            label2.Name = "label2";
            label2.Size = new Size(72, 17);
            label2.TabIndex = 12;
            label2.Text = "Satis Tarihi";
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.Silver;
            btnEkle.BackgroundImageLayout = ImageLayout.Stretch;
            btnEkle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnEkle.ForeColor = Color.Red;
            btnEkle.ImageAlign = ContentAlignment.MiddleRight;
            btnEkle.Location = new Point(105, 285);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(121, 36);
            btnEkle.TabIndex = 10;
            btnEkle.Text = "Bilet Sat";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // cbFilm
            // 
            cbFilm.FormattingEnabled = true;
            cbFilm.Location = new Point(109, 18);
            cbFilm.Name = "cbFilm";
            cbFilm.Size = new Size(121, 23);
            cbFilm.Sorted = true;
            cbFilm.TabIndex = 9;
            cbFilm.SelectedIndexChanged += cbFilm_SelectedIndexChanged;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(109, 199);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(100, 23);
            txtSoyad.TabIndex = 6;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(109, 171);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(100, 23);
            txtAd.TabIndex = 5;
            // 
            // txtKontuk
            // 
            txtKontuk.Enabled = false;
            txtKontuk.Location = new Point(109, 142);
            txtKontuk.Name = "txtKontuk";
            txtKontuk.Size = new Size(100, 23);
            txtKontuk.TabIndex = 4;
            // 
            // cbSalon
            // 
            cbSalon.FormattingEnabled = true;
            cbSalon.Location = new Point(109, 53);
            cbSalon.Name = "cbSalon";
            cbSalon.Size = new Size(121, 23);
            cbSalon.Sorted = true;
            cbSalon.TabIndex = 1;
            cbSalon.SelectedIndexChanged += cbSalon_SelectedIndexChanged;
            // 
            // lbUcret
            // 
            lbUcret.AutoSize = true;
            lbUcret.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbUcret.ForeColor = Color.FromArgb(255, 128, 0);
            lbUcret.Location = new Point(11, 234);
            lbUcret.Name = "lbUcret";
            lbUcret.Size = new Size(40, 17);
            lbUcret.TabIndex = 8;
            lbUcret.Text = "Ücret";
            // 
            // lbSoyad
            // 
            lbSoyad.AutoSize = true;
            lbSoyad.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbSoyad.ForeColor = Color.FromArgb(255, 128, 0);
            lbSoyad.Location = new Point(11, 205);
            lbSoyad.Name = "lbSoyad";
            lbSoyad.Size = new Size(45, 17);
            lbSoyad.TabIndex = 7;
            lbSoyad.Text = "Soyad";
            // 
            // lbAd
            // 
            lbAd.AutoSize = true;
            lbAd.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbAd.ForeColor = Color.FromArgb(255, 128, 0);
            lbAd.Location = new Point(11, 177);
            lbAd.Name = "lbAd";
            lbAd.Size = new Size(25, 17);
            lbAd.TabIndex = 6;
            lbAd.Text = "Ad";
            // 
            // lbKoltuk
            // 
            lbKoltuk.AutoSize = true;
            lbKoltuk.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbKoltuk.ForeColor = Color.FromArgb(255, 128, 0);
            lbKoltuk.Location = new Point(11, 148);
            lbKoltuk.Name = "lbKoltuk";
            lbKoltuk.Size = new Size(69, 17);
            lbKoltuk.TabIndex = 5;
            lbKoltuk.Text = "Koltuk No";
            // 
            // lbSeans
            // 
            lbSeans.AutoSize = true;
            lbSeans.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbSeans.ForeColor = Color.FromArgb(255, 128, 0);
            lbSeans.Location = new Point(11, 119);
            lbSeans.Name = "lbSeans";
            lbSeans.Size = new Size(34, 17);
            lbSeans.TabIndex = 4;
            lbSeans.Text = "Saat";
            // 
            // lbTarih
            // 
            lbTarih.AutoSize = true;
            lbTarih.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbTarih.ForeColor = Color.FromArgb(255, 128, 0);
            lbTarih.Location = new Point(11, 87);
            lbTarih.Name = "lbTarih";
            lbTarih.Size = new Size(69, 17);
            lbTarih.TabIndex = 3;
            lbTarih.Text = "Film Tarihi";
            // 
            // lbSalon
            // 
            lbSalon.AutoSize = true;
            lbSalon.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbSalon.ForeColor = Color.FromArgb(255, 128, 0);
            lbSalon.Location = new Point(11, 56);
            lbSalon.Name = "lbSalon";
            lbSalon.Size = new Size(65, 17);
            lbSalon.TabIndex = 2;
            lbSalon.Text = "Salon Adı";
            // 
            // lbFilm
            // 
            lbFilm.AutoSize = true;
            lbFilm.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbFilm.ForeColor = Color.FromArgb(255, 128, 0);
            lbFilm.Location = new Point(11, 21);
            lbFilm.Name = "lbFilm";
            lbFilm.Size = new Size(57, 17);
            lbFilm.TabIndex = 1;
            lbFilm.Text = "Film Adı";
            // 
            // panel3
            // 
            panel3.BackgroundImage = Properties.Resources.fim;
            panel3.BackgroundImageLayout = ImageLayout.None;
            panel3.Controls.Add(label1);
            panel3.Controls.Add(comKoltukiptal);
            panel3.Controls.Add(btniptal);
            panel3.Location = new Point(566, 344);
            panel3.Name = "panel3";
            panel3.Size = new Size(231, 100);
            panel3.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveBorder;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.FromArgb(192, 0, 0);
            label1.Location = new Point(11, 15);
            label1.Name = "label1";
            label1.Size = new Size(71, 19);
            label1.TabIndex = 2;
            label1.Text = "Koltuk No";
            // 
            // comKoltukiptal
            // 
            comKoltukiptal.FormattingEnabled = true;
            comKoltukiptal.Location = new Point(101, 14);
            comKoltukiptal.Name = "comKoltukiptal";
            comKoltukiptal.Size = new Size(121, 23);
            comKoltukiptal.Sorted = true;
            comKoltukiptal.TabIndex = 1;
            // 
            // btniptal
            // 
            btniptal.BackColor = Color.Red;
            btniptal.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btniptal.ForeColor = Color.White;
            btniptal.Location = new Point(147, 67);
            btniptal.Name = "btniptal";
            btniptal.Size = new Size(75, 27);
            btniptal.TabIndex = 0;
            btniptal.Text = "Bilet İptal";
            btniptal.UseVisualStyleBackColor = false;
            btniptal.Click += btniptal_Click;
            // 
            // panel4
            // 
            panel4.BackgroundImage = Properties.Resources.fim;
            panel4.BackgroundImageLayout = ImageLayout.None;
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(checkBox2);
            panel4.Controls.Add(checkBox1);
            panel4.Location = new Point(12, 382);
            panel4.Name = "panel4";
            panel4.Size = new Size(548, 56);
            panel4.TabIndex = 9;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.ForeColor = Color.Red;
            checkBox2.Location = new Point(41, 10);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(88, 19);
            checkBox2.TabIndex = 1;
            checkBox2.Text = "Dolu Koltuk";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(392, 10);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(82, 19);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "Boş Koltuk";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // pResim
            // 
            pResim.BackgroundImage = Properties.Resources.fim;
            pResim.BackgroundImageLayout = ImageLayout.Stretch;
            pResim.Location = new Point(301, 69);
            pResim.Name = "pResim";
            pResim.Size = new Size(259, 288);
            pResim.TabIndex = 10;
            pResim.TabStop = false;
            // 
            // frAnaSayfa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fim;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(pResim);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(btnSatis);
            Controls.Add(btnCikis);
            Controls.Add(btnListe);
            Controls.Add(btnSeans);
            Controls.Add(btnFilm);
            Controls.Add(btnSalon);
            Controls.Add(panel1);
            Name = "frAnaSayfa";
            Text = "Form1";
            Load += frAnaSayfa_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pResim).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnSalon;
        private Button btnFilm;
        private Button btnSeans;
        private Button btnListe;
        private Button btnCikis;
        private Button btnSatis;
        private Panel panel2;
        private Label lbUcret;
        private Label lbSoyad;
        private Label lbAd;
        private Label lbKoltuk;
        private Label lbSeans;
        private Label lbTarih;
        private Label lbSalon;
        private Label lbFilm;
        private TextBox txtSoyad;
        private TextBox txtAd;
        private TextBox txtKontuk;
        private ComboBox cbSalon;
        private Panel panel3;
        private Button btniptal;
        private Label label1;
        private ComboBox comKoltukiptal;
        private Panel panel4;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private ComboBox cbFilm;
        private PictureBox pResim;
        private Button btnEkle;
        private DateTimePicker dSatisTarih;
        private Label label2;
        private ComboBox comSeans;
        private ComboBox comFilmTarih;
        private ComboBox comFiyat;
    }
}

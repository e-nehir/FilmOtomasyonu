namespace FilmOtomasyonu
{
    partial class frSinema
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frSinema));
            lbFilm = new Label();
            lbYont = new Label();
            lbTur = new Label();
            lbSure = new Label();
            lbTarih = new Label();
            txtFilmAdi = new TextBox();
            txtYont = new TextBox();
            txtSure = new TextBox();
            btnKayit = new Button();
            ımageList1 = new ImageList(components);
            btnAfis = new Button();
            openFileDialog1 = new OpenFileDialog();
            pictureBox1 = new PictureBox();
            txtYapimYil = new TextBox();
            label2 = new Label();
            dtarih = new DateTimePicker();
            comTuru = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lbFilm
            // 
            lbFilm.AutoSize = true;
            lbFilm.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbFilm.ForeColor = Color.FromArgb(255, 128, 0);
            lbFilm.Location = new Point(12, 57);
            lbFilm.Name = "lbFilm";
            lbFilm.Size = new Size(61, 17);
            lbFilm.TabIndex = 0;
            lbFilm.Text = "Film Ekle";
            // 
            // lbYont
            // 
            lbYont.AutoSize = true;
            lbYont.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbYont.ForeColor = Color.FromArgb(255, 128, 0);
            lbYont.Location = new Point(12, 86);
            lbYont.Name = "lbYont";
            lbYont.Size = new Size(70, 17);
            lbYont.TabIndex = 1;
            lbYont.Text = "Yönetmen";
            // 
            // lbTur
            // 
            lbTur.AutoSize = true;
            lbTur.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbTur.ForeColor = Color.FromArgb(255, 128, 0);
            lbTur.Location = new Point(12, 115);
            lbTur.Name = "lbTur";
            lbTur.Size = new Size(64, 17);
            lbTur.TabIndex = 2;
            lbTur.Text = "Film Türü";
            // 
            // lbSure
            // 
            lbSure.AutoSize = true;
            lbSure.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbSure.ForeColor = Color.FromArgb(255, 128, 0);
            lbSure.Location = new Point(12, 145);
            lbSure.Name = "lbSure";
            lbSure.Size = new Size(35, 17);
            lbSure.TabIndex = 3;
            lbSure.Text = "Süre";
            // 
            // lbTarih
            // 
            lbTarih.AutoSize = true;
            lbTarih.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lbTarih.ForeColor = Color.FromArgb(255, 128, 0);
            lbTarih.Location = new Point(12, 174);
            lbTarih.Name = "lbTarih";
            lbTarih.Size = new Size(37, 17);
            lbTarih.TabIndex = 4;
            lbTarih.Text = "Tarih";
            // 
            // txtFilmAdi
            // 
            txtFilmAdi.Location = new Point(114, 51);
            txtFilmAdi.Name = "txtFilmAdi";
            txtFilmAdi.Size = new Size(159, 23);
            txtFilmAdi.TabIndex = 5;
            // 
            // txtYont
            // 
            txtYont.Location = new Point(114, 80);
            txtYont.Name = "txtYont";
            txtYont.Size = new Size(160, 23);
            txtYont.TabIndex = 6;
            // 
            // txtSure
            // 
            txtSure.Location = new Point(114, 139);
            txtSure.Name = "txtSure";
            txtSure.Size = new Size(160, 23);
            txtSure.TabIndex = 7;
            // 
            // btnKayit
            // 
            btnKayit.BackColor = Color.FromArgb(224, 224, 224);
            btnKayit.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKayit.ImageAlign = ContentAlignment.MiddleLeft;
            btnKayit.ImageKey = "kayit.png";
            btnKayit.ImageList = ımageList1;
            btnKayit.Location = new Point(181, 255);
            btnKayit.Name = "btnKayit";
            btnKayit.Size = new Size(75, 38);
            btnKayit.TabIndex = 10;
            btnKayit.Text = "Ekle";
            btnKayit.TextAlign = ContentAlignment.MiddleRight;
            btnKayit.UseVisualStyleBackColor = false;
            btnKayit.Click += btnKayit_Click;
            // 
            // ımageList1
            // 
            ımageList1.ColorDepth = ColorDepth.Depth32Bit;
            ımageList1.ImageStream = (ImageListStreamer)resources.GetObject("ımageList1.ImageStream");
            ımageList1.TransparentColor = Color.Transparent;
            ımageList1.Images.SetKeyName(0, "cikis.png");
            ımageList1.Images.SetKeyName(1, "duzelt.png");
            ımageList1.Images.SetKeyName(2, "kayit.png");
            ımageList1.Images.SetKeyName(3, "sil.png");
            ımageList1.Images.SetKeyName(4, "fim.jpg");
            // 
            // btnAfis
            // 
            btnAfis.BackColor = Color.FromArgb(224, 224, 224);
            btnAfis.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnAfis.ImageAlign = ContentAlignment.MiddleLeft;
            btnAfis.ImageKey = "duzelt.png";
            btnAfis.ImageList = ımageList1;
            btnAfis.Location = new Point(303, 255);
            btnAfis.Name = "btnAfis";
            btnAfis.Size = new Size(91, 36);
            btnAfis.TabIndex = 11;
            btnAfis.Text = "Afiş Seç";
            btnAfis.TextAlign = ContentAlignment.MiddleRight;
            btnAfis.UseVisualStyleBackColor = false;
            btnAfis.Click += btnAfis_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(294, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(240, 208);
            pictureBox1.TabIndex = 14;
            pictureBox1.TabStop = false;
            // 
            // txtYapimYil
            // 
            txtYapimYil.Location = new Point(112, 197);
            txtYapimYil.Name = "txtYapimYil";
            txtYapimYil.Size = new Size(161, 23);
            txtYapimYil.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(10, 203);
            label2.Name = "label2";
            label2.Size = new Size(66, 17);
            label2.TabIndex = 15;
            label2.Text = "Yapım Yılı";
            // 
            // dtarih
            // 
            dtarih.Format = DateTimePickerFormat.Short;
            dtarih.Location = new Point(117, 170);
            dtarih.Name = "dtarih";
            dtarih.Size = new Size(80, 23);
            dtarih.TabIndex = 18;
            // 
            // comTuru
            // 
            comTuru.FormattingEnabled = true;
            comTuru.Items.AddRange(new object[] { "Macera", "Komedi", "Romantik", "Drama" });
            comTuru.Location = new Point(117, 110);
            comTuru.Name = "comTuru";
            comTuru.Size = new Size(121, 23);
            comTuru.TabIndex = 20;
            // 
            // frSinema
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fim;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(comTuru);
            Controls.Add(dtarih);
            Controls.Add(txtYapimYil);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(btnAfis);
            Controls.Add(btnKayit);
            Controls.Add(txtSure);
            Controls.Add(txtYont);
            Controls.Add(txtFilmAdi);
            Controls.Add(lbTarih);
            Controls.Add(lbSure);
            Controls.Add(lbTur);
            Controls.Add(lbYont);
            Controls.Add(lbFilm);
            Name = "frSinema";
            Text = "frSinema";
            Load += frSinema_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbFilm;
        private Label lbYont;
        private Label lbTur;
        private Label lbSure;
        private Label lbTarih;
        private TextBox txtFilmAdi;
        private TextBox txtYont;
        private TextBox txtSure;
        private Button btnKayit;
        private Button btnAfis;
        private ImageList ımageList1;
        private OpenFileDialog openFileDialog1;
        private PictureBox pictureBox1;
        private TextBox txtYapimYil;
        private Label label2;
        private DateTimePicker dtarih;
        private ComboBox comTuru;
    }
}
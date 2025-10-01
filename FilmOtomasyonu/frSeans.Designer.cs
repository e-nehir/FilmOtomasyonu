namespace FilmOtomasyonu
{
    partial class frSeans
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
            cbFilm = new ComboBox();
            cbSalon = new ComboBox();
            dpTarih = new DateTimePicker();
            rb10 = new RadioButton();
            rb11 = new RadioButton();
            rb12 = new RadioButton();
            rb7 = new RadioButton();
            rb8 = new RadioButton();
            rb9 = new RadioButton();
            rb4 = new RadioButton();
            rb5 = new RadioButton();
            rb6 = new RadioButton();
            rb3 = new RadioButton();
            rb2 = new RadioButton();
            rb1 = new RadioButton();
            lbFilm = new Label();
            lbSalon = new Label();
            lbTarih = new Label();
            lbSaat = new Label();
            button1 = new Button();
            grSeans = new GroupBox();
            grSeans.SuspendLayout();
            SuspendLayout();
            // 
            // cbFilm
            // 
            cbFilm.FormattingEnabled = true;
            cbFilm.Location = new Point(166, 40);
            cbFilm.Name = "cbFilm";
            cbFilm.Size = new Size(138, 25);
            cbFilm.TabIndex = 0;
            // 
            // cbSalon
            // 
            cbSalon.FormattingEnabled = true;
            cbSalon.Location = new Point(166, 73);
            cbSalon.Name = "cbSalon";
            cbSalon.Size = new Size(138, 25);
            cbSalon.TabIndex = 1;
            cbSalon.SelectedIndexChanged += cbSalon_SelectedIndexChanged;
            // 
            // dpTarih
            // 
            dpTarih.Format = DateTimePickerFormat.Short;
            dpTarih.Location = new Point(166, 105);
            dpTarih.Name = "dpTarih";
            dpTarih.Size = new Size(83, 25);
            dpTarih.TabIndex = 2;
            dpTarih.ValueChanged += dpTarih_ValueChanged;
            // 
            // rb10
            // 
            rb10.AutoSize = true;
            rb10.Location = new Point(169, 117);
            rb10.Name = "rb10";
            rb10.Size = new Size(74, 21);
            rb10.TabIndex = 11;
            rb10.TabStop = true;
            rb10.Text = "20:00:00";
            rb10.UseVisualStyleBackColor = true;
            // 
            // rb11
            // 
            rb11.AutoSize = true;
            rb11.Location = new Point(93, 114);
            rb11.Name = "rb11";
            rb11.Size = new Size(72, 21);
            rb11.TabIndex = 10;
            rb11.TabStop = true;
            rb11.Text = "16:00:00";
            rb11.UseVisualStyleBackColor = true;
            // 
            // rb12
            // 
            rb12.AutoSize = true;
            rb12.Location = new Point(13, 109);
            rb12.Name = "rb12";
            rb12.Size = new Size(67, 21);
            rb12.TabIndex = 9;
            rb12.TabStop = true;
            rb12.Text = "9:00:00\r\n";
            rb12.UseVisualStyleBackColor = true;
            // 
            // rb7
            // 
            rb7.AutoSize = true;
            rb7.Location = new Point(169, 89);
            rb7.Name = "rb7";
            rb7.Size = new Size(72, 21);
            rb7.TabIndex = 8;
            rb7.TabStop = true;
            rb7.Text = "19:00:00";
            rb7.UseVisualStyleBackColor = true;
            // 
            // rb8
            // 
            rb8.AutoSize = true;
            rb8.Location = new Point(93, 86);
            rb8.Name = "rb8";
            rb8.Size = new Size(72, 21);
            rb8.TabIndex = 7;
            rb8.TabStop = true;
            rb8.Text = "15:00:00";
            rb8.UseVisualStyleBackColor = true;
            // 
            // rb9
            // 
            rb9.AutoSize = true;
            rb9.Location = new Point(13, 81);
            rb9.Name = "rb9";
            rb9.Size = new Size(72, 21);
            rb9.TabIndex = 6;
            rb9.TabStop = true;
            rb9.Text = "10:00:00";
            rb9.UseVisualStyleBackColor = true;
            // 
            // rb4
            // 
            rb4.AutoSize = true;
            rb4.Location = new Point(169, 51);
            rb4.Name = "rb4";
            rb4.Size = new Size(72, 21);
            rb4.TabIndex = 5;
            rb4.TabStop = true;
            rb4.Text = "18:00:00";
            rb4.UseVisualStyleBackColor = true;
            // 
            // rb5
            // 
            rb5.AutoSize = true;
            rb5.Location = new Point(93, 47);
            rb5.Name = "rb5";
            rb5.Size = new Size(72, 21);
            rb5.TabIndex = 4;
            rb5.TabStop = true;
            rb5.Text = "14:00:00";
            rb5.UseVisualStyleBackColor = true;
            // 
            // rb6
            // 
            rb6.AutoSize = true;
            rb6.Location = new Point(13, 43);
            rb6.Name = "rb6";
            rb6.Size = new Size(70, 21);
            rb6.TabIndex = 3;
            rb6.TabStop = true;
            rb6.Text = "11:00:00";
            rb6.UseVisualStyleBackColor = true;
            // 
            // rb3
            // 
            rb3.AutoSize = true;
            rb3.Location = new Point(169, 14);
            rb3.Name = "rb3";
            rb3.Size = new Size(72, 21);
            rb3.TabIndex = 2;
            rb3.TabStop = true;
            rb3.Text = "17:00:00";
            rb3.UseVisualStyleBackColor = true;
            // 
            // rb2
            // 
            rb2.AutoSize = true;
            rb2.Location = new Point(91, 14);
            rb2.Name = "rb2";
            rb2.Size = new Size(72, 21);
            rb2.TabIndex = 1;
            rb2.TabStop = true;
            rb2.Text = "13:00:00";
            rb2.UseVisualStyleBackColor = true;
            // 
            // rb1
            // 
            rb1.AutoSize = true;
            rb1.Location = new Point(13, 14);
            rb1.Name = "rb1";
            rb1.Size = new Size(72, 21);
            rb1.TabIndex = 0;
            rb1.TabStop = true;
            rb1.Text = "12:00:00";
            rb1.UseVisualStyleBackColor = true;
            // 
            // lbFilm
            // 
            lbFilm.AutoSize = true;
            lbFilm.Location = new Point(96, 40);
            lbFilm.Name = "lbFilm";
            lbFilm.Size = new Size(57, 17);
            lbFilm.TabIndex = 4;
            lbFilm.Text = "Film Adı";
            // 
            // lbSalon
            // 
            lbSalon.AutoSize = true;
            lbSalon.Location = new Point(96, 73);
            lbSalon.Name = "lbSalon";
            lbSalon.Size = new Size(65, 17);
            lbSalon.TabIndex = 5;
            lbSalon.Text = "Salon Adı";
            // 
            // lbTarih
            // 
            lbTarih.AutoSize = true;
            lbTarih.Location = new Point(96, 99);
            lbTarih.Name = "lbTarih";
            lbTarih.Size = new Size(37, 17);
            lbTarih.TabIndex = 6;
            lbTarih.Text = "Tarih";
            // 
            // lbSaat
            // 
            lbSaat.AutoSize = true;
            lbSaat.Location = new Point(96, 136);
            lbSaat.Name = "lbSaat";
            lbSaat.Size = new Size(34, 17);
            lbSaat.TabIndex = 7;
            lbSaat.Text = "Saat";
            // 
            // button1
            // 
            button1.ImageAlign = ContentAlignment.MiddleRight;
            button1.Location = new Point(166, 288);
            button1.Name = "button1";
            button1.Size = new Size(254, 34);
            button1.TabIndex = 8;
            button1.Text = "Ekle";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // grSeans
            // 
            grSeans.Controls.Add(rb10);
            grSeans.Controls.Add(rb4);
            grSeans.Controls.Add(rb11);
            grSeans.Controls.Add(rb1);
            grSeans.Controls.Add(rb12);
            grSeans.Controls.Add(rb2);
            grSeans.Controls.Add(rb7);
            grSeans.Controls.Add(rb3);
            grSeans.Controls.Add(rb8);
            grSeans.Controls.Add(rb6);
            grSeans.Controls.Add(rb9);
            grSeans.Controls.Add(rb5);
            grSeans.Location = new Point(166, 137);
            grSeans.Name = "grSeans";
            grSeans.Size = new Size(254, 145);
            grSeans.TabIndex = 9;
            grSeans.TabStop = false;
            // 
            // frSeans
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fim;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(914, 510);
            Controls.Add(grSeans);
            Controls.Add(button1);
            Controls.Add(lbSaat);
            Controls.Add(lbTarih);
            Controls.Add(lbSalon);
            Controls.Add(lbFilm);
            Controls.Add(dpTarih);
            Controls.Add(cbSalon);
            Controls.Add(cbFilm);
            Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            ForeColor = Color.FromArgb(255, 128, 0);
            Name = "frSeans";
            Text = "frSeans";
            Load += frSeans_Load;
            grSeans.ResumeLayout(false);
            grSeans.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbFilm;
        private ComboBox cbSalon;
        private DateTimePicker dpTarih;
        private Panel pnSatis;
        private RadioButton rb3;
        private RadioButton rb2;
        private RadioButton rb1;
        private RadioButton rb10;
        private RadioButton rb11;
        private RadioButton rb12;
        private RadioButton rb7;
        private RadioButton rb8;
        private RadioButton rb9;
        private RadioButton rb4;
        private RadioButton rb5;
        private RadioButton rb6;
        private Label lbFilm;
        private Label lbSalon;
        private Label lbTarih;
        private Label lbSaat;
        private Button button1;
        private GroupBox grSeans;
    }
}
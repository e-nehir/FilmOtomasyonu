namespace FilmOtomasyonu
{
    partial class frSalon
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frSalon));
            btnSalon = new Button();
            ımageList1 = new ImageList(components);
            lbSalon = new Label();
            txtSalonAdi = new TextBox();
            SuspendLayout();
            // 
            // btnSalon
            // 
            btnSalon.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSalon.ForeColor = Color.FromArgb(192, 0, 0);
            btnSalon.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalon.ImageIndex = 4;
            btnSalon.ImageList = ımageList1;
            btnSalon.Location = new Point(108, 101);
            btnSalon.Name = "btnSalon";
            btnSalon.Size = new Size(84, 43);
            btnSalon.TabIndex = 0;
            btnSalon.Text = "Ekle";
            btnSalon.TextAlign = ContentAlignment.MiddleRight;
            btnSalon.UseVisualStyleBackColor = true;
            btnSalon.Click += btnSalon_Click;
            // 
            // ımageList1
            // 
            ımageList1.ColorDepth = ColorDepth.Depth32Bit;
            ımageList1.ImageStream = (ImageListStreamer)resources.GetObject("ımageList1.ImageStream");
            ımageList1.TransparentColor = Color.Transparent;
            ımageList1.Images.SetKeyName(0, "cikis.png");
            ımageList1.Images.SetKeyName(1, "duzelt.png");
            ımageList1.Images.SetKeyName(2, "sil.png");
            ımageList1.Images.SetKeyName(3, "zat.png");
            ımageList1.Images.SetKeyName(4, "kayit.png");
            // 
            // lbSalon
            // 
            lbSalon.AutoSize = true;
            lbSalon.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lbSalon.ForeColor = Color.FromArgb(255, 128, 0);
            lbSalon.Location = new Point(18, 63);
            lbSalon.Name = "lbSalon";
            lbSalon.Size = new Size(69, 17);
            lbSalon.TabIndex = 1;
            lbSalon.Text = "Salon Ekle";
            // 
            // txtSalonAdi
            // 
            txtSalonAdi.Location = new Point(108, 60);
            txtSalonAdi.Name = "txtSalonAdi";
            txtSalonAdi.Size = new Size(100, 23);
            txtSalonAdi.TabIndex = 2;
            // 
            // frSalon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(284, 169);
            Controls.Add(txtSalonAdi);
            Controls.Add(lbSalon);
            Controls.Add(btnSalon);
            Name = "frSalon";
            Text = "frSalon";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSalon;
        private Label lbSalon;
        private TextBox txtSalonAdi;
        private ImageList ımageList1;
    }
}
namespace FilmOtomasyonu
{
    partial class frListe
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
            dglİste = new DataGridView();
            dpTarih = new DateTimePicker();
            btnListele = new Button();
            ((System.ComponentModel.ISupportInitialize)dglİste).BeginInit();
            SuspendLayout();
            // 
            // dglİste
            // 
            dglİste.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dglİste.Location = new Point(28, 64);
            dglİste.Name = "dglİste";
            dglİste.Size = new Size(653, 238);
            dglİste.TabIndex = 0;
            // 
            // dpTarih
            // 
            dpTarih.Format = DateTimePickerFormat.Short;
            dpTarih.Location = new Point(630, 35);
            dpTarih.Name = "dpTarih";
            dpTarih.Size = new Size(89, 23);
            dpTarih.TabIndex = 1;
            dpTarih.ValueChanged += dpTarih_ValueChanged;
            // 
            // btnListele
            // 
            btnListele.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnListele.Location = new Point(597, 317);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(122, 23);
            btnListele.TabIndex = 2;
            btnListele.Text = "Tüm Seanslar";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;
            // 
            // frListe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fim;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnListele);
            Controls.Add(dpTarih);
            Controls.Add(dglİste);
            Name = "frListe";
            Text = "frListe";
            ((System.ComponentModel.ISupportInitialize)dglİste).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dglİste;
        private DateTimePicker dpTarih;
        private Button btnListele;
    }
}
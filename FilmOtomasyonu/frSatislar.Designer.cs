namespace FilmOtomasyonu
{
    partial class frSatislar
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
            dgSatis = new DataGridView();
            dpTarih = new DateTimePicker();
            lblToplam = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgSatis).BeginInit();
            SuspendLayout();
            // 
            // dgSatis
            // 
            dgSatis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgSatis.Location = new Point(27, 61);
            dgSatis.Name = "dgSatis";
            dgSatis.Size = new Size(737, 248);
            dgSatis.TabIndex = 0;
            // 
            // dpTarih
            // 
            dpTarih.Format = DateTimePickerFormat.Short;
            dpTarih.Location = new Point(684, 32);
            dpTarih.Name = "dpTarih";
            dpTarih.Size = new Size(80, 23);
            dpTarih.TabIndex = 1;
            dpTarih.ValueChanged += dpTarih_ValueChanged;
            // 
            // lblToplam
            // 
            lblToplam.AutoSize = true;
            lblToplam.Location = new Point(598, 326);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(10, 15);
            lblToplam.TabIndex = 2;
            lblToplam.Text = "l";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.Location = new Point(341, 315);
            button1.Name = "button1";
            button1.Size = new Size(75, 50);
            button1.TabIndex = 3;
            button1.Text = "Satiş listesi";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // frSatislar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fim;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(lblToplam);
            Controls.Add(dpTarih);
            Controls.Add(dgSatis);
            Name = "frSatislar";
            Text = "Satislar";
            Load += frSatislar_Load;
            ((System.ComponentModel.ISupportInitialize)dgSatis).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgSatis;
        private DateTimePicker dpTarih;
        private Label lblToplam;
        private Button button1;
    }
}
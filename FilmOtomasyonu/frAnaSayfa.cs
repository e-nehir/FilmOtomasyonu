using Microsoft.Data.SqlClient;
using System.Data;
using Button = System.Windows.Forms.Button;
using ComboBox = System.Windows.Forms.ComboBox;

namespace FilmOtomasyonu
{
    public partial class frAnaSayfa : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-FUSUN26\\NEHIR;Initial Catalog=SinemeDb;User ID=sa;Password=.;Encrypt=False");
        Data.SalonTableAdapters.SatisTableAdapter satis = new Data.SalonTableAdapters.SatisTableAdapter();
        public frAnaSayfa()
        {
            InitializeComponent();
        }
        private void FilmeAitKolGetir(ComboBox box, string filmAdi)
        {
            box.Items.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT KoltukNo FROM Satis WHERE KoltukNo = @FilmAdi", baglanti);
            komut.Parameters.AddWithValue("@FilmAdi", filmAdi);

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                box.Items.Add(dr["KoltukNo"].ToString());
            }
            baglanti.Close();
        }
        private void FilmeAitUcretGetir(ComboBox box, string filmAdi)
        {
            box.Items.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT Ucret FROM Film WHERE FilmAdi = @FilmAdi", baglanti);
            komut.Parameters.AddWithValue("@FilmAdi", filmAdi);

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                box.Items.Add(dr["Ucret"].ToString());
            }
            baglanti.Close();
        }

        private void SalonaAitKoltukGetir(ComboBox box, string Koltuk)
        {
            box.Items.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT KoltukNo FROM Satis WHERE SatisId = @SatisId", baglanti);
            komut.Parameters.AddWithValue("@SatisId", Koltuk);

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                box.Items.Add(dr["KoltukNo"].ToString());
            }
            baglanti.Close();
        }

        private void FilmeaitSaatGetir(ComboBox box, string filmAdi)
        {
            box.Items.Clear();
            if (baglanti.State == ConnectionState.Open)
                baglanti.Close();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT Tarih, Saat FROM Seans WHERE FilmAdi = @FilmAdi", baglanti);
            komut.Parameters.AddWithValue("@FilmAdi", filmAdi);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                string tarihStr = dr["Tarih"].ToString();
                string saatStr = dr["Saat"].ToString();

                if (!string.IsNullOrWhiteSpace(tarihStr) && !string.IsNullOrWhiteSpace(saatStr))
                {
                    if (DateTime.TryParse(tarihStr, out DateTime tarih) && DateTime.TryParse(saatStr, out DateTime saat))
                    {
                        DateTime seansTarihi = tarih.Date.Add(saat.TimeOfDay);
                        if (seansTarihi > DateTime.Now)
                        {
                            string saatGosterim = saat.ToString("HH:mm");
                            if (!box.Items.Contains(saatGosterim))
                            {
                                box.Items.Add(saatGosterim);
                            }
                        }
                    }
                }
            }
            baglanti.Close();
        }





        private void FilmeaitTarihGetir(ComboBox box, string text)
        {


            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT Tarih FROM Seans WHERE FilmAdi = @FilmAdi", baglanti);
            komut.Parameters.AddWithValue("@FilmAdi", text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                if (DateTime.Parse(dr["Tarih"].ToString()) >= DateTime.Parse(DateTime.Now.ToShortDateString()))
                {
                    if (!comFilmTarih.Items.Contains(dr["Tarih"].ToString()))
                    {
                        box.Items.Add(dr["Tarih"].ToString());
                    }
                }


            }
            baglanti.Close();
        }
        private void FilmeAitSalonGetir(ComboBox box, string filmAdi)
        {
            box.Items.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT SalonAdi , Tarih FROM Seans WHERE FilmAdi = @FilmAdi", baglanti);
            komut.Parameters.AddWithValue("@FilmAdi", filmAdi);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
                if (DateTime.Parse(dr["Tarih"].ToString()) >= DateTime.Parse(DateTime.Now.ToShortDateString()))
                {
                    if (!box.Items.Contains(dr["SalonAdi"].ToString()))
                    {
                        if (!string.IsNullOrEmpty(dr["SalonAdi"].ToString()))
                        {

                            box.Items.Add(dr["SalonAdi"].ToString());
                        }
                    }
                }
            baglanti.Close();
        }


        private void FilmGetir(ComboBox box)
        {
            box.Items.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT FilmAdi FROM Film", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                box.Items.Add(dr["FilmAdi"].ToString());
            }
            baglanti.Close();
        }


        int sayac = 0;
        private void frAnaSayfa_Load(object sender, EventArgs e)
        {
            FilmGetir(cbFilm); // Filmleri doldur
            DoluKoltuklariComboBoxaGetir(); // <-- ekledik // Dolu koltuklarý getir

        }

        private void yenidenRenklendir()
        {
            foreach (Control item in panel1.Controls)
            {
                if (item is Button btn)
                {
                    btn.BackColor = Color.White;
                }
            }
            sayac = 1;
            Bos_Koltuk();
        }
        private void btnYenile_Click(object sender, EventArgs e)
        {
            yenidenRenklendir();
            txtKontuk.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            comSeans.Items.Clear();
            comSeans.Text = string.Empty;
            comFilmTarih.Items.Clear();
            comKoltukiptal.Items.Clear();
            comKoltukiptal.Text = string.Empty;
            cbFilm.Text = string.Empty;
            cbSalon.Text = string.Empty;

            comFiyat.Text = string.Empty;
            comFiyat.Items.Clear();
            dSatisTarih.Value = DateTime.Now;
        }
            
    
        private void FilmAfisGoster()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT Resim FROM Film WHERE FilmAdi = @FilmAdi", baglanti);
            komut.Parameters.AddWithValue("@FilmAdi", cbFilm.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                pResim.ImageLocation = dr["Resim"].ToString();
            }
            baglanti.Close();
        }
        //ctrl r+m+l meto
        private void Bos_Koltuk()
        {
            sayac = 1;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 9; j++)
                {

                    Button btn = new Button();
                    btn.Text = sayac.ToString();
                    btn.Name = sayac.ToString();
                    btn.Size = new Size(30, 30);
                    btn.BackColor = Color.White;
                    btn.Location = new Point((j * 30 + 20), (i * 30 + 30));
                    //btn.Click += Btn_Click;
                    if (j == 4)
                    {
                        continue;

                    }
                    sayac++;
                    this.panel1.Controls.Add(btn);

                    btn.Click += Btn_Click;
                }
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {

            Button btn = (Button)sender;
            if (btn.BackColor == Color.White)
            {

                txtKontuk.Text = btn.Text;
            }


        }
        private void btnSalon_Click(object sender, EventArgs e)
        {
            frSalon frm = new frSalon();
            frm.ShowDialog();
        }

        private void btnFilm_Click(object sender, EventArgs e)
        {
            frSinema frm = new frSinema();
            frm.ShowDialog();
        }

        private void btnSeans_Click(object sender, EventArgs e)
        {
            frSeans frm = new frSeans();
            frm.ShowDialog();
        }

        private void btnListe_Click(object sender, EventArgs e)
        {
            frListe frm = new frListe();

            frm.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSatis_Click(object sender, EventArgs e)
        {
            frSatislar frSatislar = new frSatislar();
            frSatislar.ShowDialog();

        }

        private void cbFilm_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilmeAitSalonGetir(cbSalon, cbFilm.Text);
            FilmeAitUcretGetir(comFiyat, cbFilm.Text);
            FilmeaitTarihGetir(comFilmTarih, cbFilm.Text);
            FilmeaitSaatGetir(comSeans, cbFilm.Text);
            Bos_Koltuk();
            FilmAfisGoster();

            DoluKoltuklariComboBoxaGetir(); // <-

        }

        // Panel3'e filmleri ekle
     

        // Silme butonu için event

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtKontuk.Text) || string.IsNullOrEmpty(cbSalon.Text) || string.IsNullOrEmpty(cbFilm.Text) || string.IsNullOrEmpty(comFilmTarih.Text) || string.IsNullOrEmpty(comSeans.Text) || string.IsNullOrEmpty(txtAd.Text) || string.IsNullOrEmpty(txtSoyad.Text) || string.IsNullOrEmpty(comFiyat.Text))
            {
                MessageBox.Show("Lütfen tüm alanlarý doldurun.");
                return;
            }
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM Satis WHERE KoltukNo = @KoltukNo AND SalonAdi = @SalonAdi AND FilmAdi = @FilmAdi AND Tarih = @Tarih", baglanti);
            komut.Parameters.AddWithValue("@KoltukNo", txtKontuk.Text);
            komut.Parameters.AddWithValue("@SalonAdi", cbSalon.Text);
            komut.Parameters.AddWithValue("@FilmAdi", cbFilm.Text);
            komut.Parameters.AddWithValue("@Tarih", comFilmTarih.Text);
            int count = (int)komut.ExecuteScalar();
            if (count > 0)
            {
                MessageBox.Show("Bu koltuk zaten dolu. Lütfen baþka bir koltuk seçin.");
                baglanti.Close();
                return;
            }
            // Ayný koltuk numarasýnýn comKoltukiptal içinde olup olmadýðýný kontrol et


            // SatisEkle metodunun parametre sýrasý: KoltukNo, SalonAdi, FilmAdi, Tarih, Saat, Ad, Soyad, Ucret, SatisTarih
            // SatisTarih parametresi eksikti, dSatisTarih.Value.ToString() ile eklendi.
            satis.SatisEkle(
                txtKontuk.Text,                // KoltukNo
                cbSalon.Text,                  // SalonAdi
                cbFilm.Text,                   // FilmAdi
                comFilmTarih.Text,             // Tarih
                comSeans.Text,                 // Saat
                txtAd.Text,                    // Ad
                txtSoyad.Text,                 // Soyad
                comFiyat.Text,                 // Ucret
               dSatisTarih.Value.ToString("dd-MM-yyyy")  // SatisTarih
            );
            baglanti.Close();
            MessageBox.Show("Satýþ Baþarýyla Gerçekleþti");
           
            // Koltuklarý yeniden renklendir
            yenidenRenklendir();
            DoluKoltuklariComboBoxaGetir(); // <-- ekledik

            // Satýlan koltuðu kýrmýzýya boya
            foreach (Control item in panel1.Controls)
            {
                if (item is Button btn && btn.Name == txtKontuk.Text)
                {
                    btn.BackColor = Color.Red;
                    break;
                }
            }
            // Satýlan koltuðu ComboBox'a ekle
            if (!comKoltukiptal.Items.Contains(txtKontuk.Text))
            {
                comKoltukiptal.Items.Add(txtKontuk.Text);
            }
            foreach (Control item in panel2.Controls)
            {
                if (item is Button btn)
                {
                    if (item.BackColor == Color.Red)
                    {
                        comKoltukiptal.Items.Add(btn.Text);
                    }
                }
            }

            comFilmTarih.Items.Clear();
            comSeans.Text = string.Empty;
            txtAd.Clear();
            txtSoyad.Clear();
            txtKontuk.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            comFiyat.Items.Clear();
            comFiyat.Text = string.Empty;
            dSatisTarih.Value = DateTime.Now;
            cbFilm.Text = string.Empty;
            cbSalon.Text = string.Empty;

        }

        private void cbSalon_SelectedIndexChanged(object sender, EventArgs e)
        {


            DoluKoltuklariComboBoxaGetir();

        }




        private void comFilmTarih_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoluKoltuklariComboBoxaGetir(); // <-- ekledik
        }

        private void comSeans_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoluKoltuklariComboBoxaGetir(); // <-- ekledik
        }

        private void txtUcret_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void DoluKoltuklariComboBoxaGetir()
        {
            comKoltukiptal.Items.Clear();

            if (string.IsNullOrEmpty(cbFilm.Text) || string.IsNullOrEmpty(cbSalon.Text) || string.IsNullOrEmpty(comFilmTarih.Text))
                return;

            baglanti.Open();
            SqlCommand komut = new SqlCommand(
                "SELECT KoltukNo FROM Satis WHERE FilmAdi = @FilmAdi AND SalonAdi = @SalonAdi AND Tarih = @Tarih", baglanti);
            komut.Parameters.AddWithValue("@FilmAdi", cbFilm.Text);
            komut.Parameters.AddWithValue("@SalonAdi", cbSalon.Text);
            komut.Parameters.AddWithValue("@Tarih", comFilmTarih.Text);

            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                comKoltukiptal.Items.Add(dr["KoltukNo"].ToString());
            }
            dr.Close();
            baglanti.Close();
        }

       

        private void btniptal_Click(object sender, EventArgs e)
        {
if (comKoltukiptal.SelectedItem == null)
            {
                MessageBox.Show("Lütfen iptal edilecek koltuðu seçin.");
                return;
            }
baglanti.Open();

            try
            {
               
                // SatisÝptal metodunun parametre sýrasý: FilmAdi, SalonAdi, Tarih, Saat, KoltukNo
                    
                satis.SatisÝptal(cbFilm.Text, cbSalon.Text, comFilmTarih.Text, comSeans.Text, comKoltukiptal.Text);
      yenidenRenklendir();
                DoluKoltuklariComboBoxaGetir(); // <-- ekledik
                MessageBox.Show("Satýþ Ýptal Edildi");
                comKoltukiptal.Items.Clear();
                comKoltukiptal.Text = string.Empty;
                txtKontuk.Clear();
                txtAd.Clear();
                txtSoyad.Clear();
                comSeans.Items.Clear();
                comSeans.Text = string.Empty;
                comFilmTarih.Items.Clear();
                comKoltukiptal.Items.Clear();
                comKoltukiptal.Text = string.Empty;
                cbFilm.Text = string.Empty;
                cbSalon.Text = string.Empty;
                comFiyat.Text = string.Empty;
                comFiyat.Items.Clear();
                dSatisTarih.Value = DateTime.Now;
            }
            catch (Exception)
            {

              MessageBox.Show("Satýþ Ýptal Edilemedi");
            }
            baglanti.Close();
        }
           
    }
}

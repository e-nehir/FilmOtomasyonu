using System.Data.SqlClient;

namespace FilmOtomasyonu
{
    public partial class frSeans : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-FUSUN26\\NEHIR;Initial Catalog=SinemeDb;User ID=sa;Password=.;Encrypt=False");
        Data.SalonTableAdapters.SeansTableAdapter seans = new Data.SalonTableAdapters.SeansTableAdapter();
        public frSeans()
        {
            InitializeComponent();
        }

        private void frSeans_Load(object sender, EventArgs e)
        {
            FilmveSalonGoster(cbFilm, "FilmAdi", "SELECT FilmAdi FROM Film");
            FilmveSalonGoster(cbSalon, "SalonAdi", "SELECT SalonAdi FROM Salon");
        }
        private void Kaynak()
        {
            RadyoButonSec();

            // Seçilen salon ve tarih için seansları kontrol et
            // Seansları devre dışı bırak


            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT * FROM Seans WHERE SalonAdi = @SalonAdi and Tarih= @Tarih", baglanti);
            komut.Parameters.AddWithValue("@SalonAdi", cbSalon.Text);
            komut.Parameters.AddWithValue("@Tarih", dpTarih.Text);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read() == true)
            {
                foreach (Control item in grSeans.Controls)
                {
                    if (item.Text == dr["Saat"].ToString())
                    {
                        item.Enabled = false; // Seçili saatleri devre dışı bırak
                    }
                }

            }
            //Seçilen salon ve tarih için seansları kontrol et
            // Seansları devre dışı bırak
            baglanti.Close();


            // Seçilen salon ve tarih için seansları kontrol et
            // Seansları devre dışı bırak

            // Seçilen salon ve tarih için seansları kontrol et


        }
        private void FilmveSalonGoster(ComboBox combo, string film, string salon)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand(salon, baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read() == true)
            {
                combo.Items.Add(dr[film].ToString());
            }

            baglanti.Close();
        }
        private void dpTarih_ValueChanged(object sender, EventArgs e)
        {
            foreach (Control item in grSeans.Controls)
            {
                item.Enabled = true; // Tüm saatleri etkinleştir
            }
            DateTime bugün = DateTime.Parse(DateTime.Now.ToShortDateString());
            if (dpTarih.Value < bugün)
            {
                MessageBox.Show("Geçmiş Tarih Seçemezsiniz.", "Uyarı");
                dpTarih.Value = bugün;
            }
            DateTime yeni = DateTime.Parse(dpTarih.Text);
            if (yeni == bugün)
            {
                foreach (Control item1 in grSeans.Controls)
                {
                    if (DateTime.Parse(DateTime.Now.ToShortDateString()) > DateTime.Parse(item1.Text))
                    {
                        item1.Enabled = false; // Geçmiş saatleri devre dışı bırak
                    }

                }
                Kaynak();

            }
            else if (yeni > bugün)
            {

                Kaynak();


            }
            else if (yeni < bugün)
            {
                MessageBox.Show("Geçmiş Tarih Seçemezsiniz.", "Uyarı");
                dpTarih.Text = DateTime.Now.ToShortDateString();
            }


        }
        //ctrl+r+m+l metot 

        string secilenFilm = "";
        private void RadyoButonSec()
        {
            if (rb1.Checked)
            {
                secilenFilm = rb1.Text;
            }
            else if (rb2.Checked)
            {
                secilenFilm = rb2.Text;
            }
            else if (rb3.Checked)
            {
                secilenFilm = rb3.Text;
            }
            else if (rb4.Checked)
            {
                secilenFilm = rb4.Text;
            }
            else if (rb5.Checked)
            {
                secilenFilm = rb5.Text;
            }
            else if (rb6.Checked)
            {
                secilenFilm = rb6.Text;
            }
            else if (rb7.Checked)
            {
                secilenFilm = rb7.Text;
            }
            else if (rb8.Checked)
            {
                secilenFilm = rb8.Text;
            }
            else if (rb9.Checked)
            {
                secilenFilm = rb9.Text;
            }
            else if (rb10.Checked)
            {
                secilenFilm = rb10.Text;
            }
            else if (rb11.Checked)
            {
                secilenFilm = rb11.Text;
            }
            else if (rb12.Checked)
            {
                secilenFilm = rb12.Text;
            }
            else
            {
                secilenFilm = null;
            }

        }


        private void cbSalon_SelectedIndexChanged(object sender, EventArgs e)
        {
            dpTarih.Text = DateTime.Now.ToString("yyyy-MM-dd");



        }

        private void button1_Click(object sender, EventArgs e)
        {
            RadyoButonSec();


            baglanti.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO Seans (FilmAdi, SalonAdi, Tarih, Saat) VALUES (@FilmAdi, @SalonAdi, @Tarih, @Saat)", baglanti);
            komut.Parameters.AddWithValue("@FilmAdi", cbFilm.Text);
            komut.Parameters.AddWithValue("@SalonAdi", cbSalon.Text);
            komut.Parameters.AddWithValue("@Tarih", dpTarih.Text);
            komut.Parameters.AddWithValue("@Saat", secilenFilm);
            seans.SeansEkle(cbFilm.Text, cbSalon.Text, dpTarih.Text, secilenFilm);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Seans Eklendi", "Bilgi");
            foreach (Control item in grSeans.Controls)
            {
                item.Enabled = true; // Tüm saatleri etkinleştir
            }
            cbFilm.Text = "";
            cbSalon.Text = "";
            dpTarih.Text = DateTime.Now.ToString("yyyy-MM-dd");
            Kaynak();

        }
    }
}
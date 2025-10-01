using Microsoft.Data.SqlClient;

namespace FilmOtomasyonu
{
    public partial class frSalon : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-FUSUN26\\NEHIR;Initial Catalog=SinemeDb;User ID=sa;Password=.;Encrypt=False");


        public frSalon()
        {
            InitializeComponent();
        }
        Data.SalonTableAdapters.SalonTableAdapter salon = new Data.SalonTableAdapters.SalonTableAdapter();
        private void btnSalon_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                if (string.IsNullOrWhiteSpace(txtSalonAdi.Text))
                {
                    MessageBox.Show("Salon Adı Boş Bırakılamaz.");
                    return;
                }
                if (txtSalonAdi.Text.Length < 3)
                {
                    MessageBox.Show("Salon Adı En Az 3 Karakter Olmalıdır.");
                    return;
                }
                if (txtSalonAdi.Text.Length > 20)
                {
                    MessageBox.Show("Salon Adı En Fazla 20 Karakter Olmalıdır.");
                    return;
                }
                SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM Salon WHERE SalonAdi = @SalonAdi", baglanti);
                komut.Parameters.AddWithValue("@SalonAdi", txtSalonAdi.Text);

                int count = (int)komut.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Bu Salon Adı Zaten Mevcut.");
                    return;
                }


                salon.SalonEkle(txtSalonAdi.Text);
                MessageBox.Show("Salon Eklendi");
                txtSalonAdi.Clear();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Salon Eklenemedi. Lütfen Tekrar Deneyiniz.", ex.Message);
            }
            txtSalonAdi.Clear();
            baglanti.Close();
        }
    }
}
//dataset seçip sorgu listesi oluştur
//sorgu listesine sağ tıkla sorgu türü ekle
//sorgu türü ekle
//sorgu türü ekle
//         private void RadyoButonSec()
//         {
//             foreach (Control item in grSeans.Controls)
//             {    
//                 if (item is RadioButton radioButton && radioButton.Checked)
//                 {    
//                     seans.Saat = radioButton.Text;
//                     return; // İlk seçili radyo butonu bulunduktan sonra döngüyü sonlandır   
//                 }
//             }
//         }
//         private void btnKaydet_Click(object sender, EventArgs e)
//         {
//             try
//             {
//                 RadyoButonSec();

//                 if (string.IsNullOrWhiteSpace(cbFilm.Text) || string.IsNullOrWhiteSpace(cbSalon.Text))
//                 {
//                     MessageBox.Show("Lütfen Film ve Salon Seçiniz.");
//                     return;
//                 }

//                 if (string.IsNullOrWhiteSpace(dpTarih.Text))

//                 {

//                     MessageBox.Show("Lütfen Tarih Seçiniz.");

//                     return;
//                 }

//                 if (string.IsNullOrWhiteSpace(seans.Saat))
//                 {

//                     MessageBox.Show("Lütfen Saat Seçiniz."); 
//                     return;

//                 }

//                 baglanti.Open(); 
//                 SqlCommand komut = new SqlCommand("INSERT INTO Seans (FilmAdi, SalonAdi, Tarih, Saat) VALUES (@FilmAdi, @SalonAdi, @Tarih, @Saat)", baglanti);
//                 komut.Parameters.AddWithValue("@FilmAdi", cbFilm.Text);

//                 komut.Parameters.AddWithValue("@SalonAdi", cbSalon.Text);

//                 komut.Parameters.AddWithValue("@Tarih", dpTarih.Text);

//                 komut.Parameters.AddWithValue("@Saat", seans.Saat);

//                 komut.ExecuteNonQuery();


//                 MessageBox.Show("Seans Kaydedildi.");

//                 baglanti.Close();

//                 this.Close(); // Formu kapat

//             }
//             catch (Exception ex)

//             {

//                 MessageBox.Show("Hata: " + ex.Message);

//             }

//             finally

//             {


//                 if (baglanti.State == ConnectionState.Open)

//                 {

//                     baglanti.Close(); // Bağlantıyı kapat

//                 }

//             }

//         }

//         private void frSalon_Load(object sender, EventArgs e)

//         {


//             // Form yüklendiğinde yapılacak işlemler



//         }
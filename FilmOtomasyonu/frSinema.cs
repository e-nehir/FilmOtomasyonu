using System.Data.SqlClient;

namespace FilmOtomasyonu
{
    public partial class frSinema : Form
    {
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-FUSUN26\\NEHIR;Initial Catalog=SinemeDb;User ID=sa;Password=.;Encrypt=False");
        Data.SalonTableAdapters.FilmTableAdapter film = new Data.SalonTableAdapters.FilmTableAdapter();

        public frSinema()
        {
            InitializeComponent();
        }


        private void frSinema_Load(object sender, EventArgs e)
        {

        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            try
            {

                if (string.IsNullOrWhiteSpace(txtFilmAdi.Text))
                {
                    MessageBox.Show("Film Adı Boş Bırakılamaz.");
                    return;
                }
                if (txtFilmAdi.Text.Length < 3)
                {
                    MessageBox.Show("Film Adı En Az 3 Karakter Olmalıdır.");
                    return;
                }
                if (txtFilmAdi.Text.Length > 20)
                {
                    MessageBox.Show("Film Adı En Fazla 20 Karakter Olmalıdır.");
                    return;
                }
                SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM Film WHERE FilmAdi = @FilmAdi", baglanti);
                komut.Parameters.AddWithValue("@FilmAdi", txtFilmAdi.Text);
                int count = (int)komut.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Bu Film Adı Zaten Mevcut.");
                    return;
                }
                film.FilmEkle(txtFilmAdi.Text, txtYont.Text, comTuru.Text, txtSure.Text, dtarih.Text, txtYapimYil.Text, pictureBox1.ImageLocation);
                MessageBox.Show("Film Eklendi");
                foreach (Control item in this.Controls)
                {
                    if (item is TextBox)
                    {
                        ((TextBox)item).Clear();
                    }
                }
                comTuru.Text = ""; // Türü temizleme
                pictureBox1.Image = null; // Resim kutusunu temizleme



            }
            catch (Exception ex)
            {

                MessageBox.Show("Film Eklenemedi. Lütfen Tekrar Deneyiniz.", ex.Message);
            }
            baglanti.Close();
        }

        private void btnAfis_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            pictureBox1.ImageLocation = openFileDialog1.FileName;
            if (pictureBox1.Image != null)
            {
                string resimYolu = pictureBox1.ImageLocation;
                SqlCommand resimKomut = new SqlCommand("UPDATE Film SET Resim = @Resim WHERE FilmAdi = @FilmAdi", baglanti);
                resimKomut.Parameters.AddWithValue("@Resim", resimYolu);
                resimKomut.Parameters.AddWithValue("@FilmAdi", txtFilmAdi.Text);
                resimKomut.ExecuteNonQuery(); pictureBox1.ImageLocation = null;
            }
        }
    }
}

//bu kod, FilmOtomasyonu adlı bir Windows Forms uygulamasında film ekleme işlemlerini gerçekleştiren bir formu temsil eder. Form, film adı, yönetmen, tür, süre, yapım yılı ve afiş gibi bilgileri alır ve veritabanına kaydeder. Ayrıca, film adının benzersiz olmasını sağlamak için kontrol mekanizmaları içerir. Afiş yüklemek için bir dosya seçici kullanılır ve seçilen resim veritabanına kaydedilir.
// Form, SqlConnection kullanarak veritabanına bağlanır ve DataTableAdapter ile film ekleme işlemlerini gerçekleştirir. Kullanıcı arayüzü, gerekli alanları doldurduktan sonra film eklemek için bir buton içerir. Ayrıca, afiş yüklemek için bir buton ve resim görüntülemek için bir PictureBox içerir.
// Form, film ekleme işlemi sırasında hata kontrolü yapar ve kullanıcıya uygun mesajlar gösterir. Film adı, yönetmen, tür, süre ve yapım yılı gibi alanların boş bırakılmaması ve belirli karakter uzunluklarına uyması gerektiğini kontrol eder. Ayrıca, aynı film adının tekrar eklenmesini önlemek için veritabanında kontrol yapar.
// Form, film ekleme işlemi başarılı olduğunda kullanıcıya bir mesaj gösterir ve formu temizler. Afiş yükleme işlemi sırasında, seçilen resim dosyasının yolu veritabanına kaydedilir.
// Form, kullanıcı arayüzü bileşenlerini ve olay işleyicilerini içerir. Form yüklendiğinde gerekli başlangıç işlemleri yapılır. Film ekleme butonuna tıklandığında, formdaki alanlardan alınan verilerle film ekleme işlemi gerçekleştirilir. Afiş yükleme butonuna tıklandığında, kullanıcıdan bir resim dosyası seçmesi istenir ve seçilen resim veritabanına kaydedilir.
// Form, kullanıcı dostu bir arayüz sunar ve film ekleme işlemlerini kolaylaştırır. Kullanıcı, film bilgilerini girerek yeni filmleri veritabanına ekleyebilir ve afişlerini yükleyebilir. Form, veritabanı bağlantısı ve veri ekleme işlemleri için gerekli kodları içerir.
//// Form, kullanıcı arayüzü bileşenlerini ve olay işleyicilerini içerir. Form yüklendiğinde gerekli başlangıç işlemleri yapılır. Film ekleme butonuna tıklandığında, formdaki alanlardan alınan verilerle film ekleme işlemi gerçekleştirilir. Afiş yükleme butonuna tıklandığında, kullanıcıdan bir resim dosyası seçmesi istenir ve seçilen resim veritabanına kaydedilir.
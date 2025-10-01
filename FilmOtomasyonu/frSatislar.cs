using System.Data;
using System.Data.SqlClient;

namespace FilmOtomasyonu
{
    public partial class frSatislar : Form
    {
        public frSatislar()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-FUSUN26\\NEHIR;Initial Catalog=SinemeDb;User ID=sa;Password=.;Encrypt=False");
        Data.SalonTableAdapters.SatisTableAdapter satis = new Data.SalonTableAdapters.SatisTableAdapter();
        private void frSatislar_Load(object sender, EventArgs e)
        {
     
dgSatis.DataSource = satis.TariheGöreListele1(dpTarih.Text);
  ToplamUcret();
           SatislariListele();
        }
        //dataset seçip sorgu listesi oluştur
        //sağ tıkla yeni sorgu oluştur
        //sorgu listesine sağ tıkla sorgu türü select seçili olsun
        // SELECT Satis.* FROM Satis where SatisTarih like @SatisTarih
        //satişa göre tarih getir  listeleme için dataadapter kullanıldı

        //ctrl r+m+l meto
        private void ToplamUcret()
        {
            baglanti.Open();
            int toplam = 0;
            for (int i = 0; i < dgSatis.Rows.Count; i++)
            {
                var value = dgSatis.Rows[i].Cells["Ucret"].Value;
                if (value != null && int.TryParse(value.ToString(), out int ucret))
                {
                    toplam += ucret;
                }
            }
            //for (int i = 0; i < dgSatis.Rows.Count; i++)
            //{
            //    toplam += Convert.ToInt32(dgSatis.Rows[i].Cells["Ucret"].Value);
            //}
            lblToplam.Text = toplam.ToString();
            lblToplam.Visible = true;
            lblToplam.Text = "Toplam Gelir: " + toplam.ToString() + " TL";
            baglanti.Close();
        }
        private void SatislariListele()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand(
                "SELECT * FROM Satis ORDER BY SatisTarih DESC", baglanti);

            SqlDataReader dr = komut.ExecuteReader();
            // Burada dr ile verileri istediğiniz gibi işleyebilirsiniz.
            baglanti.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
         
// sirali ile devam edebilirsiniz.
            dgSatis.DataSource = satis.SatisListesi1();
            ToplamUcret();
            SatislariListele();

        }

        private void dpTarih_ValueChanged(object sender, EventArgs e)
        {// Tam eşleşme için:
         //var satislar = satis.TariheGöreListele1("2024-06-10 00:00:00");
         // SatisTarih formatı: "yyyy-MM-dd" veya "yyyy-MM-dd HH:mm:ss" olabilir.
         // Örneğin, sadece gün bazında
        
           
          
            dgSatis.DataSource = satis.TariheGöreListele1(dpTarih.Text);
            ToplamUcret();
            SatislariListele();
        }

        //tarihegöre listele için dataadapter kullanıldı
        //sağ tıkla yeni sorgu oluştur
        //sorgu listesine sağ tıkla sorgu türü ekle

        //
    }
}

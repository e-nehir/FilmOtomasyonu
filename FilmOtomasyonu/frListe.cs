using System.Data;
using System.Data.SqlClient;

namespace FilmOtomasyonu
{
    public partial class frListe : Form
    {
        public frListe()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-FUSUN26\\NEHIR;Initial Catalog=SinemeDb;User ID=sa;Password=.;Encrypt=False");
        DataTable dt = new DataTable();
        private void frListe_Load(object sender, EventArgs e)
        {
            Listele();
        }
        private void Listele()
        {
            try
            {
                baglanti.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Seans where Tarih like '" + dpTarih.Text + "'", baglanti);
                da.Fill(dt);
                dglİste.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }
        private void btnListele_Click(object sender, EventArgs e)
        {
            dt.Clear();
            dglİste.DataSource = null; // DataGridView'ı temizle
            Listele(); // Listele metodunu çağır

        }

        private void dpTarih_ValueChanged(object sender, EventArgs e)
        {
            Listele();
        }
    }
}

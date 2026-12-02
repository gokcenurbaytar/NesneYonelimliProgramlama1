using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneDB
{
    public partial class UyeForm : Form
    {
        Veritabani db = new Veritabani();
        int seciliUyeId = 0;

        private TextBox txtAdSoyad, txtTelefon, txtEposta;
        private Button btnKaydet, btnGuncelle, btnSil;
        private DataGridView dgvUyeler;

        public UyeForm()
        {
            //InitializeComponent();
            TasarimiOlustur();
        }

        private void TasarimiOlustur()
        {
            this.Text = "Üye İşlemleri";
            this.Size = new Size(800, 410);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblAd = new Label { Text = "Ad Soyad:", Location = new Point(20, 20), AutoSize = true };
            txtAdSoyad = new TextBox { Location = new Point(20, 40), Size = new Size(200, 25) };

            Label lblTel = new Label { Text = "Telefon:", Location = new Point(20, 75), AutoSize = true };
            txtTelefon = new TextBox { Location = new Point(20, 95), Size = new Size(200, 25) };

            Label lblEposta = new Label { Text = "E-Posta:", Location = new Point(20, 130), AutoSize = true };
            txtEposta = new TextBox { Location = new Point(20, 150), Size = new Size(200, 25) };

            btnKaydet = new Button { Text = "Kaydet", Location = new Point(20, 200), Size = new Size(200, 35) };
            btnGuncelle = new Button { Text = "Güncelle", Location = new Point(20, 245), Size = new Size(200, 35) };
            btnSil = new Button { Text = "Sil", Location = new Point(20, 290), Size = new Size(200, 35) };

            dgvUyeler = new DataGridView
            {
                Location = new Point(250, 20),
                Size = new Size(510, 320),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            this.Load += UyeForm_Load;
            btnKaydet.Click += btnKaydet_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            dgvUyeler.CellClick += dgvUyeler_CellClick;

            this.Controls.AddRange(new Control[]
            {
                lblAd, txtAdSoyad, lblTel, txtTelefon, lblEposta, txtEposta,
                btnKaydet, btnGuncelle, btnSil, dgvUyeler
            });
        }

        private void UyeForm_Load(object sender, EventArgs e)
        {
            UyeleriListele();
        }

        void UyeleriListele()
        {
            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Uyeler", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUyeler.DataSource = dt;
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Uye yeniUye = new Uye(txtAdSoyad.Text, txtTelefon.Text, txtEposta.Text);

            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Uyeler (AdSoyad, Telefon, Eposta) VALUES (@ad, @tel, @eposta)";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@ad", yeniUye.AdSoyad);
                cmd.Parameters.AddWithValue("@tel", yeniUye.Telefon);
                cmd.Parameters.AddWithValue("@eposta", yeniUye.Eposta);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Üye kaydedildi.");
            UyeleriListele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliUyeId == 0) return;

            Uye guncelUye = new Uye(seciliUyeId, txtAdSoyad.Text, txtTelefon.Text, txtEposta.Text);

            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE Uyeler SET AdSoyad=@ad, Telefon=@tel, Eposta=@eposta WHERE UyeID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@id", guncelUye.UyeID);
                cmd.Parameters.AddWithValue("@ad", guncelUye.AdSoyad);
                cmd.Parameters.AddWithValue("@tel", guncelUye.Telefon);
                cmd.Parameters.AddWithValue("@eposta", guncelUye.Eposta);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Üye güncellendi.");
            UyeleriListele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliUyeId == 0) return;

            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                baglanti.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Uyeler WHERE UyeID=@id", baglanti);
                cmd.Parameters.AddWithValue("@id", seciliUyeId);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Üye silindi.");
            UyeleriListele();
        }

        private void dgvUyeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUyeler.Rows[e.RowIndex];
                seciliUyeId = Convert.ToInt32(row.Cells["UyeID"].Value);
                txtAdSoyad.Text = row.Cells["AdSoyad"].Value.ToString();
                txtTelefon.Text = row.Cells["Telefon"].Value.ToString();
                txtEposta.Text = row.Cells["Eposta"].Value.ToString();
            }
        }
    }
}
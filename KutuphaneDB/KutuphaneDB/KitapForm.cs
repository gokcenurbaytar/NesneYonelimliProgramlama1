using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneDB
{
    public partial class KitapForm : Form
    {
        Veritabani db = new Veritabani();
        int seciliKitapId = 0;

        private TextBox txtKitapAdi, txtYazar, txtTur, txtStok, txtAra;
        private Button btnEkle, btnGuncelle, btnSil;
        private DataGridView dgvKitaplar;

        public KitapForm()
        {
            InitializeComponent();
            TasarimiOlustur();
        }

        private void TasarimiOlustur()
        {
            this.Text = "Kitap İşlemleri";
            this.Size = new Size(820, 440);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblAd = new Label { Text = "Kitap Adı:", Location = new Point(20, 20), AutoSize = true };
            txtKitapAdi = new TextBox { Location = new Point(20, 40), Size = new Size(200, 25) };

            Label lblYazar = new Label { Text = "Yazar:", Location = new Point(20, 75), AutoSize = true };
            txtYazar = new TextBox { Location = new Point(20, 95), Size = new Size(200, 25) };

            Label lblTur = new Label { Text = "Tür:", Location = new Point(20, 130), AutoSize = true };
            txtTur = new TextBox { Location = new Point(20, 150), Size = new Size(200, 25) };

            Label lblStok = new Label { Text = "Stok Adedi:", Location = new Point(20, 185), AutoSize = true };
            txtStok = new TextBox { Location = new Point(20, 205), Size = new Size(200, 25) };

            btnEkle = new Button { Text = "Ekle", Location = new Point(20, 250), Size = new Size(200, 35) };
            btnGuncelle = new Button { Text = "Güncelle", Location = new Point(20, 295), Size = new Size(200, 35) };
            btnSil = new Button { Text = "Sil", Location = new Point(20, 340), Size = new Size(200, 35) };

            Label lblAra = new Label { Text = "Kitap / Yazar Ara:", Location = new Point(250, 20), AutoSize = true };
            txtAra = new TextBox { Location = new Point(360, 17), Size = new Size(420, 25) };

            dgvKitaplar = new DataGridView
            {
                Location = new Point(250, 55),
                Size = new Size(530, 320),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            this.Load += KitapForm_Load;
            btnEkle.Click += btnEkle_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            txtAra.TextChanged += txtAra_TextChanged;
            dgvKitaplar.CellClick += dgvKitaplar_CellClick;

            this.Controls.AddRange(new Control[]
            {
                lblAd, txtKitapAdi, lblYazar, txtYazar, lblTur, txtTur, lblStok, txtStok,
                btnEkle, btnGuncelle, btnSil, lblAra, txtAra, dgvKitaplar
            });
        }

        private void KitapForm_Load(object sender, EventArgs e)
        {
            KitaplariListele();
        }

        void KitaplariListele(string arama = "")
        {
            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                string sorgu = "SELECT * FROM Kitaplar WHERE KitapAdi LIKE @ara OR Yazar LIKE @ara";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@ara", "%" + arama + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKitaplar.DataSource = dt;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtStok.Text, out int stok))
            {
                MessageBox.Show("Geçerli bir stok sayısı giriniz.");
                return;
            }

            Kitap yeniKitap = new Kitap(txtKitapAdi.Text, txtYazar.Text, txtTur.Text, stok);

            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Kitaplar (KitapAdi, Yazar, Tur, StokAdedi) VALUES (@ad, @yazar, @tur, @stok)";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@ad", yeniKitap.KitapAdi);
                cmd.Parameters.AddWithValue("@yazar", yeniKitap.Yazar);
                cmd.Parameters.AddWithValue("@tur", yeniKitap.Tur);
                cmd.Parameters.AddWithValue("@stok", yeniKitap.StokAdedi);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Kitap eklendi.");
            KitaplariListele();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliKitapId == 0 || !int.TryParse(txtStok.Text, out int stok)) return;

            Kitap guncelKitap = new Kitap(seciliKitapId, txtKitapAdi.Text, txtYazar.Text, txtTur.Text, stok);

            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE Kitaplar SET KitapAdi=@ad, Yazar=@yazar, Tur=@tur, StokAdedi=@stok WHERE KitapID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@id", guncelKitap.KitapID);
                cmd.Parameters.AddWithValue("@ad", guncelKitap.KitapAdi);
                cmd.Parameters.AddWithValue("@yazar", guncelKitap.Yazar);
                cmd.Parameters.AddWithValue("@tur", guncelKitap.Tur);
                cmd.Parameters.AddWithValue("@stok", guncelKitap.StokAdedi);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Kitap güncellendi.");
            KitaplariListele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliKitapId == 0) return;

            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                baglanti.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Kitaplar WHERE KitapID=@id", baglanti);
                cmd.Parameters.AddWithValue("@id", seciliKitapId);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Kitap silindi.");
            KitaplariListele();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            KitaplariListele(txtAra.Text);
        }

        private void dgvKitaplar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKitaplar.Rows[e.RowIndex];
                seciliKitapId = Convert.ToInt32(row.Cells["KitapID"].Value);
                txtKitapAdi.Text = row.Cells["KitapAdi"].Value.ToString();
                txtYazar.Text = row.Cells["Yazar"].Value.ToString();
                txtTur.Text = row.Cells["Tur"].Value.ToString();
                txtStok.Text = row.Cells["StokAdedi"].Value.ToString();
            }
        }
    }
}
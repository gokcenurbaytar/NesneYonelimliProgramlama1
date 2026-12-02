using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneDB
{
    public partial class OduncForm : Form
    {
        Veritabani db = new Veritabani();

        private ComboBox cmbUyeler, cmbKitaplar;
        private Button btnOduncVer, btnIadeAl;
        private DataGridView dgvOduncListesi;

        public OduncForm()
        {
            TasarimiOlustur();
        }

        private void TasarimiOlustur()
        {
            this.Text = "Ödünç ve İade İşlemleri";
            this.Size = new Size(820, 440);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblUye = new Label { Text = "Üye Seçin:", Location = new Point(20, 15), AutoSize = true };
            cmbUyeler = new ComboBox
            {
                Location = new Point(20, 35),
                Size = new Size(220, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblKitap = new Label { Text = "Kitap Seçin (Stokta Olanlar):", Location = new Point(260, 15), AutoSize = true };
            cmbKitaplar = new ComboBox
            {
                Location = new Point(260, 35),
                Size = new Size(220, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            btnOduncVer = new Button { Text = "Ödünç Ver", Location = new Point(500, 30), Size = new Size(130, 35) };
            btnIadeAl = new Button { Text = "Seçili Kitabı İade Al", Location = new Point(645, 30), Size = new Size(135, 35) };

            dgvOduncListesi = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(760, 300),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            this.Load += OduncForm_Load;
            btnOduncVer.Click += btnOduncVer_Click;
            btnIadeAl.Click += btnIadeAl_Click;

            this.Controls.AddRange(new Control[]
            {
                lblUye, cmbUyeler, lblKitap, cmbKitaplar, btnOduncVer, btnIadeAl, dgvOduncListesi
            });
        }

        private void OduncForm_Load(object sender, EventArgs e)
        {
            VerileriDoldur();
            OduncListele();
        }

        void VerileriDoldur()
        {
            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                SqlDataAdapter daUye = new SqlDataAdapter("SELECT UyeID, AdSoyad FROM Uyeler", baglanti);
                DataTable dtUye = new DataTable();
                daUye.Fill(dtUye);
                cmbUyeler.DisplayMember = "AdSoyad";
                cmbUyeler.ValueMember = "UyeID";
                cmbUyeler.DataSource = dtUye;

                SqlDataAdapter daKitap = new SqlDataAdapter("SELECT KitapID, KitapAdi FROM Kitaplar WHERE StokAdedi > 0", baglanti);
                DataTable dtKitap = new DataTable();
                daKitap.Fill(dtKitap);
                cmbKitaplar.DisplayMember = "KitapAdi";
                cmbKitaplar.ValueMember = "KitapID";
                cmbKitaplar.DataSource = dtKitap;
            }
        }

        void OduncListele()
        {
            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                string sorgu = @"SELECT o.OduncID, o.KitapID, u.AdSoyad, k.KitapAdi, o.AlisTarihi, o.IadeTarihi, o.Durum 
                                 FROM Odunc o
                                 INNER JOIN Uyeler u ON o.UyeID = u.UyeID
                                 INNER JOIN Kitaplar k ON o.KitapID = k.KitapID";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOduncListesi.DataSource = dt;
            }
        }

        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            if (cmbUyeler.SelectedValue == null || cmbKitaplar.SelectedValue == null)
            {
                MessageBox.Show("Lütfen üye ve stokta bulunan bir kitap seçin.");
                return;
            }

            int uyeId = Convert.ToInt32(cmbUyeler.SelectedValue);
            int kitapId = Convert.ToInt32(cmbKitaplar.SelectedValue);

            Odunc yeniOdunc = new Odunc(uyeId, kitapId, DateTime.Now);

            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Odunc (UyeID, KitapID, AlisTarihi, Durum) VALUES (@uye, @kitap, @tarih, @durum)";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@uye", yeniOdunc.UyeID);
                cmd.Parameters.AddWithValue("@kitap", yeniOdunc.KitapID);
                cmd.Parameters.AddWithValue("@tarih", yeniOdunc.AlisTarihi);
                cmd.Parameters.AddWithValue("@durum", yeniOdunc.Durum);
                cmd.ExecuteNonQuery();

                SqlCommand cmdStok = new SqlCommand("UPDATE Kitaplar SET StokAdedi = StokAdedi - 1 WHERE KitapID = @kitap", baglanti);
                cmdStok.Parameters.AddWithValue("@kitap", yeniOdunc.KitapID);
                cmdStok.ExecuteNonQuery();
            }

            MessageBox.Show("Kitap ödünç verildi.");
            VerileriDoldur();
            OduncListele();
        }

        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            if (dgvOduncListesi.CurrentRow == null) return;

            string durum = dgvOduncListesi.CurrentRow.Cells["Durum"].Value.ToString();
            if (durum == "İade Edildi")
            {
                MessageBox.Show("Bu kitap zaten iade edilmiş.");
                return;
            }

            int oduncId = Convert.ToInt32(dgvOduncListesi.CurrentRow.Cells["OduncID"].Value);
            int kitapId = Convert.ToInt32(dgvOduncListesi.CurrentRow.Cells["KitapID"].Value);

            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = "UPDATE Odunc SET IadeTarihi = @iade, Durum = 'İade Edildi' WHERE OduncID = @id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@iade", DateTime.Now);
                cmd.Parameters.AddWithValue("@id", oduncId);
                cmd.ExecuteNonQuery();

                SqlCommand cmdStok = new SqlCommand("UPDATE Kitaplar SET StokAdedi = StokAdedi + 1 WHERE KitapID = @kitap", baglanti);
                cmdStok.Parameters.AddWithValue("@kitap", kitapId);
                cmdStok.ExecuteNonQuery();
            }

            MessageBox.Show("Kitap iade alındı.");
            VerileriDoldur();
            OduncListele();
        }
    }
}
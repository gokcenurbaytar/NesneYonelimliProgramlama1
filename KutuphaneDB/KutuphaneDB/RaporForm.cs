using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneDB
{
    public partial class RaporForm : Form
    {
        Veritabani db = new Veritabani();

        private ComboBox cmbDurumFiltre;
        private TextBox txtUyeFiltre;
        private Button btnFiltrele;
        private Label lblEnCokOkunan;
        private DataGridView dgvRapor;

        public RaporForm()
        {
            TasarimiOlustur();
        }

        private void TasarimiOlustur()
        {
            this.Text = "Raporlar ve İstatistikler";
            this.Size = new Size(820, 460);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblDurum = new Label { Text = "Durum Filtresi:", Location = new Point(20, 15), AutoSize = true };
            cmbDurumFiltre = new ComboBox
            {
                Location = new Point(20, 35),
                Size = new Size(160, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Ödünçte", "İade Edildi" });

            Label lblUye = new Label { Text = "Üye Adı Filtrele:", Location = new Point(200, 15), AutoSize = true };
            txtUyeFiltre = new TextBox { Location = new Point(200, 35), Size = new Size(200, 25) };

            btnFiltrele = new Button { Text = "Filtrele", Location = new Point(420, 30), Size = new Size(120, 35) };

            lblEnCokOkunan = new Label
            {
                Text = "En Çok Ödünç Alınan Kitap: Hesaplanıyor...",
                Location = new Point(20, 78),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            dgvRapor = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(760, 290),
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            this.Load += RaporForm_Load;
            btnFiltrele.Click += btnFiltrele_Click;

            this.Controls.AddRange(new Control[]
            {
                lblDurum, cmbDurumFiltre, lblUye, txtUyeFiltre, btnFiltrele, lblEnCokOkunan, dgvRapor
            });
        }

        private void RaporForm_Load(object sender, EventArgs e)
        {
            cmbDurumFiltre.SelectedIndex = 0;
            RaporGetir();
            EnCokOduncAlinanKitap();
        }

        void RaporGetir()
        {
            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                string sorgu = @"SELECT u.AdSoyad AS [Üye Adı], k.KitapAdi AS [Kitap Adı], 
                                        o.AlisTarihi AS [Alış Tarihi], o.IadeTarihi AS [İade Tarihi], o.Durum
                                 FROM Odunc o
                                 INNER JOIN Uyeler u ON o.UyeID = u.UyeID
                                 INNER JOIN Kitaplar k ON o.KitapID = k.KitapID
                                 WHERE u.AdSoyad LIKE @uye";

                if (cmbDurumFiltre.Text != "Tümü")
                {
                    sorgu += " AND o.Durum = @durum";
                }

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@uye", "%" + txtUyeFiltre.Text + "%");
                if (cmbDurumFiltre.Text != "Tümü")
                {
                    da.SelectCommand.Parameters.AddWithValue("@durum", cmbDurumFiltre.Text);
                }

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRapor.DataSource = dt;
            }
        }

        void EnCokOduncAlinanKitap()
        {
            using (SqlConnection baglanti = db.BaglantiGetir())
            {
                baglanti.Open();
                string sorgu = @"SELECT TOP 1 k.KitapAdi, COUNT(o.KitapID) AS Sayi 
                                 FROM Odunc o
                                 INNER JOIN Kitaplar k ON o.KitapID = k.KitapID
                                 GROUP BY k.KitapAdi
                                 ORDER BY Sayi DESC";

                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    lblEnCokOkunan.Text = $"En Çok Ödünç Alınan Kitap: {dr["KitapAdi"]} ({dr["Sayi"]} kez)";
                }
                else
                {
                    lblEnCokOkunan.Text = "En Çok Ödünç Alınan Kitap: Henüz veri yok";
                }
            }
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            RaporGetir();
        }
    }
}
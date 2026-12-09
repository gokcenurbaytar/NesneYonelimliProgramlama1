using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracKiralamaOtomasyonu // Kendi proje namespace adınla değiştir
{
    public partial class Form1 : Form
    {
        // SQL Server sunucu adını kendi bilgisayarına göre düzenleyebilirsin (örn: .\SQLEXPRESS)
        private readonly string baglantiCumlesi =
            @"Server=.; Database=AracKiralamaDB; Trusted_Connection=True; TrustServerCertificate=True;";

        private int secilenAracId = 0;
        private string secilenMarka = "";
        private string secilenModel = "";
        private string secilenRenk = "";
        private int secilenUretimYili = 0;
        private decimal secilenGunlukUcret = 0;
        private int secilenKapiSayisi = 0;
        private string secilenYakitTuru = "";
        private string secilenVitesTuru = "";
        private string secilenAracDurum = "";
        private decimal hesaplananUcret = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbYakitTuru.Items.AddRange(new object[] { "Benzin", "Dizel", "Hibrit", "Elektrik" });
            cmbVitesTuru.Items.AddRange(new object[] { "Manuel", "Otomatik" });

            cmbYakitTuru.SelectedIndex = 0;
            cmbVitesTuru.SelectedIndex = 0;

            AraclariListele();
            KiralamalariListele();
            GunlukGeliriGuncelle();
        }

        // --- ÖNERİLEN YARDIMCI METOTLAR ---

        private void AraclariListele()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = "SELECT AracId, Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum FROM Araclar WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(txtAra.Text))
                    {
                        sorgu += " AND (Marka LIKE @Arama OR Model LIKE @Arama)";
                    }

                    if (chkSadeceMusait.Checked)
                    {
                        sorgu += " AND Durum = 'Müsait'";
                    }

                    sorgu += " ORDER BY AracId DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    if (!string.IsNullOrWhiteSpace(txtAra.Text))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@Arama", "%" + txtAra.Text.Trim() + "%");
                    }

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAraclar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araçlar listelenirken hata oluştu:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KiralamalariListele()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = @"
                SELECT 
                    k.KiralamaId AS [Kiralama No],
                    k.AracId AS [Araç ID],
                    (a.Marka + ' ' + a.Model) AS [Araç],
                    k.MusteriAdSoyad AS [Müşteri],
                    k.Telefon,
                    k.BaslangicTarihi AS [Başlangıç],
                    k.GunSayisi AS [Gün],
                    k.ToplamUcret AS [Toplam Ücret],
                    k.TeslimDurumu AS [Durum]
                FROM Kiralamalar k
                INNER JOIN Araclar a ON k.AracId = a.AracId
                ORDER BY k.KiralamaId DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKiralamalar.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama geçmişi yüklenirken hata oluştu:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GunlukGeliriGuncelle()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = "SELECT COALESCE(SUM(ToplamUcret), 0) FROM Kiralamalar WHERE CAST(BaslangicTarihi AS DATE) = CAST(GETDATE() AS DATE)";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    baglanti.Open();
                    decimal gunlukGelir = Convert.ToDecimal(komut.ExecuteScalar());
                    lblGunlukGelir.Text = $"Bugünkü Toplam Kiralama Geliri: {gunlukGelir:N2} TL";
                }
            }
            catch
            {
                lblGunlukGelir.Text = "Bugünkü Toplam Kiralama Geliri: 0,00 TL";
            }
        }

        private void AlanlariTemizle()
        {
            txtMarka.Clear();
            txtModel.Clear();
            txtRenk.Clear();
            nudUretimYili.Value = 2024;
            txtGunlukUcret.Clear();
            nudKapiSayisi.Value = 4;
            if (cmbYakitTuru.Items.Count > 0) cmbYakitTuru.SelectedIndex = 0;
            if (cmbVitesTuru.Items.Count > 0) cmbVitesTuru.SelectedIndex = 0;
        }

        private void KiralamaAlanlariniTemizle()
        {
            secilenAracId = 0;
            secilenAracDurum = "";
            hesaplananUcret = 0;

            txtSecilenAracId.Clear();
            txtMusteri.Clear();
            txtTelefon.Clear();

            lblSecilenAracBilgi.Text = "Listeden bir araç seçiniz...";
            dtpBaslangic.Value = DateTime.Today;
            nudGunSayisi.Value = 1;
            lblToplamUcret.Text = "0,00 TL";

            dgvAraclar.ClearSelection();
            dgvKiralamalar.ClearSelection();
        }

        private void SecilenAracBilgileriniGetir()
        {
            if (dgvAraclar.CurrentRow == null) return;

            DataGridViewRow satir = dgvAraclar.CurrentRow;
            secilenAracId = Convert.ToInt32(satir.Cells["AracId"].Value);
            secilenMarka = satir.Cells["Marka"].Value.ToString();
            secilenModel = satir.Cells["Model"].Value.ToString();
            secilenRenk = satir.Cells["Renk"].Value.ToString();
            secilenUretimYili = Convert.ToInt32(satir.Cells["UretimYili"].Value);
            secilenGunlukUcret = Convert.ToDecimal(satir.Cells["GunlukUcret"].Value);
            secilenKapiSayisi = Convert.ToInt32(satir.Cells["KapiSayisi"].Value);
            secilenYakitTuru = satir.Cells["YakitTuru"].Value.ToString();
            secilenVitesTuru = satir.Cells["VitesTuru"].Value.ToString();
            secilenAracDurum = satir.Cells["Durum"].Value.ToString();

            // Ana sınıftaki AracBilgiGetir() metodunu kullanarak özet bilgi gösteriyoruz
            Otomobil seciliOto = new Otomobil(
                secilenMarka, secilenModel, secilenRenk, secilenUretimYili,
                secilenGunlukUcret, secilenKapiSayisi, secilenYakitTuru, secilenVitesTuru);

            txtSecilenAracId.Text = secilenAracId.ToString();
            lblSecilenAracBilgi.Text = $"{seciliOto.AracBilgiGetir()} [{secilenAracDurum}]";
            hesaplananUcret = 0;
            lblToplamUcret.Text = "0,00 TL";
        }

        private void AracDurumGuncelle(int id, string durum)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                string sorgu = "UPDATE Araclar SET Durum = @Durum WHERE AracId = @AracId";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@Durum", durum);
                komut.Parameters.AddWithValue("@AracId", id);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        // --- OLAY METOTLARI (BUTTON / GRID / FİLTRE) ---

        private void btnAracEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarka.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtRenk.Text))
            {
                MessageBox.Show("Marka, Model ve Renk alanları boş bırakılamaz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtGunlukUcret.Text.Trim(), out decimal gunlukUcret) || gunlukUcret <= 0)
            {
                MessageBox.Show("Günlük ücret 0'dan büyük geçerli bir sayı olmalıdır!", "Geçersiz Değer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int uretimYili = (int)nudUretimYili.Value;
            if (uretimYili < 1950 || uretimYili > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Geçerli bir üretim yılı giriniz!", "Geçersiz Yıl", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Form verilerinden Otomobil nesnesi oluşturuyoruz
            Otomobil yeniOtomobil = new Otomobil(
                txtMarka.Text.Trim(),
                txtModel.Text.Trim(),
                txtRenk.Text.Trim(),
                uretimYili,
                gunlukUcret,
                (int)nudKapiSayisi.Value,
                cmbYakitTuru.SelectedItem.ToString(),
                cmbVitesTuru.SelectedItem.ToString()
            );

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = @"INSERT INTO Araclar 
                                    (Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru, Durum)
                                     VALUES 
                                    (@Marka, @Model, @Renk, @UretimYili, @GunlukUcret, @KapiSayisi, @YakitTuru, @VitesTuru, 'Müsait')";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@Marka", yeniOtomobil.Marka);
                    komut.Parameters.AddWithValue("@Model", yeniOtomobil.Model);
                    komut.Parameters.AddWithValue("@Renk", yeniOtomobil.Renk);
                    komut.Parameters.AddWithValue("@UretimYili", yeniOtomobil.UretimYili);
                    komut.Parameters.AddWithValue("@GunlukUcret", yeniOtomobil.GunlukUcret);
                    komut.Parameters.AddWithValue("@KapiSayisi", yeniOtomobil.KapiSayisi);
                    komut.Parameters.AddWithValue("@YakitTuru", yeniOtomobil.YakitTuru);
                    komut.Parameters.AddWithValue("@VitesTuru", yeniOtomobil.VitesTuru);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Otomobil başarıyla sisteme eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AlanlariTemizle();
                AraclariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç eklenirken veritabanı hatası oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAraclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SecilenAracBilgileriniGetir();
            }
        }
        private void dgvKiralamalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvKiralamalar.CurrentRow == null) return;

            DataGridViewRow satir = dgvKiralamalar.CurrentRow;
            secilenAracId = Convert.ToInt32(satir.Cells["Araç ID"].Value);
            secilenAracDurum = satir.Cells["Durum"].Value.ToString();

            txtSecilenAracId.Text = secilenAracId.ToString();
            lblSecilenAracBilgi.Text = $"{satir.Cells["Araç"].Value} [{secilenAracDurum}]";
            txtMusteri.Text = satir.Cells["Müşteri"].Value.ToString();
            txtTelefon.Text = satir.Cells["Telefon"].Value?.ToString() ?? "";
            dtpBaslangic.Value = Convert.ToDateTime(satir.Cells["Başlangıç"].Value);
            nudGunSayisi.Value = Convert.ToDecimal(satir.Cells["Gün"].Value);
            hesaplananUcret = Convert.ToDecimal(satir.Cells["Toplam Ücret"].Value);
            lblToplamUcret.Text = $"{hesaplananUcret:N2} TL";
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (secilenAracId == 0)
            {
                MessageBox.Show("Lütfen önce listeden bir araç seçiniz!", "Araç Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gunSayisi = (int)nudGunSayisi.Value;
            if (gunSayisi <= 0)
            {
                MessageBox.Show("Gün sayısı en az 1 olmalıdır!", "Geçersiz Gün", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ücret hesabı Form içinde değil, Otomobil sınıfının metodu üzerinden yapılır
            Otomobil seciliOtomobil = new Otomobil(
                secilenMarka, secilenModel, secilenRenk, secilenUretimYili,
                secilenGunlukUcret, secilenKapiSayisi, secilenYakitTuru, secilenVitesTuru);

            hesaplananUcret = seciliOtomobil.KiralamaUcretiHesapla(gunSayisi);
            lblToplamUcret.Text = $"{hesaplananUcret:N2} TL";
        }

        private void btnKirala_Click(object sender, EventArgs e)
        {
            if (secilenAracId == 0)
            {
                MessageBox.Show("Lütfen önce kiralanacak aracı listeden seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (secilenAracDurum == "Kirada")
            {
                MessageBox.Show("Bu araç şu anda kirada! Kirada olan bir araç tekrar kiralanamaz.", "İşlem Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMusteri.Text))
            {
                MessageBox.Show("Müşteri ad soyad bilgisi boş bırakılamaz!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int gunSayisi = (int)nudGunSayisi.Value;
            if (gunSayisi <= 0)
            {
                MessageBox.Show("Gün sayısı en az 1 olmalıdır!", "Geçersiz Gün", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kullanıcı doğrudan Kirala'ya bassa bile Otomobil sınıfından ücreti kesin olarak hesapla
            Otomobil seciliOtomobil = new Otomobil(
                secilenMarka, secilenModel, secilenRenk, secilenUretimYili,
                secilenGunlukUcret, secilenKapiSayisi, secilenYakitTuru, secilenVitesTuru);

            hesaplananUcret = seciliOtomobil.KiralamaUcretiHesapla(gunSayisi);
            lblToplamUcret.Text = $"{hesaplananUcret:N2} TL";

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = @"INSERT INTO Kiralamalar 
                                    (AracId, MusteriAdSoyad, Telefon, BaslangicTarihi, GunSayisi, ToplamUcret, TeslimDurumu)
                                     VALUES 
                                    (@AracId, @MusteriAdSoyad, @Telefon, @BaslangicTarihi, @GunSayisi, @ToplamUcret, 'Kirada')";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@AracId", secilenAracId);
                    komut.Parameters.AddWithValue("@MusteriAdSoyad", txtMusteri.Text.Trim());
                    komut.Parameters.AddWithValue("@Telefon", txtTelefon.Text.Trim());
                    komut.Parameters.AddWithValue("@BaslangicTarihi", dtpBaslangic.Value.Date);
                    komut.Parameters.AddWithValue("@GunSayisi", gunSayisi);
                    komut.Parameters.AddWithValue("@ToplamUcret", hesaplananUcret);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                AracDurumGuncelle(secilenAracId, "Kirada");

                MessageBox.Show($"Kiralama tamamlandı.\nToplam Tutar: {hesaplananUcret:N2} TL", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KiralamaAlanlariniTemizle();
                AraclariListele();
                KiralamalariListele();
                GunlukGeliriGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama kaydedilirken hata oluştu:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            if (secilenAracId == 0)
            {
                MessageBox.Show("Lütfen listeden teslim alınacak aracı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (secilenAracDurum != "Kirada")
            {
                MessageBox.Show("Seçilen araç zaten 'Müsait' durumda!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = @"UPDATE Kiralamalar 
                 SET TeslimDurumu = 'Teslim Alındı' 
                 WHERE AracId = @AracId AND TeslimDurumu = 'Kirada'";

                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@AracId", secilenAracId);
                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }

                AracDurumGuncelle(secilenAracId, "Müsait");

                MessageBox.Show("Araç teslim alındı ve durumu 'Müsait' olarak güncellendi.", "Teslim Alındı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KiralamaAlanlariniTemizle();
                AraclariListele();
                KiralamalariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teslim alma sırasında hata oluştu:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            AraclariListele();
        }

        private void chkSadeceMusait_CheckedChanged(object sender, EventArgs e)
        {
            AraclariListele();
        }

        private void btnAracSil_Click(object sender, EventArgs e)
        {
            if (secilenAracId == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz aracı listeden seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();

                    // Ekstra Özellik: Kiralama geçmişi bulunan aracın silinmesini engelle
                    string kontrolSorgu = "SELECT COUNT(*) FROM Kiralamalar WHERE AracId = @AracId";
                    SqlCommand kontrolKomut = new SqlCommand(kontrolSorgu, baglanti);
                    kontrolKomut.Parameters.AddWithValue("@AracId", secilenAracId);

                    int kiralamaSayisi = Convert.ToInt32(kontrolKomut.ExecuteScalar());
                    if (kiralamaSayisi > 0)
                    {
                        MessageBox.Show("Bu aracın kiralama geçmişi bulunduğu için silinemez!", "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    DialogResult onay = MessageBox.Show("Seçili aracı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (onay != DialogResult.Yes) return;

                    string silSorgu = "DELETE FROM Araclar WHERE AracId = @AracId";
                    SqlCommand silKomut = new SqlCommand(silSorgu, baglanti);
                    silKomut.Parameters.AddWithValue("@AracId", secilenAracId);
                    silKomut.ExecuteNonQuery();
                }

                MessageBox.Show("Araç başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KiralamaAlanlariniTemizle();
                AraclariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi sırasında hata oluştu:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
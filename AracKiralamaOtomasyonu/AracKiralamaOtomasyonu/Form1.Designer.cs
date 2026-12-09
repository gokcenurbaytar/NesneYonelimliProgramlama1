namespace AracKiralamaOtomasyonu // Kendi proje namespace adınla değiştir
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpAracEkle = new System.Windows.Forms.GroupBox();
            this.btnAracEkle = new System.Windows.Forms.Button();
            this.cmbVitesTuru = new System.Windows.Forms.ComboBox();
            this.cmbYakitTuru = new System.Windows.Forms.ComboBox();
            this.nudKapiSayisi = new System.Windows.Forms.NumericUpDown();
            this.txtGunlukUcret = new System.Windows.Forms.TextBox();
            this.nudUretimYili = new System.Windows.Forms.NumericUpDown();
            this.txtRenk = new System.Windows.Forms.TextBox();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.txtMarka = new System.Windows.Forms.TextBox();
            this.lblVites = new System.Windows.Forms.Label();
            this.lblYakit = new System.Windows.Forms.Label();
            this.lblKapi = new System.Windows.Forms.Label();
            this.lblUcret = new System.Windows.Forms.Label();
            this.lblYil = new System.Windows.Forms.Label();
            this.lblRenk = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            this.lblMarka = new System.Windows.Forms.Label();
            this.grpKiralama = new System.Windows.Forms.GroupBox();
            this.btnTeslimAl = new System.Windows.Forms.Button();
            this.btnKirala = new System.Windows.Forms.Button();
            this.btnHesapla = new System.Windows.Forms.Button();
            this.lblToplamUcret = new System.Windows.Forms.Label();
            this.lblToplamBaslik = new System.Windows.Forms.Label();
            this.nudGunSayisi = new System.Windows.Forms.NumericUpDown();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtMusteri = new System.Windows.Forms.TextBox();
            this.lblSecilenAracBilgi = new System.Windows.Forms.Label();
            this.txtSecilenAracId = new System.Windows.Forms.TextBox();
            this.lblGun = new System.Windows.Forms.Label();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblMusteri = new System.Windows.Forms.Label();
            this.lblSecilenId = new System.Windows.Forms.Label();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnAra = new System.Windows.Forms.Button();
            this.chkSadeceMusait = new System.Windows.Forms.CheckBox();
            this.btnAracSil = new System.Windows.Forms.Button();
            this.grpAracListesi = new System.Windows.Forms.GroupBox();
            this.dgvAraclar = new System.Windows.Forms.DataGridView();
            this.grpKiralamaGecmisi = new System.Windows.Forms.GroupBox();
            this.lblGunlukGelir = new System.Windows.Forms.Label();
            this.dgvKiralamalar = new System.Windows.Forms.DataGridView();
            this.grpAracEkle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapiSayisi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUretimYili)).BeginInit();
            this.grpKiralama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunSayisi)).BeginInit();
            this.grpAracListesi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).BeginInit();
            this.grpKiralamaGecmisi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).BeginInit();
            this.SuspendLayout();
            // 
            // grpAracEkle
            // 
            this.grpAracEkle.Controls.Add(this.btnAracEkle);
            this.grpAracEkle.Controls.Add(this.cmbVitesTuru);
            this.grpAracEkle.Controls.Add(this.cmbYakitTuru);
            this.grpAracEkle.Controls.Add(this.nudKapiSayisi);
            this.grpAracEkle.Controls.Add(this.txtGunlukUcret);
            this.grpAracEkle.Controls.Add(this.nudUretimYili);
            this.grpAracEkle.Controls.Add(this.txtRenk);
            this.grpAracEkle.Controls.Add(this.txtModel);
            this.grpAracEkle.Controls.Add(this.txtMarka);
            this.grpAracEkle.Controls.Add(this.lblVites);
            this.grpAracEkle.Controls.Add(this.lblYakit);
            this.grpAracEkle.Controls.Add(this.lblKapi);
            this.grpAracEkle.Controls.Add(this.lblUcret);
            this.grpAracEkle.Controls.Add(this.lblYil);
            this.grpAracEkle.Controls.Add(this.lblRenk);
            this.grpAracEkle.Controls.Add(this.lblModel);
            this.grpAracEkle.Controls.Add(this.lblMarka);
            this.grpAracEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpAracEkle.Location = new System.Drawing.Point(12, 12);
            this.grpAracEkle.Name = "grpAracEkle";
            this.grpAracEkle.Size = new System.Drawing.Size(340, 355);
            this.grpAracEkle.TabIndex = 0;
            this.grpAracEkle.TabStop = false;
            this.grpAracEkle.Text = "ARAÇ BİLGİLERİ (YENİ OTOMOBİL)";
            // 
            // btnAracEkle
            // 
            this.btnAracEkle.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAracEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAracEkle.ForeColor = System.Drawing.Color.White;
            this.btnAracEkle.Location = new System.Drawing.Point(15, 305);
            this.btnAracEkle.Name = "btnAracEkle";
            this.btnAracEkle.Size = new System.Drawing.Size(305, 35);
            this.btnAracEkle.TabIndex = 0;
            this.btnAracEkle.Text = "ARAÇ EKLE";
            this.btnAracEkle.UseVisualStyleBackColor = false;
            this.btnAracEkle.Click += new System.EventHandler(this.btnAracEkle_Click);
            // 
            // cmbVitesTuru
            // 
            this.cmbVitesTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVitesTuru.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbVitesTuru.Location = new System.Drawing.Point(125, 265);
            this.cmbVitesTuru.Name = "cmbVitesTuru";
            this.cmbVitesTuru.Size = new System.Drawing.Size(195, 23);
            this.cmbVitesTuru.TabIndex = 1;
            // 
            // cmbYakitTuru
            // 
            this.cmbYakitTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYakitTuru.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbYakitTuru.Location = new System.Drawing.Point(125, 231);
            this.cmbYakitTuru.Name = "cmbYakitTuru";
            this.cmbYakitTuru.Size = new System.Drawing.Size(195, 23);
            this.cmbYakitTuru.TabIndex = 2;
            // 
            // nudKapiSayisi
            // 
            this.nudKapiSayisi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudKapiSayisi.Location = new System.Drawing.Point(125, 197);
            this.nudKapiSayisi.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudKapiSayisi.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudKapiSayisi.Name = "nudKapiSayisi";
            this.nudKapiSayisi.Size = new System.Drawing.Size(195, 23);
            this.nudKapiSayisi.TabIndex = 3;
            this.nudKapiSayisi.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // txtGunlukUcret
            // 
            this.txtGunlukUcret.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtGunlukUcret.Location = new System.Drawing.Point(125, 163);
            this.txtGunlukUcret.Name = "txtGunlukUcret";
            this.txtGunlukUcret.Size = new System.Drawing.Size(195, 23);
            this.txtGunlukUcret.TabIndex = 4;
            // 
            // nudUretimYili
            // 
            this.nudUretimYili.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudUretimYili.Location = new System.Drawing.Point(125, 129);
            this.nudUretimYili.Maximum = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            this.nudUretimYili.Minimum = new decimal(new int[] {
            1990,
            0,
            0,
            0});
            this.nudUretimYili.Name = "nudUretimYili";
            this.nudUretimYili.Size = new System.Drawing.Size(195, 23);
            this.nudUretimYili.TabIndex = 5;
            this.nudUretimYili.Value = new decimal(new int[] {
            2024,
            0,
            0,
            0});
            // 
            // txtRenk
            // 
            this.txtRenk.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRenk.Location = new System.Drawing.Point(125, 95);
            this.txtRenk.Name = "txtRenk";
            this.txtRenk.Size = new System.Drawing.Size(195, 23);
            this.txtRenk.TabIndex = 6;
            // 
            // txtModel
            // 
            this.txtModel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtModel.Location = new System.Drawing.Point(125, 61);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(195, 23);
            this.txtModel.TabIndex = 7;
            // 
            // txtMarka
            // 
            this.txtMarka.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMarka.Location = new System.Drawing.Point(125, 27);
            this.txtMarka.Name = "txtMarka";
            this.txtMarka.Size = new System.Drawing.Size(195, 23);
            this.txtMarka.TabIndex = 8;
            // 
            // lblVites
            // 
            this.lblVites.AutoSize = true;
            this.lblVites.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVites.Location = new System.Drawing.Point(15, 268);
            this.lblVites.Name = "lblVites";
            this.lblVites.Size = new System.Drawing.Size(62, 15);
            this.lblVites.TabIndex = 9;
            this.lblVites.Text = "Vites Türü:";
            // 
            // lblYakit
            // 
            this.lblYakit.AutoSize = true;
            this.lblYakit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblYakit.Location = new System.Drawing.Point(15, 234);
            this.lblYakit.Name = "lblYakit";
            this.lblYakit.Size = new System.Drawing.Size(62, 15);
            this.lblYakit.TabIndex = 10;
            this.lblYakit.Text = "Yakıt Türü:";
            // 
            // lblKapi
            // 
            this.lblKapi.AutoSize = true;
            this.lblKapi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKapi.Location = new System.Drawing.Point(15, 200);
            this.lblKapi.Name = "lblKapi";
            this.lblKapi.Size = new System.Drawing.Size(65, 15);
            this.lblKapi.TabIndex = 11;
            this.lblKapi.Text = "Kapı Sayısı:";
            // 
            // lblUcret
            // 
            this.lblUcret.AutoSize = true;
            this.lblUcret.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUcret.Location = new System.Drawing.Point(15, 166);
            this.lblUcret.Name = "lblUcret";
            this.lblUcret.Size = new System.Drawing.Size(102, 15);
            this.lblUcret.TabIndex = 12;
            this.lblUcret.Text = "Günlük Ücret (TL):";
            // 
            // lblYil
            // 
            this.lblYil.AutoSize = true;
            this.lblYil.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblYil.Location = new System.Drawing.Point(15, 132);
            this.lblYil.Name = "lblYil";
            this.lblYil.Size = new System.Drawing.Size(65, 15);
            this.lblYil.TabIndex = 13;
            this.lblYil.Text = "Üretim Yılı:";
            // 
            // lblRenk
            // 
            this.lblRenk.AutoSize = true;
            this.lblRenk.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRenk.Location = new System.Drawing.Point(15, 98);
            this.lblRenk.Name = "lblRenk";
            this.lblRenk.Size = new System.Drawing.Size(36, 15);
            this.lblRenk.TabIndex = 14;
            this.lblRenk.Text = "Renk:";
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblModel.Location = new System.Drawing.Point(15, 64);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(44, 15);
            this.lblModel.TabIndex = 15;
            this.lblModel.Text = "Model:";
            // 
            // lblMarka
            // 
            this.lblMarka.AutoSize = true;
            this.lblMarka.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMarka.Location = new System.Drawing.Point(15, 30);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new System.Drawing.Size(43, 15);
            this.lblMarka.TabIndex = 16;
            this.lblMarka.Text = "Marka:";
            // 
            // grpKiralama
            // 
            this.grpKiralama.Controls.Add(this.btnTeslimAl);
            this.grpKiralama.Controls.Add(this.btnKirala);
            this.grpKiralama.Controls.Add(this.btnHesapla);
            this.grpKiralama.Controls.Add(this.lblToplamUcret);
            this.grpKiralama.Controls.Add(this.lblToplamBaslik);
            this.grpKiralama.Controls.Add(this.nudGunSayisi);
            this.grpKiralama.Controls.Add(this.dtpBaslangic);
            this.grpKiralama.Controls.Add(this.txtTelefon);
            this.grpKiralama.Controls.Add(this.txtMusteri);
            this.grpKiralama.Controls.Add(this.lblSecilenAracBilgi);
            this.grpKiralama.Controls.Add(this.txtSecilenAracId);
            this.grpKiralama.Controls.Add(this.lblGun);
            this.grpKiralama.Controls.Add(this.lblTarih);
            this.grpKiralama.Controls.Add(this.lblTelefon);
            this.grpKiralama.Controls.Add(this.lblMusteri);
            this.grpKiralama.Controls.Add(this.lblSecilenId);
            this.grpKiralama.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpKiralama.Location = new System.Drawing.Point(12, 375);
            this.grpKiralama.Name = "grpKiralama";
            this.grpKiralama.Size = new System.Drawing.Size(340, 295);
            this.grpKiralama.TabIndex = 1;
            this.grpKiralama.TabStop = false;
            this.grpKiralama.Text = "KİRALAMA VE TESLİM İŞLEMLERİ";
            // 
            // btnTeslimAl
            // 
            this.btnTeslimAl.BackColor = System.Drawing.Color.Teal;
            this.btnTeslimAl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTeslimAl.ForeColor = System.Drawing.Color.White;
            this.btnTeslimAl.Location = new System.Drawing.Point(223, 248);
            this.btnTeslimAl.Name = "btnTeslimAl";
            this.btnTeslimAl.Size = new System.Drawing.Size(97, 33);
            this.btnTeslimAl.TabIndex = 0;
            this.btnTeslimAl.Text = "Teslim Al";
            this.btnTeslimAl.UseVisualStyleBackColor = false;
            this.btnTeslimAl.Click += new System.EventHandler(this.btnTeslimAl_Click);
            // 
            // btnKirala
            // 
            this.btnKirala.BackColor = System.Drawing.Color.DarkOrange;
            this.btnKirala.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKirala.ForeColor = System.Drawing.Color.White;
            this.btnKirala.Location = new System.Drawing.Point(119, 248);
            this.btnKirala.Name = "btnKirala";
            this.btnKirala.Size = new System.Drawing.Size(96, 33);
            this.btnKirala.TabIndex = 1;
            this.btnKirala.Text = "Kirala";
            this.btnKirala.UseVisualStyleBackColor = false;
            this.btnKirala.Click += new System.EventHandler(this.btnKirala_Click);
            // 
            // btnHesapla
            // 
            this.btnHesapla.BackColor = System.Drawing.Color.SteelBlue;
            this.btnHesapla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHesapla.ForeColor = System.Drawing.Color.White;
            this.btnHesapla.Location = new System.Drawing.Point(15, 248);
            this.btnHesapla.Name = "btnHesapla";
            this.btnHesapla.Size = new System.Drawing.Size(96, 33);
            this.btnHesapla.TabIndex = 2;
            this.btnHesapla.Text = "Hesapla";
            this.btnHesapla.UseVisualStyleBackColor = false;
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);
            // 
            // lblToplamUcret
            // 
            this.lblToplamUcret.AutoSize = true;
            this.lblToplamUcret.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblToplamUcret.ForeColor = System.Drawing.Color.DarkRed;
            this.lblToplamUcret.Location = new System.Drawing.Point(125, 213);
            this.lblToplamUcret.Name = "lblToplamUcret";
            this.lblToplamUcret.Size = new System.Drawing.Size(56, 19);
            this.lblToplamUcret.TabIndex = 3;
            this.lblToplamUcret.Text = "0,00 TL";
            // 
            // lblToplamBaslik
            // 
            this.lblToplamBaslik.AutoSize = true;
            this.lblToplamBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToplamBaslik.Location = new System.Drawing.Point(15, 214);
            this.lblToplamBaslik.Name = "lblToplamBaslik";
            this.lblToplamBaslik.Size = new System.Drawing.Size(94, 17);
            this.lblToplamBaslik.TabIndex = 4;
            this.lblToplamBaslik.Text = "Toplam Ücret:";
            // 
            // nudGunSayisi
            // 
            this.nudGunSayisi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudGunSayisi.Location = new System.Drawing.Point(125, 179);
            this.nudGunSayisi.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.nudGunSayisi.Name = "nudGunSayisi";
            this.nudGunSayisi.Size = new System.Drawing.Size(195, 23);
            this.nudGunSayisi.TabIndex = 5;
            this.nudGunSayisi.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(125, 147);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(195, 23);
            this.dtpBaslangic.TabIndex = 6;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTelefon.Location = new System.Drawing.Point(125, 115);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(195, 23);
            this.txtTelefon.TabIndex = 7;
            // 
            // txtMusteri
            // 
            this.txtMusteri.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMusteri.Location = new System.Drawing.Point(125, 83);
            this.txtMusteri.Name = "txtMusteri";
            this.txtMusteri.Size = new System.Drawing.Size(195, 23);
            this.txtMusteri.TabIndex = 8;
            // 
            // lblSecilenAracBilgi
            // 
            this.lblSecilenAracBilgi.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblSecilenAracBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblSecilenAracBilgi.Location = new System.Drawing.Point(15, 50);
            this.lblSecilenAracBilgi.Name = "lblSecilenAracBilgi";
            this.lblSecilenAracBilgi.Size = new System.Drawing.Size(310, 28);
            this.lblSecilenAracBilgi.TabIndex = 9;
            this.lblSecilenAracBilgi.Text = "Listeden bir araç seçiniz...";
            // 
            // txtSecilenAracId
            // 
            this.txtSecilenAracId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txtSecilenAracId.Location = new System.Drawing.Point(125, 23);
            this.txtSecilenAracId.Name = "txtSecilenAracId";
            this.txtSecilenAracId.ReadOnly = true;
            this.txtSecilenAracId.Size = new System.Drawing.Size(195, 23);
            this.txtSecilenAracId.TabIndex = 10;
            // 
            // lblGun
            // 
            this.lblGun.AutoSize = true;
            this.lblGun.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGun.Location = new System.Drawing.Point(15, 182);
            this.lblGun.Name = "lblGun";
            this.lblGun.Size = new System.Drawing.Size(64, 15);
            this.lblGun.TabIndex = 11;
            this.lblGun.Text = "Gün Sayısı:";
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTarih.Location = new System.Drawing.Point(15, 150);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(91, 15);
            this.lblTarih.TabIndex = 12;
            this.lblTarih.Text = "Başlangıç Tarihi:";
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTelefon.Location = new System.Drawing.Point(15, 118);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(48, 15);
            this.lblTelefon.TabIndex = 13;
            this.lblTelefon.Text = "Telefon:";
            // 
            // lblMusteri
            // 
            this.lblMusteri.AutoSize = true;
            this.lblMusteri.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMusteri.Location = new System.Drawing.Point(15, 86);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.Size = new System.Drawing.Size(103, 15);
            this.lblMusteri.TabIndex = 14;
            this.lblMusteri.Text = "Müşteri Ad Soyad:";
            // 
            // lblSecilenId
            // 
            this.lblSecilenId.AutoSize = true;
            this.lblSecilenId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSecilenId.Location = new System.Drawing.Point(15, 26);
            this.lblSecilenId.Name = "lblSecilenId";
            this.lblSecilenId.Size = new System.Drawing.Size(88, 15);
            this.lblSecilenId.TabIndex = 15;
            this.lblSecilenId.Text = "Seçilen Araç ID:";
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAra.Location = new System.Drawing.Point(365, 19);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(113, 15);
            this.lblAra.TabIndex = 8;
            this.lblAra.Text = "Marka / Model Ara:";
            // 
            // txtAra
            // 
            this.txtAra.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAra.Location = new System.Drawing.Point(485, 16);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(170, 23);
            this.txtAra.TabIndex = 7;
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(662, 15);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(75, 25);
            this.btnAra.TabIndex = 6;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = true;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // chkSadeceMusait
            // 
            this.chkSadeceMusait.AutoSize = true;
            this.chkSadeceMusait.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSadeceMusait.Location = new System.Drawing.Point(755, 18);
            this.chkSadeceMusait.Name = "chkSadeceMusait";
            this.chkSadeceMusait.Size = new System.Drawing.Size(142, 19);
            this.chkSadeceMusait.TabIndex = 5;
            this.chkSadeceMusait.Text = "Sadece Müsait Araçlar";
            this.chkSadeceMusait.UseVisualStyleBackColor = true;
            this.chkSadeceMusait.CheckedChanged += new System.EventHandler(this.chkSadeceMusait_CheckedChanged);
            // 
            // btnAracSil
            // 
            this.btnAracSil.BackColor = System.Drawing.Color.Crimson;
            this.btnAracSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAracSil.ForeColor = System.Drawing.Color.White;
            this.btnAracSil.Location = new System.Drawing.Point(1015, 15);
            this.btnAracSil.Name = "btnAracSil";
            this.btnAracSil.Size = new System.Drawing.Size(130, 25);
            this.btnAracSil.TabIndex = 4;
            this.btnAracSil.Text = "Seçili Aracı Sil";
            this.btnAracSil.UseVisualStyleBackColor = false;
            this.btnAracSil.Click += new System.EventHandler(this.btnAracSil_Click);
            // 
            // grpAracListesi
            // 
            this.grpAracListesi.Controls.Add(this.dgvAraclar);
            this.grpAracListesi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpAracListesi.Location = new System.Drawing.Point(365, 48);
            this.grpAracListesi.Name = "grpAracListesi";
            this.grpAracListesi.Size = new System.Drawing.Size(780, 319);
            this.grpAracListesi.TabIndex = 2;
            this.grpAracListesi.TabStop = false;
            this.grpAracListesi.Text = "KAYITLI ARAÇLAR LİSTESİ";
            // 
            // dgvAraclar
            // 
            this.dgvAraclar.AllowUserToAddRows = false;
            this.dgvAraclar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAraclar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAraclar.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.dgvAraclar.Location = new System.Drawing.Point(0, 0);
            this.dgvAraclar.MultiSelect = false;
            this.dgvAraclar.Name = "dgvAraclar";
            this.dgvAraclar.ReadOnly = true;
            this.dgvAraclar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAraclar.Size = new System.Drawing.Size(768, 290);
            this.dgvAraclar.TabIndex = 0;
            this.dgvAraclar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAraclar_CellClick);
            // 
            // grpKiralamaGecmisi
            // 
            this.grpKiralamaGecmisi.Controls.Add(this.lblGunlukGelir);
            this.grpKiralamaGecmisi.Controls.Add(this.dgvKiralamalar);
            this.grpKiralamaGecmisi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpKiralamaGecmisi.Location = new System.Drawing.Point(365, 375);
            this.grpKiralamaGecmisi.Name = "grpKiralamaGecmisi";
            this.grpKiralamaGecmisi.Size = new System.Drawing.Size(780, 295);
            this.grpKiralamaGecmisi.TabIndex = 3;
            this.grpKiralamaGecmisi.TabStop = false;
            this.grpKiralamaGecmisi.Text = "KİRALAMA GEÇMİŞİ";
            // 
            // lblGunlukGelir
            // 
            this.lblGunlukGelir.AutoSize = true;
            this.lblGunlukGelir.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGunlukGelir.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblGunlukGelir.Location = new System.Drawing.Point(10, 265);
            this.lblGunlukGelir.Name = "lblGunlukGelir";
            this.lblGunlukGelir.Size = new System.Drawing.Size(260, 17);
            this.lblGunlukGelir.TabIndex = 0;
            this.lblGunlukGelir.Text = "Bugünkü Toplam Kiralama Geliri: 0,00 TL";
            // 
            // dgvKiralamalar
            // 
            this.dgvKiralamalar.AllowUserToAddRows = false;
            this.dgvKiralamalar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKiralamalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKiralamalar.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.dgvKiralamalar.Location = new System.Drawing.Point(6, 22);
            this.dgvKiralamalar.MultiSelect = false;
            this.dgvKiralamalar.Name = "dgvKiralamalar";
            this.dgvKiralamalar.ReadOnly = true;
            this.dgvKiralamalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKiralamalar.Size = new System.Drawing.Size(768, 235);
            this.dgvKiralamalar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKiralamalar_CellClick);
            this.dgvKiralamalar.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 682);
            this.Controls.Add(this.grpKiralamaGecmisi);
            this.Controls.Add(this.grpAracListesi);
            this.Controls.Add(this.btnAracSil);
            this.Controls.Add(this.chkSadeceMusait);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.lblAra);
            this.Controls.Add(this.grpKiralama);
            this.Controls.Add(this.grpAracEkle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Araç Kiralama Otomasyonu";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpAracEkle.ResumeLayout(false);
            this.grpAracEkle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKapiSayisi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUretimYili)).EndInit();
            this.grpKiralama.ResumeLayout(false);
            this.grpKiralama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGunSayisi)).EndInit();
            this.grpAracListesi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAraclar)).EndInit();
            this.grpKiralamaGecmisi.ResumeLayout(false);
            this.grpKiralamaGecmisi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKiralamalar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.GroupBox grpAracEkle;
        private System.Windows.Forms.Button btnAracEkle;
        private System.Windows.Forms.ComboBox cmbVitesTuru;
        private System.Windows.Forms.ComboBox cmbYakitTuru;
        private System.Windows.Forms.NumericUpDown nudKapiSayisi;
        private System.Windows.Forms.TextBox txtGunlukUcret;
        private System.Windows.Forms.NumericUpDown nudUretimYili;
        private System.Windows.Forms.TextBox txtRenk;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.Label lblVites;
        private System.Windows.Forms.Label lblYakit;
        private System.Windows.Forms.Label lblKapi;
        private System.Windows.Forms.Label lblUcret;
        private System.Windows.Forms.Label lblYil;
        private System.Windows.Forms.Label lblRenk;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.GroupBox grpKiralama;
        private System.Windows.Forms.Button btnTeslimAl;
        private System.Windows.Forms.Button btnKirala;
        private System.Windows.Forms.Button btnHesapla;
        private System.Windows.Forms.Label lblToplamUcret;
        private System.Windows.Forms.Label lblToplamBaslik;
        private System.Windows.Forms.NumericUpDown nudGunSayisi;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtMusteri;
        private System.Windows.Forms.Label lblSecilenAracBilgi;
        private System.Windows.Forms.TextBox txtSecilenAracId;
        private System.Windows.Forms.Label lblGun;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.Label lblSecilenId;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.CheckBox chkSadeceMusait;
        private System.Windows.Forms.Button btnAracSil;
        private System.Windows.Forms.GroupBox grpAracListesi;
        private System.Windows.Forms.DataGridView dgvAraclar;
        private System.Windows.Forms.GroupBox grpKiralamaGecmisi;
        private System.Windows.Forms.DataGridView dgvKiralamalar;
        private System.Windows.Forms.Label lblGunlukGelir;
    }
}
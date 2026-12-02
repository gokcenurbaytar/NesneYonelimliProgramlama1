namespace KutuphaneDB
{
    public class Uye
    {
        public int UyeID { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Eposta { get; set; }

        public Uye() { }

        // Kayıt için Constructor
        public Uye(string adSoyad, string telefon, string eposta)
        {
            AdSoyad = adSoyad;
            Telefon = telefon;
            Eposta = eposta;
        }

        // Güncelleme için Constructor
        public Uye(int uyeId, string adSoyad, string telefon, string eposta)
        {
            UyeID = uyeId;
            AdSoyad = adSoyad;
            Telefon = telefon;
            Eposta = eposta;
        }
    }
}
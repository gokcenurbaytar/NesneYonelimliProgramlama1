namespace KutuphaneDB
{
    public class Kitap
    {
        public int KitapID { get; set; }
        public string KitapAdi { get; set; }
        public string Yazar { get; set; }
        public string Tur { get; set; }
        public int StokAdedi { get; set; }

        // Varsayılan Constructor
        public Kitap() { }

        // Ekleme işlemi için Parametreli Constructor
        public Kitap(string kitapAdi, string yazar, string tur, int stokAdedi)
        {
            KitapAdi = kitapAdi;
            Yazar = yazar;
            Tur = tur;
            StokAdedi = stokAdedi;
        }

        // Güncelleme işlemi için Parametreli Constructor (Overload)
        public Kitap(int kitapId, string kitapAdi, string yazar, string tur, int stokAdedi)
        {
            KitapID = kitapId;
            KitapAdi = kitapAdi;
            Yazar = yazar;
            Tur = tur;
            StokAdedi = stokAdedi;
        }
    }
}
using System;

namespace KutuphaneDB
{
    public class Odunc
    {
        public int OduncID { get; set; }
        public int UyeID { get; set; }
        public int KitapID { get; set; }
        public DateTime AlisTarihi { get; set; }
        public DateTime? IadeTarihi { get; set; }
        public string Durum { get; set; }

        public Odunc() { }

        // Ödünç verme işlemi için Constructor
        public Odunc(int uyeId, int kitapId, DateTime alisTarihi)
        {
            UyeID = uyeId;
            KitapID = kitapId;
            AlisTarihi = alisTarihi;
            Durum = "Ödünçte";
        }
    }
}
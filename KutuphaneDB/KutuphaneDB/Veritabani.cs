using System.Data.SqlClient;

namespace KutuphaneDB
{
    public class Veritabani
    {
        private string baglantiCumlesi;

        // Constructor (Yapıcı Metot)
        public Veritabani()
        {
            // Kendi SQL Server sunucu adınıza göre "." kısmını güncelleyebilirsiniz
            baglantiCumlesi = @"Server=.;Database=KutuphaneDB;Trusted_Connection=True;";
        }

        public SqlConnection BaglantiGetir()
        {
            return new SqlConnection(baglantiCumlesi);
        }
    }
}
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace HastaneRandevuSistemi.Data
{
    public class VeriTabani
    {
        // Yerel SQL Express sunucumuza Windows Kimlik Doğrulaması ile bağlanır.
        // TrustServerCertificate=True, yerel SSL sertifikası uyarısını engeller.
        private readonly string _baglantiCumlesi =
            @"Server=localhost\SQLEXPRESS;Database=HastaneRandevuDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // Bağlantı nesnesini dışarıya kontrollü şekilde üretir.
        public SqlConnection BaglantiAl()
        {
            return new SqlConnection(_baglantiCumlesi);
        }

        // SELECT sorguları için kullanılır; sonucu DataTable olarak döndürür (DataGridView'e bağlamak için idealdir).
        public DataTable ExecuteQuery(string sqlSorgu, params SqlParameter[] parametreler)
        {
            DataTable tablo = new DataTable();

            using (SqlConnection baglanti = BaglantiAl())
            using (SqlCommand komut = new SqlCommand(sqlSorgu, baglanti))
            {
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                using (SqlDataAdapter adaptör = new SqlDataAdapter(komut))
                {
                    baglanti.Open();
                    adaptör.Fill(tablo);
                }
            }

            return tablo;
        }

        // INSERT, UPDATE, DELETE sorguları için kullanılır; etkilenen satır sayısını döndürür.
        public int ExecuteNonQuery(string sqlSorgu, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = BaglantiAl())
            using (SqlCommand komut = new SqlCommand(sqlSorgu, baglanti))
            {
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                baglanti.Open();
                return komut.ExecuteNonQuery();
            }
        }
        public object? ExecuteScalar(string sqlSorgu, params SqlParameter[] parametreler)
        {
            using (SqlConnection baglanti = BaglantiAl())
            using (SqlCommand komut = new SqlCommand(sqlSorgu, baglanti))
            {
                if (parametreler != null && parametreler.Length > 0)
                {
                    komut.Parameters.AddRange(parametreler);
                }

                baglanti.Open();
                return komut.ExecuteScalar();
            }
        }
    }
}
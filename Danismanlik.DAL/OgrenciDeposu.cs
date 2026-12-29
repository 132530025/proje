using Danismanlik.Entities;
using MySqlConnector;

namespace Danismanlik.DAL;

public class OgrenciDeposu
{
    // Bu numarayla kayıt yoksa null döner.
    public Ogrenci? Bul(string ogrenciNo)
    {
        using var baglanti = Veritabani.BaglantiAc();

        const string sql = "SELECT id, ogrenci_no, ad_soyad, sifre_ozeti FROM ogrenci WHERE ogrenci_no = @no;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@no", ogrenciNo);

        using var okuyucu = komut.ExecuteReader();
        if (!okuyucu.Read())
            return null;

        return new Ogrenci(okuyucu.GetInt32(0), okuyucu.GetString(1), okuyucu.GetString(2), okuyucu.GetString(3));
    }

    public bool Ekle(string ogrenciNo, string adSoyad, string sifreOzeti)
    {
        using var baglanti = Veritabani.BaglantiAc();

        const string sql = "INSERT INTO ogrenci (ogrenci_no, ad_soyad, sifre_ozeti) VALUES (@no, @ad, @ozet);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@no", ogrenciNo);
        komut.Parameters.AddWithValue("@ad", adSoyad);
        komut.Parameters.AddWithValue("@ozet", sifreOzeti);

        try
        {
            return komut.ExecuteNonQuery() == 1;
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return false; // UNIQUE(ogrenci_no): bu numara zaten kayıtlı.
        }
    }
}

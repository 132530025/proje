using System.Collections.Generic;
using Danismanlik.Entities;
using MySqlConnector;

namespace Danismanlik.DAL;

public class DanismanDeposu
{
    public Danisman[] Listele()
    {
        List<Danisman> danismanlar = new();
        using var baglanti = Veritabani.BaglantiAc();

        const string sql = "SELECT id, ad_soyad, aktif, sifre_ozeti FROM danisman ORDER BY id;";
        using var komut = new MySqlCommand(sql, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            danismanlar.Add(new Danisman(
                okuyucu.GetInt32(0), okuyucu.GetString(1), okuyucu.GetBoolean(2), okuyucu.GetString(3)));
        }
        return danismanlar.ToArray();
    }

    public bool Ekle(string adSoyad, string sifreOzeti)
    {
        using var baglanti = Veritabani.BaglantiAc();

        const string sql = "INSERT INTO danisman (ad_soyad, sifre_ozeti) VALUES (@ad, @ozet);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@ad", adSoyad);
        komut.Parameters.AddWithValue("@ozet", sifreOzeti);

        try
        {
            return komut.ExecuteNonQuery() == 1;
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return false; // UNIQUE(ad_soyad): bu danışman zaten kayıtlı.
        }
    }

    public void AktifGuncelle(Danisman danisman)
    {
        using var baglanti = Veritabani.BaglantiAc();

        const string sql = "UPDATE danisman SET aktif = @aktif WHERE id = @id;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@aktif", danisman.Aktif);
        komut.Parameters.AddWithValue("@id", danisman.Id);
        komut.ExecuteNonQuery();
    }
}

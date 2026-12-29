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

        const string sql = "SELECT id, ad_soyad, aktif FROM danisman ORDER BY id;";
        using var komut = new MySqlCommand(sql, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            danismanlar.Add(new Danisman(
                okuyucu.GetInt32(0), okuyucu.GetString(1), okuyucu.GetBoolean(2)));
        }
        return danismanlar.ToArray();
    }

    public bool Ekle(string adSoyad)
    {
        using var baglanti = Veritabani.BaglantiAc();

        const string sql = "INSERT INTO danisman (ad_soyad) VALUES (@ad);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@ad", adSoyad);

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

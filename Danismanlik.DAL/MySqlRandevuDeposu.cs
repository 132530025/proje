using System;
using System.Collections.Generic;
using Danismanlik.Entities;
using MySqlConnector;

namespace Danismanlik.DAL;

public class MySqlRandevuDeposu : IRandevuDeposu
{
    public bool Ekle(Randevu randevu)
    {
        using var baglanti = Veritabani.BaglantiAc();

        const string sql =
            "INSERT INTO randevu (saat_id, ogrenci_id, tur, konu, durum, gorusme_notu)" +
            " VALUES (@saatId, @ogrenciId, @tur, @konu, @durum, @not);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@saatId", randevu.Saat.Id);
        komut.Parameters.AddWithValue("@ogrenciId", randevu.Ogrenci.Id);
        komut.Parameters.AddWithValue("@tur", TurKodu(randevu.Tur));
        komut.Parameters.AddWithValue("@konu", randevu.Konu);
        komut.Parameters.AddWithValue("@durum", randevu.Durum);
        komut.Parameters.AddWithValue("@not", randevu.GorusmeNotu);

        try
        {
            komut.ExecuteNonQuery();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return false; // UNIQUE(aktif_saat_id): bu saat az önce alınmış.
        }

        randevu.Id = (int)komut.LastInsertedId;
        return true;
    }

    public Randevu[] Listele()
    {
        List<Randevu> randevular = new();
        using var baglanti = Veritabani.BaglantiAc();

        const string sql =
            "SELECT r.id, r.tur, r.konu, r.durum, r.gorusme_notu," +
            " o.id, o.ogrenci_no, o.ad_soyad, s.id, s.baslangic, d.id, d.ad_soyad, d.aktif" +
            " FROM randevu r" +
            " JOIN ogrenci o ON o.id = r.ogrenci_id" +
            " JOIN musait_saat s ON s.id = r.saat_id" +
            " JOIN danisman d ON d.id = s.danisman_id" +
            " ORDER BY s.baslangic, r.id;";
        using var komut = new MySqlCommand(sql, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            string durum = okuyucu.GetString(3);
            var ogrenci = new Ogrenci(okuyucu.GetInt32(5), okuyucu.GetString(6), okuyucu.GetString(7));
            var danisman = new Danisman(okuyucu.GetInt32(10), okuyucu.GetString(11), okuyucu.GetBoolean(12));
            var saat = new MusaitSaat(okuyucu.GetInt32(8), danisman, okuyucu.GetDateTime(9), durum != "İptal");
            randevular.Add(new Randevu(
                okuyucu.GetInt32(0), ogrenci, saat, TurOlustur(okuyucu.GetString(1)),
                okuyucu.GetString(2), durum, okuyucu.GetString(4)));
        }
        return randevular.ToArray();
    }

    public void DurumGuncelle(Randevu randevu)
    {
        using var baglanti = Veritabani.BaglantiAc();

        const string sql = "UPDATE randevu SET durum = @durum, gorusme_notu = @not WHERE id = @id;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@durum", randevu.Durum);
        komut.Parameters.AddWithValue("@not", randevu.GorusmeNotu);
        komut.Parameters.AddWithValue("@id", randevu.Id);
        komut.ExecuteNonQuery();
    }

    // Tabloda türün kendisi değil kodu duruyor. Okurken doğru alt sınıfı oluşturuyoruz.
    private static string TurKodu(GorusmeTuru tur)
    {
        return tur is OnlineGorusme ? "Online" : "YuzYuze";
    }

    private static GorusmeTuru TurOlustur(string kod)
    {
        return kod switch
        {
            "Online" => new OnlineGorusme(),
            "YuzYuze" => new YuzYuzeGorusme(),
            _ => throw new InvalidOperationException("Bilinmeyen görüşme türü: " + kod)
        };
    }
}

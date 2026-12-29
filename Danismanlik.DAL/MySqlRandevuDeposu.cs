using System;
using System.Collections.Generic;
using Danismanlik.Entities;
using MySqlConnector;

namespace Danismanlik.DAL;

public class MySqlRandevuDeposu : IRandevuDeposu
{
    public void Ekle(Randevu randevu)
    {
        using var baglanti = Veritabani.BaglantiAc();

        const string sql =
            "INSERT INTO randevu (danisman_id, ogrenci_no, tur, baslangic, konu, durum, gorusme_notu)" +
            " VALUES (@danismanId, @ogrenciNo, @tur, @baslangic, @konu, @durum, @not);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@danismanId", randevu.Danisman.Id);
        komut.Parameters.AddWithValue("@ogrenciNo", randevu.OgrenciNo);
        komut.Parameters.AddWithValue("@tur", TurKodu(randevu.Tur));
        komut.Parameters.AddWithValue("@baslangic", randevu.Baslangic);
        komut.Parameters.AddWithValue("@konu", randevu.Konu);
        komut.Parameters.AddWithValue("@durum", randevu.Durum);
        komut.Parameters.AddWithValue("@not", randevu.GorusmeNotu);
        komut.ExecuteNonQuery();

        randevu.Id = (int)komut.LastInsertedId;
    }

    public Randevu[] Listele()
    {
        List<Randevu> randevular = new();
        using var baglanti = Veritabani.BaglantiAc();

        const string sql =
            "SELECT r.id, r.ogrenci_no, r.tur, r.baslangic, r.konu, r.durum, r.gorusme_notu," +
            " d.id, d.ad_soyad, d.aktif" +
            " FROM randevu r JOIN danisman d ON d.id = r.danisman_id ORDER BY r.id;";
        using var komut = new MySqlCommand(sql, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            var danisman = new Danisman(okuyucu.GetInt32(7), okuyucu.GetString(8), okuyucu.GetBoolean(9));
            randevular.Add(new Randevu(
                okuyucu.GetInt32(0), danisman, okuyucu.GetString(1), TurOlustur(okuyucu.GetString(2)),
                okuyucu.GetDateTime(3), okuyucu.GetString(4), okuyucu.GetString(5), okuyucu.GetString(6)));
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

using System;
using System.Collections.Generic;
using Danismanlik.Entities;
using MySqlConnector;

namespace Danismanlik.DAL;

public class MusaitSaatDeposu
{
    // Kaldırılan saatler (acik = 0) gelmez.
    public MusaitSaat[] Listele()
    {
        List<MusaitSaat> saatler = new();
        using var baglanti = Veritabani.BaglantiAc();

        const string sql =
            "SELECT s.id, s.baslangic, d.id, d.ad_soyad, d.aktif," +
            " EXISTS (SELECT 1 FROM randevu r WHERE r.saat_id = s.id AND r.durum <> 'İptal')" +
            " FROM musait_saat s JOIN danisman d ON d.id = s.danisman_id" +
            " WHERE s.acik = 1 ORDER BY s.baslangic;";
        using var komut = new MySqlCommand(sql, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            var danisman = new Danisman(okuyucu.GetInt32(2), okuyucu.GetString(3), okuyucu.GetBoolean(4));
            saatler.Add(new MusaitSaat(
                okuyucu.GetInt32(0), danisman, okuyucu.GetDateTime(1), okuyucu.GetInt32(5) == 1));
        }
        return saatler.ToArray();
    }

    public void Ekle(Danisman danisman, DateTime baslangic)
    {
        using var baglanti = Veritabani.BaglantiAc();

        const string sql = "INSERT INTO musait_saat (danisman_id, baslangic) VALUES (@danismanId, @baslangic);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@danismanId", danisman.Id);
        komut.Parameters.AddWithValue("@baslangic", baslangic);
        komut.ExecuteNonQuery();
    }

    // Saat silinmez, kapatılır. Böylece iptal edilmiş eski randevuların kaydı bozulmaz.
    public void Kapat(MusaitSaat saat)
    {
        using var baglanti = Veritabani.BaglantiAc();

        const string sql = "UPDATE musait_saat SET acik = 0 WHERE id = @id;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@id", saat.Id);
        komut.ExecuteNonQuery();
    }
}

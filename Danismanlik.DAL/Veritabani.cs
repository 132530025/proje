using System;
using System.IO;
using System.Text.Json;
using MySqlConnector;

namespace Danismanlik.DAL;

// MySQL kullanan bütün depolar bağlantıyı buradan alır.
public static class Veritabani
{
    public static MySqlConnection BaglantiAc()
    {
        // Şifre kodda durmasın diye bağlantı bilgileri ayarlar.json'dan okunuyor.
        string dosya = Path.Combine(AppContext.BaseDirectory, "ayarlar.json");
        BaglantiAyari ayar = JsonSerializer.Deserialize<BaglantiAyari>(File.ReadAllText(dosya)) ?? new BaglantiAyari();

        var dize = new MySqlConnectionStringBuilder
        {
            Server = ayar.Sunucu,
            Port = ayar.Port,
            Database = ayar.Veritabani,
            UserID = ayar.Kullanici,
            Password = ayar.Sifre,
            SslMode = MySqlSslMode.Preferred,
            ConnectionTimeout = 5
        };

        var baglanti = new MySqlConnection(dize.ConnectionString);
        baglanti.Open();
        return baglanti;
    }

    // Kullanıcıya sunucudan gelen ham hata yerine anlaşılır bir mesaj gösterilir.
    public static string HataAciklamasi(Exception hata)
    {
        if (hata is FileNotFoundException)
            return "ayarlar.json bulunamadı. README'deki kurulum adımlarına bakın.";

        if (hata is JsonException)
            return "ayarlar.json okunamadı. Dosyanın yazımını kontrol edin.";

        if (hata is MySqlException mysql)
        {
            return mysql.Number switch
            {
                1045 => "Oturum açılamadı. Kullanıcı adını ve şifreyi kontrol edin.",
                1044 or 1049 => "Veritabanı açılamadı. Veritabanı adını kontrol edin.",
                1146 => "Tablolar bulunamadı. Önce database klasöründeki betikleri çalıştırın.",
                1406 => "Yazılan metin çok uzun.",
                1042 => "Sunucuya bağlanılamadı. VPN bağlantısını kontrol edin.",
                _ => $"Veritabanı hatası ({mysql.Number})."
            };
        }

        return "İşlem tamamlanamadı.";
    }
}

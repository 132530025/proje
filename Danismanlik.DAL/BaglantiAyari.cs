namespace Danismanlik.DAL;

// ayarlar.json dosyasındaki alanlar
public class BaglantiAyari
{
    public string Sunucu { get; set; } = "";
    public uint Port { get; set; } = 3306;
    public string Veritabani { get; set; } = "";
    public string Kullanici { get; set; } = "";
    public string Sifre { get; set; } = "";
}

namespace Danismanlik.Entities;

// Öğrenci ve danışmanın ortak yanları: ikisi de sisteme şifreyle girer.
public abstract class Kullanici
{
    private readonly string _sifreOzeti;

    public int Id { get; }
    public string AdSoyad { get; }

    protected Kullanici(int id, string adSoyad, string sifreOzeti)
    {
        Id = id;
        AdSoyad = adSoyad;
        _sifreOzeti = sifreOzeti;
    }

    // Şifrenin özeti dışarı verilmez, sadece yazılan şifre doğru mu diye sorulur.
    public bool SifreDogruMu(string sifre)
    {
        return Sifre.DogruMu(sifre, _sifreOzeti);
    }

    // Ekranın üstünde kimin giriş yaptığını göstermek için
    public abstract string Tanitim();

    // Randevu bu kullanıcıya mı ait? Öğrenci ve danışman buna farklı cevap verir.
    public abstract bool RandevusuMu(Randevu randevu);
}

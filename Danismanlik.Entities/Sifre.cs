using System;
using System.Security.Cryptography;

namespace Danismanlik.Entities;

// Şifre veritabanına açık yazılmaz, özeti (hash) yazılır.
// Özetten şifreye geri dönülemez. Girişte yazılan şifrenin özeti alınıp kayıtlı özetle karşılaştırılır.
public static class Sifre
{
    public static string Ozetle(string sifre)
    {
        // Rastgele ek (tuz) sayesinde aynı şifreyi kullanan iki kişinin özeti farklı olur.
        byte[] tuz = RandomNumberGenerator.GetBytes(16);
        return Convert.ToBase64String(tuz) + ":" + Convert.ToBase64String(Hesapla(sifre, tuz));
    }

    public static bool DogruMu(string sifre, string kayitliOzet)
    {
        string[] parcalar = kayitliOzet.Split(':');
        if (parcalar.Length != 2)
            return false;

        byte[] tuz = Convert.FromBase64String(parcalar[0]);
        byte[] ozet = Convert.FromBase64String(parcalar[1]);
        return CryptographicOperations.FixedTimeEquals(ozet, Hesapla(sifre, tuz));
    }

    private static byte[] Hesapla(string sifre, byte[] tuz)
    {
        return Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, 100000, HashAlgorithmName.SHA256, 32);
    }
}

using System.Collections.Generic;
using Danismanlik.DAL;
using Danismanlik.Entities;

namespace Danismanlik.BLL;

// Giriş, öğrenci kaydı ve danışman ekleme kuralları
public class KullaniciServisi
{
    private const int EnKisaSifre = 6;

    private readonly OgrenciDeposu _ogrenciDeposu = new();
    private readonly DanismanDeposu _danismanDeposu = new();
    private readonly IRandevuDeposu _randevuDeposu = new MySqlRandevuDeposu();

    // Numara veya şifre yanlışsa null döner.
    public Ogrenci? OgrenciGiris(string ogrenciNo, string sifre)
    {
        Ogrenci? ogrenci = _ogrenciDeposu.Bul(ogrenciNo.Trim());
        if (ogrenci == null || !ogrenci.SifreDogruMu(sifre))
            return null;

        return ogrenci;
    }

    // Şifre yanlışsa veya danışman pasifse null döner.
    public Danisman? DanismanGiris(Danisman secili, string sifre)
    {
        foreach (Danisman d in AktifDanismanlariGetir())
        {
            if (d.Id == secili.Id && d.SifreDogruMu(sifre))
                return d;
        }
        return null;
    }

    // Kayıt yapılırsa "" döner, yapılmazsa sebebini döner.
    public string OgrenciKaydet(string ogrenciNo, string adSoyad, string sifre, string sifreTekrar)
    {
        string no = ogrenciNo.Trim();
        if (!NumaraUygunMu(no))
            return "Öğrenci numarası 9 rakam olmalı.";

        if (string.IsNullOrWhiteSpace(adSoyad))
            return "Ad soyad girin.";

        if (sifre.Length < EnKisaSifre)
            return "Şifre en az 6 karakter olmalı.";

        if (sifre != sifreTekrar)
            return "İki şifre aynı değil.";

        if (!_ogrenciDeposu.Ekle(no, adSoyad.Trim(), Sifre.Ozetle(sifre)))
            return "Bu öğrenci numarası zaten kayıtlı.";

        return "";
    }

    private static bool NumaraUygunMu(string no)
    {
        if (no.Length != 9)
            return false;

        foreach (char c in no)
        {
            if (c < '0' || c > '9')
                return false;
        }
        return true;
    }

    public Danisman[] DanismanlariGetir()
    {
        return _danismanDeposu.Listele();
    }

    public Danisman[] AktifDanismanlariGetir()
    {
        List<Danisman> aktifler = new();
        foreach (Danisman d in _danismanDeposu.Listele())
        {
            if (d.Aktif)
                aktifler.Add(d);
        }
        return aktifler.ToArray();
    }

    // Danışman eklenirse "" döner, eklenmezse sebebini döner.
    public string DanismanEkle(string adSoyad, string sifre)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
            return "Danışmanın adını girin.";

        if (sifre.Length < EnKisaSifre)
            return "Şifre en az 6 karakter olmalı.";

        if (!_danismanDeposu.Ekle(adSoyad.Trim(), Sifre.Ozetle(sifre)))
            return "Bu danışman zaten kayıtlı.";

        return "";
    }

    // Pasife alınırsa "" döner, alınmazsa sebebini döner.
    public string DanismanPasifeAl(Danisman girisYapan, Danisman secili)
    {
        if (secili.Id == girisYapan.Id)
            return "Kendinizi pasife alamazsınız.";

        foreach (Randevu r in _randevuDeposu.Listele())
        {
            if (secili.RandevusuMu(r) && (r.Durum == "Bekliyor" || r.Durum == "Onaylandı"))
                return "Bu danışmanın bitmemiş randevuları var.";
        }

        // Listedeki bilgi eski olabilir, son halini veritabanından alıyoruz.
        foreach (Danisman d in _danismanDeposu.Listele())
        {
            if (d.Id == secili.Id && d.PasifeAl())
            {
                _danismanDeposu.AktifGuncelle(d);
                return "";
            }
        }
        return "Bu danışman zaten pasif.";
    }
}

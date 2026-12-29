using System;
using System.Collections.Generic;
using Danismanlik.DAL;
using Danismanlik.Entities;

namespace Danismanlik.BLL;

public class RandevuServisi
{
    private readonly IRandevuDeposu _randevuDeposu = new MySqlRandevuDeposu();
    private readonly DanismanDeposu _danismanDeposu = new();

    public Danisman[] DanismanlariGetir()
    {
        return _danismanDeposu.Listele();
    }

    // Randevu verirken sadece aktif danışmanlar seçilebilir.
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

    public bool DanismanEkle(string adSoyad)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
            return false;

        string temizAd = adSoyad.Trim();
        foreach (Danisman d in _danismanDeposu.Listele())
        {
            if (string.Equals(d.AdSoyad, temizAd, StringComparison.OrdinalIgnoreCase))
                return false;
        }

        return _danismanDeposu.Ekle(temizAd);
    }

    public bool DanismanPasifeAl(Danisman danisman)
    {
        // Listedeki bilgi eski olabilir, son halini veritabanından alıyoruz.
        foreach (Danisman d in _danismanDeposu.Listele())
        {
            if (d.Id == danisman.Id && d.PasifeAl())
            {
                _danismanDeposu.AktifGuncelle(d);
                return true;
            }
        }
        return false;
    }

    public GorusmeTuru[] TurleriGetir()
    {
        return new GorusmeTuru[] { new YuzYuzeGorusme(), new OnlineGorusme() };
    }

    public Randevu[] RandevulariGetir()
    {
        return _randevuDeposu.Listele();
    }

    // danisman null ise bütün danışmanlar, durum "Tümü" ise bütün durumlar gelir.
    public Randevu[] Ara(Danisman? danisman, string durum, string ogrenciNo)
    {
        List<Randevu> sonuc = new();
        string arananNo = ogrenciNo.Trim();

        foreach (Randevu r in _randevuDeposu.Listele())
        {
            if (danisman != null && r.Danisman.Id != danisman.Id)
                continue;

            if (durum != "Tümü" && r.Durum != durum)
                continue;

            if (arananNo != "" && !r.OgrenciNo.Contains(arananNo))
                continue;

            sonuc.Add(r);
        }

        return sonuc.ToArray();
    }

    // Randevu kaydedilirse "" döner, kaydedilmezse sebebini döner.
    public string Olustur(Danisman danisman, string ogrenciNo, GorusmeTuru tur, DateTime baslangic, string konu)
    {
        if (!danisman.Aktif)
            return "Bu danışman pasif, randevu verilemez.";

        if (string.IsNullOrWhiteSpace(ogrenciNo))
            return "Öğrenci numarasını girin.";

        if (string.IsNullOrWhiteSpace(konu))
            return "Görüşme konusunu girin.";

        if (baslangic < DateTime.Now)
            return "Geçmiş bir saate randevu verilemez.";

        Randevu yeni = new Randevu(danisman, ogrenciNo.Trim(), tur, baslangic, konu.Trim());

        // Aynı danışmanın saati çakışan randevusu var mı? İptal edilenler sayılmaz.
        foreach (Randevu eski in _randevuDeposu.Listele())
        {
            if (eski.Danisman.Id == danisman.Id && eski.Durum != "İptal" && yeni.SaatiKesisiyor(eski))
                return "Bu saatte danışmanın başka randevusu var.";
        }

        _randevuDeposu.Ekle(yeni);
        return "";
    }

    public bool Onayla(Randevu randevu)
    {
        Randevu? guncel = Bul(randevu.Id);
        if (guncel == null || !guncel.Onayla())
            return false;

        _randevuDeposu.DurumGuncelle(guncel);
        return true;
    }

    public bool Tamamla(Randevu randevu, string not)
    {
        Randevu? guncel = Bul(randevu.Id);
        if (guncel == null || !guncel.Tamamla(not))
            return false;

        _randevuDeposu.DurumGuncelle(guncel);
        return true;
    }

    public bool IptalEt(Randevu randevu)
    {
        Randevu? guncel = Bul(randevu.Id);
        if (guncel == null || !guncel.IptalEt())
            return false;

        _randevuDeposu.DurumGuncelle(guncel);
        return true;
    }

    // Randevunun veritabanındaki son halini getirir.
    private Randevu? Bul(int id)
    {
        foreach (Randevu r in _randevuDeposu.Listele())
        {
            if (r.Id == id)
                return r;
        }
        return null;
    }

    // Formlar veri katmanını bilmediği için hata mesajını servisten alır.
    public static string HataAciklamasi(Exception hata)
    {
        return Veritabani.HataAciklamasi(hata);
    }
}

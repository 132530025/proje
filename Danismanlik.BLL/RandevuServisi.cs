using System;
using System.Collections.Generic;
using Danismanlik.DAL;
using Danismanlik.Entities;

namespace Danismanlik.BLL;

// Uygun saat ve randevu kuralları
public class RandevuServisi
{
    private readonly IRandevuDeposu _randevuDeposu = new MySqlRandevuDeposu();
    private readonly MusaitSaatDeposu _saatDeposu = new();

    public GorusmeTuru[] TurleriGetir()
    {
        return new GorusmeTuru[] { new YuzYuzeGorusme(), new OnlineGorusme() };
    }

    // ---- Uygun saatler ----

    // Danışmanın bundan sonraki saatleri, dolu olanlar da gelir.
    public MusaitSaat[] SaatleriGetir(Danisman danisman)
    {
        List<MusaitSaat> saatler = new();
        foreach (MusaitSaat s in _saatDeposu.Listele())
        {
            if (s.Danisman.Id == danisman.Id && s.Baslangic > DateTime.Now)
                saatler.Add(s);
        }
        return saatler.ToArray();
    }

    // Öğrenciye sadece boş saatler gösterilir.
    public MusaitSaat[] BosSaatleriGetir(Danisman danisman)
    {
        List<MusaitSaat> boslar = new();
        foreach (MusaitSaat s in SaatleriGetir(danisman))
        {
            if (!s.Dolu)
                boslar.Add(s);
        }
        return boslar.ToArray();
    }

    // Saat eklenirse "" döner, eklenmezse sebebini döner.
    public string SaatEkle(Danisman danisman, DateTime baslangic)
    {
        if (baslangic < DateTime.Now)
            return "Geçmiş bir saat eklenemez.";

        // Başlamış ama bitmemiş saat de çakışabilir, o yüzden bütün saatlere bakıyoruz.
        foreach (MusaitSaat s in _saatDeposu.Listele())
        {
            if (s.Danisman.Id == danisman.Id && s.Kesisiyor(baslangic))
                return "Bu saat, " + s.Baslangic.ToString("HH:mm") + " saatinizle çakışıyor.";
        }

        _saatDeposu.Ekle(danisman, baslangic);
        return "";
    }

    public string SaatKaldir(Danisman danisman, MusaitSaat saat)
    {
        // Ekran açıkken bir öğrenci bu saati almış olabilir, son haline bakıyoruz.
        MusaitSaat? guncel = SaatBul(saat.Id);
        if (guncel == null || guncel.Danisman.Id != danisman.Id)
            return "Bu saat zaten kaldırılmış.";

        if (guncel.Dolu)
            return "Bu saatte randevu var. Önce randevuyu iptal edin.";

        _saatDeposu.Kapat(guncel);
        return "";
    }

    private MusaitSaat? SaatBul(int id)
    {
        foreach (MusaitSaat s in _saatDeposu.Listele())
        {
            if (s.Id == id)
                return s;
        }
        return null;
    }

    // ---- Randevular ----

    // Öğrenci kendi aldığı, danışman kendisinden alınan randevuları görür.
    // durum "Tümü" ise bütün durumlar, tarih null ise bütün günler gelir.
    public Randevu[] Ara(Kullanici kullanici, string durum, string ogrenciNo = "", DateTime? tarih = null)
    {
        List<Randevu> sonuc = new();
        string arananNo = ogrenciNo.Trim();

        foreach (Randevu r in _randevuDeposu.Listele())
        {
            if (!kullanici.RandevusuMu(r))
                continue;

            if (durum != "Tümü" && r.Durum != durum)
                continue;

            if (arananNo != "" && !r.Ogrenci.OgrenciNo.Contains(arananNo))
                continue;

            if (tarih != null && r.Baslangic.Date != tarih.Value.Date)
                continue;

            sonuc.Add(r);
        }

        return sonuc.ToArray();
    }

    // Randevu alınırsa "" döner, alınmazsa sebebini döner.
    public string RandevuAl(Ogrenci ogrenci, MusaitSaat saat, GorusmeTuru tur, string konu)
    {
        if (string.IsNullOrWhiteSpace(konu))
            return "Görüşme konusunu girin.";

        MusaitSaat? guncel = SaatBul(saat.Id);
        if (guncel == null || !guncel.Danisman.Aktif)
            return "Bu saat artık uygun değil.";

        if (guncel.Dolu)
            return "Bu saat dolu, başka bir saat seçin.";

        if (guncel.Baslangic < DateTime.Now)
            return "Geçmiş bir saate randevu alınamaz.";

        Randevu yeni = new Randevu(ogrenci, guncel, tur, konu.Trim());

        // Öğrenci aynı saatte iki ayrı danışmana gidemez.
        foreach (Randevu eski in Ara(ogrenci, "Tümü"))
        {
            if (eski.Durum != "İptal" && yeni.SaatiKesisiyor(eski))
                return "Bu saatte başka bir randevunuz var.";
        }

        if (!_randevuDeposu.Ekle(yeni))
            return "Bu saat az önce alındı, başka bir saat seçin.";

        return "";
    }

    public bool Onayla(Danisman danisman, Randevu randevu)
    {
        Randevu? guncel = Bul(danisman, randevu.Id);
        if (guncel == null || !guncel.Onayla())
            return false;

        _randevuDeposu.DurumGuncelle(guncel);
        return true;
    }

    public bool Tamamla(Danisman danisman, Randevu randevu, string not)
    {
        Randevu? guncel = Bul(danisman, randevu.Id);
        if (guncel == null || !guncel.Tamamla(not))
            return false;

        _randevuDeposu.DurumGuncelle(guncel);
        return true;
    }

    // Randevuyu hem öğrenci hem danışman iptal edebilir. Saat yeniden boşalır.
    public bool IptalEt(Kullanici kullanici, Randevu randevu)
    {
        Randevu? guncel = Bul(kullanici, randevu.Id);
        if (guncel == null || !guncel.IptalEt())
            return false;

        _randevuDeposu.DurumGuncelle(guncel);
        return true;
    }

    // Randevunun veritabanındaki son halini getirir. Başkasının randevusuysa null döner.
    private Randevu? Bul(Kullanici kullanici, int id)
    {
        foreach (Randevu r in Ara(kullanici, "Tümü"))
        {
            if (r.Id == id)
                return r;
        }
        return null;
    }
}

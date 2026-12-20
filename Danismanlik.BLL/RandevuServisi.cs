using System;
using Danismanlik.DAL;
using Danismanlik.Entities;

namespace Danismanlik.BLL;

public class RandevuServisi
{
    private readonly IRandevuDeposu _randevuDeposu = new BellekRandevuDeposu();
    private readonly DanismanDeposu _danismanDeposu = new();

    public Danisman[] DanismanlariGetir()
    {
        return _danismanDeposu.Listele();
    }

    public GorusmeTuru[] TurleriGetir()
    {
        return new GorusmeTuru[] { new YuzYuzeGorusme(), new OnlineGorusme() };
    }

    public Randevu[] RandevulariGetir()
    {
        return _randevuDeposu.Listele();
    }

    // Randevu kaydedilirse "" döner, kaydedilmezse sebebini döner.
    public string Olustur(Danisman danisman, string ogrenciNo, GorusmeTuru tur, DateTime baslangic, string konu)
    {
        if (string.IsNullOrWhiteSpace(ogrenciNo))
            return "Öğrenci numarasını girin.";

        if (string.IsNullOrWhiteSpace(konu))
            return "Görüşme konusunu girin.";

        if (baslangic < DateTime.Now)
            return "Geçmiş bir saate randevu verilemez.";

        Randevu yeni = new Randevu(danisman, ogrenciNo.Trim(), tur, baslangic, konu.Trim());
        _randevuDeposu.Ekle(yeni);
        return "";
    }
}

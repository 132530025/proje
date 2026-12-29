using System;

namespace Danismanlik.Entities;

public class Randevu
{
    public int Id { get; set; }
    public Ogrenci Ogrenci { get; }
    public MusaitSaat Saat { get; }
    public GorusmeTuru Tur { get; }
    public string Konu { get; }

    // Durum dışarıdan değiştirilemez, sadece aşağıdaki metotlarla değişir.
    public string Durum { get; private set; } = "Bekliyor";
    public string GorusmeNotu { get; private set; } = "";

    // Danışman ve başlangıç, seçilen saatten gelir.
    public Danisman Danisman => Saat.Danisman;
    public DateTime Baslangic => Saat.Baslangic;
    public DateTime Bitis => Baslangic.AddMinutes(Tur.SureDakika);

    public Randevu(Ogrenci ogrenci, MusaitSaat saat, GorusmeTuru tur, string konu)
    {
        Ogrenci = ogrenci;
        Saat = saat;
        Tur = tur;
        Konu = konu;
    }

    // Veritabanından okurken kullanılır, kayıtlı durum ve not geri yüklenir.
    public Randevu(int id, Ogrenci ogrenci, MusaitSaat saat, GorusmeTuru tur, string konu,
        string durum, string gorusmeNotu) : this(ogrenci, saat, tur, konu)
    {
        Id = id;
        Durum = durum;
        GorusmeNotu = gorusmeNotu;
    }

    public bool Onayla()
    {
        if (Durum != "Bekliyor")
            return false;

        Durum = "Onaylandı";
        return true;
    }

    public bool Tamamla(string not)
    {
        if (Durum != "Onaylandı" || string.IsNullOrWhiteSpace(not))
            return false;

        GorusmeNotu = not.Trim();
        Durum = "Tamamlandı";
        return true;
    }

    public bool IptalEt()
    {
        if (Durum == "Tamamlandı" || Durum == "İptal")
            return false;

        Durum = "İptal";
        return true;
    }

    // İki randevunun saatleri üst üste geliyor mu?
    public bool SaatiKesisiyor(Randevu diger)
    {
        return Baslangic < diger.Bitis && Bitis > diger.Baslangic;
    }
}

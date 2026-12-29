using System;

namespace Danismanlik.Entities;

public class Randevu
{
    public int Id { get; set; }
    public Danisman Danisman { get; }
    public string OgrenciNo { get; }
    public GorusmeTuru Tur { get; }
    public DateTime Baslangic { get; }
    public string Konu { get; }

    // Durum dışarıdan değiştirilemez, sadece aşağıdaki metotlarla değişir.
    public string Durum { get; private set; } = "Bekliyor";
    public string GorusmeNotu { get; private set; } = "";

    public DateTime Bitis => Baslangic.AddMinutes(Tur.SureDakika);

    public Randevu(Danisman danisman, string ogrenciNo, GorusmeTuru tur, DateTime baslangic, string konu)
    {
        Danisman = danisman;
        OgrenciNo = ogrenciNo;
        Tur = tur;
        Baslangic = baslangic;
        Konu = konu;
    }

    // Veritabanından okurken kullanılır, kayıtlı durum ve not geri yüklenir.
    public Randevu(int id, Danisman danisman, string ogrenciNo, GorusmeTuru tur, DateTime baslangic, string konu,
        string durum, string gorusmeNotu) : this(danisman, ogrenciNo, tur, baslangic, konu)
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

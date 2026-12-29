using System;

namespace Danismanlik.Entities;

// Danışmanın görüşmeye ayırdığı 20 dakikalık saat. Öğrenci bunlardan birini seçer.
public class MusaitSaat
{
    // En uzun görüşme türü (yüz yüze) 20 dakika sürüyor.
    public const int SureDakika = 20;

    public int Id { get; }
    public Danisman Danisman { get; }
    public DateTime Baslangic { get; }
    public DateTime Bitis => Baslangic.AddMinutes(SureDakika);

    // Bu saate alınmış, iptal edilmemiş bir randevu var mı?
    public bool Dolu { get; }

    public MusaitSaat(int id, Danisman danisman, DateTime baslangic, bool dolu)
    {
        Id = id;
        Danisman = danisman;
        Baslangic = baslangic;
        Dolu = dolu;
    }

    public bool Kesisiyor(DateTime baslangic)
    {
        return baslangic < Bitis && baslangic.AddMinutes(SureDakika) > Baslangic;
    }

    public override string ToString()
    {
        string yazi = Baslangic.ToString("dd.MM.yyyy dddd HH:mm");
        if (Dolu)
            yazi += " (dolu)";

        return yazi;
    }
}

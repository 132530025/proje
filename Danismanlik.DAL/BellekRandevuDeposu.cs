using System.Collections.Generic;
using Danismanlik.Entities;

namespace Danismanlik.DAL;

public class BellekRandevuDeposu : IRandevuDeposu
{
    private readonly List<Randevu> _randevular = new();
    private int _sonId = 0;

    public bool Ekle(Randevu randevu)
    {
        foreach (Randevu r in _randevular)
        {
            if (r.Saat.Id == randevu.Saat.Id && r.Durum != "İptal")
                return false;
        }

        _sonId++;
        randevu.Id = _sonId;
        _randevular.Add(randevu);
        return true;
    }

    public Randevu[] Listele()
    {
        return _randevular.ToArray();
    }

    public void DurumGuncelle(Randevu randevu)
    {
        // Listede aynı nesne duruyor, ayrıca kaydetmeye gerek yok.
    }
}

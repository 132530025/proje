using System.Collections.Generic;
using Danismanlik.Entities;

namespace Danismanlik.DAL;

public class BellekRandevuDeposu : IRandevuDeposu
{
    private readonly List<Randevu> _randevular = new();
    private int _sonId = 0;

    public void Ekle(Randevu randevu)
    {
        _sonId++;
        randevu.Id = _sonId;
        _randevular.Add(randevu);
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

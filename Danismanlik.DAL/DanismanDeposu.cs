using System.Collections.Generic;
using Danismanlik.Entities;

namespace Danismanlik.DAL;

public class DanismanDeposu
{
    private readonly List<Danisman> _danismanlar = new();

    public DanismanDeposu()
    {
        // Veritabanına bağlanana kadar örnek kayıtlar
        _danismanlar.Add(new Danisman(1, "Dr. Ayşe Yılmaz"));
        _danismanlar.Add(new Danisman(2, "Doç. Dr. Mehmet Kaya"));
    }

    public Danisman[] Listele()
    {
        return _danismanlar.ToArray();
    }

    public void Ekle(string adSoyad)
    {
        int yeniId = _danismanlar.Count + 1;
        _danismanlar.Add(new Danisman(yeniId, adSoyad));
    }
}

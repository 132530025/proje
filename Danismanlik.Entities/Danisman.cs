namespace Danismanlik.Entities;

public class Danisman
{
    public int Id { get; }
    public string AdSoyad { get; }

    // Danışman silinmez, pasife alınır. Pasif danışmana yeni randevu verilmez.
    public bool Aktif { get; private set; } = true;

    public Danisman(int id, string adSoyad)
    {
        Id = id;
        AdSoyad = adSoyad;
    }

    // Veritabanından okurken kullanılır.
    public Danisman(int id, string adSoyad, bool aktif) : this(id, adSoyad)
    {
        Aktif = aktif;
    }

    public bool PasifeAl()
    {
        if (!Aktif)
            return false;

        Aktif = false;
        return true;
    }

    public override string ToString()
    {
        if (Aktif)
            return AdSoyad;

        return AdSoyad + " (pasif)";
    }
}

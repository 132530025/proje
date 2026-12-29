namespace Danismanlik.Entities;

public class Danisman : Kullanici
{
    // Danışman silinmez, pasife alınır. Pasif danışman giriş yapamaz, randevu alamaz.
    public bool Aktif { get; private set; }

    public Danisman(int id, string adSoyad, bool aktif = true, string sifreOzeti = "") : base(id, adSoyad, sifreOzeti)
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

    public override string Tanitim()
    {
        return "Danışman: " + AdSoyad;
    }

    // Kendisinden alınan randevular
    public override bool RandevusuMu(Randevu randevu)
    {
        return randevu.Danisman.Id == Id;
    }

    public override string ToString()
    {
        if (Aktif)
            return AdSoyad;

        return AdSoyad + " (pasif)";
    }
}

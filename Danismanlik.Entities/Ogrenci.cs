namespace Danismanlik.Entities;

public class Ogrenci : Kullanici
{
    public string OgrenciNo { get; }

    public Ogrenci(int id, string ogrenciNo, string adSoyad, string sifreOzeti = "") : base(id, adSoyad, sifreOzeti)
    {
        OgrenciNo = ogrenciNo;
    }

    public override string Tanitim()
    {
        return "Öğrenci: " + AdSoyad + " (" + OgrenciNo + ")";
    }

    // Kendi aldığı randevular
    public override bool RandevusuMu(Randevu randevu)
    {
        return randevu.Ogrenci.Id == Id;
    }
}

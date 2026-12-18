namespace Danismanlik.Entities;

public class Danisman
{
    public int Id { get; }
    public string AdSoyad { get; }

    public Danisman(int id, string adSoyad)
    {
        Id = id;
        AdSoyad = adSoyad;
    }
}

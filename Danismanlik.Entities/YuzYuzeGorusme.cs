namespace Danismanlik.Entities;

public class YuzYuzeGorusme : GorusmeTuru
{
    public override string Ad => "Yüz yüze";
    public override int SureDakika => 20;

    public override string Aciklama()
    {
        return "Danışmanın odasında yapılır. Süre 20 dakika.";
    }
}

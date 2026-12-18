namespace Danismanlik.Entities;

public class OnlineGorusme : GorusmeTuru
{
    public override string Ad => "Online";
    public override int SureDakika => 15;

    public override string Aciklama()
    {
        return "Teams üzerinden yapılır. Süre 15 dakika.";
    }
}

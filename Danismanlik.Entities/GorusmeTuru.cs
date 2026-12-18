namespace Danismanlik.Entities;

public abstract class GorusmeTuru
{
    public abstract string Ad { get; }

    // Görüşmenin kaç dakika süreceği türe göre değişir.
    public abstract int SureDakika { get; }

    public abstract string Aciklama();
}

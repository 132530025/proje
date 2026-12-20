using Danismanlik.Entities;

namespace Danismanlik.DAL;

// Randevuların nerede saklandığını servis bilmez.
// Şimdilik bellekte, ilerde MySQL'de saklanacak.
public interface IRandevuDeposu
{
    void Ekle(Randevu randevu);
    Randevu[] Listele();
}

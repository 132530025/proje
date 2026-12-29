using Danismanlik.Entities;

namespace Danismanlik.DAL;

// Randevuların nerede saklandığını servis bilmez.
// MySqlRandevuDeposu veritabanında, BellekRandevuDeposu bellekte saklar.
public interface IRandevuDeposu
{
    void Ekle(Randevu randevu);
    Randevu[] Listele();
    void DurumGuncelle(Randevu randevu);
}

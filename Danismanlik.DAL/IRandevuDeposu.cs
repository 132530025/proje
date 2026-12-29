using Danismanlik.Entities;

namespace Danismanlik.DAL;

// Randevuların nerede saklandığını servis bilmez.
// MySqlRandevuDeposu veritabanında, BellekRandevuDeposu bellekte saklar.
public interface IRandevuDeposu
{
    // Saat o sırada başkası tarafından alındıysa false döner.
    bool Ekle(Randevu randevu);
    Randevu[] Listele();
    void DurumGuncelle(Randevu randevu);
}

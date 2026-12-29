using Danismanlik.Entities;

namespace Danismanlik.DAL;

// Servis metotları randevulara bu arayüz üzerinden ulaşır.
// MySqlRandevuDeposu veritabanında, BellekRandevuDeposu bellekte saklar.
public interface IRandevuDeposu
{
    // Saat o sırada başkası tarafından alındıysa false döner.
    bool Ekle(Randevu randevu);
    Randevu[] Listele();
    void DurumGuncelle(Randevu randevu);
}

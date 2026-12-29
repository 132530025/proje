# Sınıf diyagramı

```mermaid
classDiagram
    class Danisman {
        +int Id
        +string AdSoyad
        +bool Aktif
        +PasifeAl() bool
    }

    class Randevu {
        +int Id
        +string OgrenciNo
        +DateTime Baslangic
        +DateTime Bitis
        +string Konu
        +string Durum
        +string GorusmeNotu
        +Onayla() bool
        +Tamamla(not string) bool
        +IptalEt() bool
        +SaatiKesisiyor(diger Randevu) bool
    }

    class GorusmeTuru {
        <<abstract>>
        +string Ad
        +int SureDakika
        +Aciklama() string
    }

    class YuzYuzeGorusme
    class OnlineGorusme

    class IRandevuDeposu {
        <<interface>>
        +Ekle(randevu Randevu)
        +Listele() Randevu[]
        +DurumGuncelle(randevu Randevu)
    }

    class BellekRandevuDeposu
    class MySqlRandevuDeposu
    class DanismanDeposu
    class Veritabani {
        <<static>>
        +BaglantiAc() MySqlConnection
        +HataAciklamasi(hata Exception) string
    }
    class BaglantiAyari
    class RandevuServisi

    GorusmeTuru <|-- YuzYuzeGorusme
    GorusmeTuru <|-- OnlineGorusme
    Danisman "1" -- "0..*" Randevu : randevuları
    Randevu --> "1" GorusmeTuru : türü
    IRandevuDeposu <|.. BellekRandevuDeposu
    IRandevuDeposu <|.. MySqlRandevuDeposu
    MySqlRandevuDeposu ..> Veritabani
    DanismanDeposu ..> Veritabani
    Veritabani ..> BaglantiAyari
    RandevuServisi --> IRandevuDeposu
    RandevuServisi --> DanismanDeposu
```

## Açıklama

- **Danisman - Randevu:** Bir danışmanın hiç randevusu olmayabilir ya da çok randevusu olabilir (0..*). Her randevu tek bir danışmana aittir.
- **Randevu - GorusmeTuru:** Her randevunun bir görüşme türü vardır. Bitiş saati türün süresinden hesaplanır.
- **Kalıtım:** YuzYuzeGorusme ve OnlineGorusme, GorusmeTuru'dan türüyor ve süreyle açıklamayı override ediyor.
- **Arayüz:** RandevuServisi randevuların nerede saklandığını bilmiyor, sadece IRandevuDeposu'nu kullanıyor. İlk haftalarda BellekRandevuDeposu vardı, veritabanına geçince yerine MySqlRandevuDeposu geldi. İkisi aynı arayüzü uyguladığı için iş kurallarını yeniden yazmam gerekmedi.
- **Veritabani:** İki depo da bağlantıyı buradan alıyor. Bağlantı bilgileri ayarlar.json dosyasından okunuyor.

## Katmanlar

| Proje | Sınıflar |
|---|---|
| Danismanlik.UI | RandevuFormu, DanismanFormu |
| Danismanlik.BLL | RandevuServisi |
| Danismanlik.DAL | IRandevuDeposu, MySqlRandevuDeposu, BellekRandevuDeposu, DanismanDeposu, Veritabani, BaglantiAyari |
| Danismanlik.Entities | Danisman, Randevu, GorusmeTuru, YuzYuzeGorusme, OnlineGorusme |

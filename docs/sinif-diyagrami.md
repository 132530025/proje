# Sınıf diyagramı

```mermaid
classDiagram
    class Kullanici {
        <<abstract>>
        +int Id
        +string AdSoyad
        -string _sifreOzeti
        +SifreDogruMu(sifre string) bool
        +Tanitim()* string
        +RandevusuMu(randevu Randevu)* bool
    }
    class Ogrenci {
        +string OgrenciNo
    }
    class Danisman {
        +bool Aktif
        +PasifeAl() bool
    }
    class MusaitSaat {
        +int Id
        +DateTime Baslangic
        +DateTime Bitis
        +bool Dolu
        +Kesisiyor(baslangic DateTime) bool
    }
    class Randevu {
        +int Id
        +Danisman Danisman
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
        +Aciklama()* string
    }
    class YuzYuzeGorusme
    class OnlineGorusme

    Kullanici <|-- Ogrenci
    Kullanici <|-- Danisman
    GorusmeTuru <|-- YuzYuzeGorusme
    GorusmeTuru <|-- OnlineGorusme
    Danisman "1" -- "0..*" MusaitSaat : saatleri
    Ogrenci "1" -- "0..*" Randevu : randevuları
    MusaitSaat "1" -- "0..*" Randevu : saati
    Randevu --> "1" GorusmeTuru : türü
```

## Servisler ve depolar

```mermaid
classDiagram
    class KullaniciServisi
    class RandevuServisi
    class IRandevuDeposu {
        <<interface>>
        +Ekle(randevu Randevu) bool
        +Listele() Randevu[]
        +DurumGuncelle(randevu Randevu)
    }
    class MySqlRandevuDeposu
    class BellekRandevuDeposu
    class MusaitSaatDeposu
    class OgrenciDeposu
    class DanismanDeposu
    class Veritabani {
        <<static>>
        +BaglantiAc() MySqlConnection
        +HataAciklamasi(hata Exception) string
    }

    KullaniciServisi --> OgrenciDeposu
    KullaniciServisi --> DanismanDeposu
    KullaniciServisi --> IRandevuDeposu
    RandevuServisi --> IRandevuDeposu
    RandevuServisi --> MusaitSaatDeposu
    IRandevuDeposu <|.. MySqlRandevuDeposu
    IRandevuDeposu <|.. BellekRandevuDeposu
    MySqlRandevuDeposu ..> Veritabani
    MusaitSaatDeposu ..> Veritabani
    OgrenciDeposu ..> Veritabani
    DanismanDeposu ..> Veritabani
```

## Açıklama

- **Kullanici:** Öğrenci ve danışmanın ortak yanları (ad, şifre kontrolü) burada. `RandevusuMu` metodunu ikisi farklı uygular: öğrenci kendi aldığı, danışman kendisinden alınan randevuya "benim" der. Servis, kullanıcının hangisi olduğunu bilmeden bu metodu çağırır.
- **Danisman - MusaitSaat - Randevu:** Danışman saat ekler, öğrenci bu saate randevu alır. İptal edilen randevular da saklandığı için bir saatin birden çok randevu kaydı olabilir ama iptal edilmemiş en fazla bir randevusu olur.
- **Randevu - GorusmeTuru:** Her randevunun bir görüşme türü vardır. Bitiş saati türün süresinden hesaplanır.
- **Arayüz:** Servis metotları randevulara IRandevuDeposu üzerinden ulaşıyor. Hangi deponun kullanılacağı serviste tek satırda seçiliyor. İlk haftalarda BellekRandevuDeposu vardı, veritabanına geçince yerine MySqlRandevuDeposu geldi.
- **Sifre:** Şifrenin özetini hesaplayan yardımcı sınıf. Kullanici, girişte bunu kullanır.

## Katmanlar

| Proje | Sınıflar |
|---|---|
| Danismanlik.UI | GirisFormu, KayitFormu, OgrenciFormu, DanismanFormu, DanismanListesiFormu |
| Danismanlik.BLL | KullaniciServisi, RandevuServisi, HataMesaji |
| Danismanlik.DAL | IRandevuDeposu, MySqlRandevuDeposu, BellekRandevuDeposu, MusaitSaatDeposu, OgrenciDeposu, DanismanDeposu, Veritabani, BaglantiAyari |
| Danismanlik.Entities | Kullanici, Ogrenci, Danisman, Sifre, MusaitSaat, Randevu, GorusmeTuru, YuzYuzeGorusme, OnlineGorusme |

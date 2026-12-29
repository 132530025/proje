# Veri modeli

```mermaid
erDiagram
    danisman ||--o{ musait_saat : "saat ekler"
    ogrenci ||--o{ randevu : "randevu alır"
    musait_saat ||--o{ randevu : "saati"

    danisman {
        int id PK
        varchar ad_soyad UK
        tinyint aktif
        varchar sifre_ozeti
    }
    ogrenci {
        int id PK
        varchar ogrenci_no UK
        varchar ad_soyad
        varchar sifre_ozeti
    }
    musait_saat {
        int id PK
        int danisman_id FK
        datetime baslangic
        tinyint acik
    }
    randevu {
        int id PK
        int ogrenci_id FK
        int saat_id FK
        varchar tur
        varchar konu
        varchar durum
        varchar gorusme_notu
        int aktif_saat_id UK
    }
```

- Randevunun danışmanı ve başlangıcı ayrıca yazılmaz, `musait_saat` tablosundan bulunur. Bitiş saati görüşme türünün süresinden hesaplanır.
- `aktif_saat_id` alanını MySQL hesaplar: randevu iptalse boş (NULL), değilse saatin numarasıdır. Tekrar edemediği için aynı saate iki geçerli randevu yazılamaz.
- Danışman ve saat silinmez. Danışman `aktif = 0`, saat `acik = 0` yapılır. Böylece eski randevular bozulmaz.

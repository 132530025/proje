# Proje kapsamı

## Kim kullanacak?

- **Öğrenci:** Danışmanıyla görüşmek için boş bir saat seçip randevu alır.
- **Danışman:** Uygun saatlerini girer, gelen randevuları yönetir.

Amaç, öğrencinin kapıda beklememesi ve danışmanın randevularının çakışmaması.

## Ne yapılacak?

- Öğrenci numarası, adı ve şifresiyle kayıt olur. Öğrenci ve danışman şifreyle giriş yapar.
- Danışman uygun saatlerini ekler, boş olanı kaldırır.
- Öğrenci danışmanın boş saatlerinden birini seçip randevu alır. Randevu önce "Bekliyor" durumundadır.
- Danışman randevuyu onaylar. Görüşme bittikten sonra görüşme notu yazıp randevuyu tamamlar.
- Öğrenci de danışman da randevuyu iptal edebilir. Saat yeniden boşalır.
- Herkes sadece kendi randevularını görür. Öğrenci listeyi duruma göre, danışman duruma, öğrenci numarasına ve güne göre filtreler.
- Yeni danışman eklenebilir, ayrılan danışman pasife alınır.

## İşlem ne zaman biter?

Randevu "Tamamlandı" ya da "İptal" durumuna geçince o randevuyla ilgili işlem biter.

## Ekranlar

- **Giriş ekranı:** Öğrenci ya da danışman girişi.
- **Kayıt ekranı:** Yeni öğrenci kaydı.
- **Öğrenci ekranı:** Boş saat seçip randevu alma, kendi randevuları, iptal.
- **Danışman ekranı:** Uygun saatler, randevu listesi, onaylama, tamamlama ve iptal.
- **Danışmanlar ekranı:** Danışman ekleme ve pasife alma.

## İş kuralları

1. **Saat çakışması:** Danışmanın saatleri birbiriyle kesişemez. Her saat 20 dakikadır.
   - Örnek: 10:00 saati varken 10:10 eklenmek istenirse reddedilir. 10:20 kabul edilir.
2. **Bir saate bir randevu:** Dolu saat başka öğrenciye verilmez. Randevu iptal edilince saat yeniden boşalır.
   - Örnek: İki öğrenci aynı saati aynı anda almaya çalışırsa sadece biri alır.
3. **Durum sırası:** Bekliyor → Onaylandı → Tamamlandı. Bekleyen randevu tamamlanamaz, not boşken tamamlanamaz, tamamlanan randevu iptal edilemez.
   - Örnek: Onaylanmamış randevuda "Tamamla"ya basılırsa randevu "Bekliyor" olarak kalır.
4. **Öğrencinin çakışması:** Öğrenci aynı saatte iki ayrı danışmandan randevu alamaz.
5. **Geçmiş tarih:** Geçmiş bir saat eklenemez, geçmiş bir saate randevu alınamaz.
6. **Dolu saat kaldırılamaz:** Önce o saatteki randevu iptal edilir.
7. **Pasif danışman:** Giriş yapamaz, saatleri öğrenciye görünmez. Bitmemiş randevusu olan danışman pasife alınamaz.

## Görüşme türleri

| Tür | Süre |
|---|---|
| Yüz yüze | 20 dakika |
| Online | 15 dakika |

Randevunun bitiş saati seçilen türün süresine göre hesaplanır. Bu yüzden görüşme türü soyut sınıf, iki tür bu sınıftan türüyor.

## Veriler

Öğrenciler, danışmanlar, saatler ve randevular MySQL veritabanında tutulur, program kapanınca silinmez. Şifrelerin kendisi değil özeti (hash) saklanır.

## Kapsam dışı

- Şifre değiştirme ve şifremi unuttum
- E-posta ya da bildirim gönderme

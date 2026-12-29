# Proje kapsamı

## Kim kullanacak?

Danışmanlık randevularını takip eden görevli (bölüm sekreteri ya da danışman hocanın kendisi).

## Ne yapılacak?

- Öğrenci için danışmanından randevu oluşturulur.
- Randevu önce "Bekliyor" durumundadır. Görevli randevuyu onaylar.
- Görüşme bittikten sonra görüşme notu yazılır ve randevu tamamlanır.
- Gerekirse randevu iptal edilir.
- Randevular danışmana, duruma ve öğrenci numarasına göre listelenir.
- Yeni danışman eklenebilir, ayrılan danışman pasife alınır.

## İşlem ne zaman biter?

Randevu "Tamamlandı" ya da "İptal" durumuna geçince o randevuyla ilgili işlem biter.

## Ekranlar

- **Randevu ekranı:** Randevu oluşturma, liste, filtre, onaylama, tamamlama ve iptal.
- **Danışmanlar ekranı:** Danışman ekleme ve pasife alma.

## İş kuralları

1. **Çakışma:** Aynı danışmana saatleri kesişen iki randevu verilemez. İptal edilen randevular sayılmaz.
   - Örnek: Dr. Ayşe Yılmaz'ın 10:00 yüz yüze randevusu var (20 dk, 10:20'de biter). 10:10 online randevu verilmek istenirse reddedilir. 10:20 randevusu kabul edilir.
2. **Durum sırası:** Bekliyor → Onaylandı → Tamamlandı. Bekleyen randevu tamamlanamaz, not boşken tamamlanamaz, tamamlanan randevu iptal edilemez.
   - Örnek: Onaylanmamış randevuda "Tamamla"ya basılırsa randevu "Bekliyor" olarak kalır.
3. **Geçmiş tarih:** Geçmiş bir saate randevu verilemez.
4. **Pasif danışman:** Pasife alınan danışmana yeni randevu verilemez.

## Görüşme türleri

| Tür | Süre |
|---|---|
| Yüz yüze | 20 dakika |
| Online | 15 dakika |

Randevunun bitiş saati seçilen türün süresine göre hesaplanır. Bu yüzden görüşme türünü soyut sınıf yaptım, iki tür bu sınıftan türüyor.

## Veriler

Danışmanlar ve randevular MySQL veritabanında tutulur, program kapanınca silinmez.

## Kapsam dışı

- Kullanıcı girişi yok.
- Öğrenciler kendileri randevu almıyor, randevuyu görevli giriyor.

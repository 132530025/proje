# Akademik Danışmanlık Randevuları

Nesne Yönelimli Programlama (IYZ2209) dönem projesi, G10.

Öğrenci: Recep Berkay Ünsal (bireysel)

Proje panosu: https://github.com/users/132530025/projects/2

## Amaç

Öğrencilerin danışman hocalarıyla görüşmek için aldığı randevuları kaydeden bir Windows Forms uygulaması. Görevli randevuyu oluşturur, onaylar, görüşmeden sonra not yazıp tamamlar ya da iptal eder.

## Kullanılan teknolojiler

- C#, .NET 8
- Windows Forms
- MySQL 8 (MySqlConnector paketi)

## Projeler

- Danismanlik.UI: Formlar
- Danismanlik.BLL: İş kuralları
- Danismanlik.DAL: Veritabanı işlemleri
- Danismanlik.Entities: Ortak sınıflar
- database: Tablo ve örnek veri betikleri
- docs: Kapsam, sınıf diyagramı ve proje raporu

## Kurulum

Gerekenler: Windows, .NET 8 SDK (ya da Visual Studio 2022) ve bir MySQL 8 veritabanı. Bölüm sunucusu kullanılacaksa önce VPN'e bağlanılır.

1. Depoyu indir:

   ```
   git clone https://github.com/132530025/proje.git
   ```

2. phpMyAdmin'de kendi veritabanını seç. Sırayla `database/01_tablolar.sql` ve `database/02_ornek_veri.sql` dosyalarını çalıştır.
3. `Danismanlik.UI/ayarlar.ornek.json` dosyasını aynı klasöre `ayarlar.json` adıyla kopyala. Sunucu, port, veritabanı, kullanıcı ve şifre alanlarını doldur. Bu dosya `.gitignore` içinde olduğu için GitHub'a gitmez.
4. `Danismanlik.sln` dosyasını Visual Studio ile aç, `Danismanlik.UI` projesini başlangıç projesi yap ve çalıştır. Komut satırından çalıştırmak için:

   ```
   dotnet run --project Danismanlik.UI
   ```

## Kullanım

1. Danışmanı, öğrenci numarasını, görüşme türünü, tarihi, saati ve konuyu girip randevuyu oluştur. Randevu "Bekliyor" olarak listeye gelir.
2. Listeden randevuyu seçip onayla.
3. Görüşmeden sonra randevuyu seç, görüşme notunu yaz ve tamamla. Gerekirse randevu tamamlanmadan iptal edilebilir.
4. Liste danışmana, duruma ve öğrenci numarasına göre filtrelenir.
5. Danışmanlar ekranından yeni danışman eklenir ya da ayrılan danışman pasife alınır.

Bir işlem kurala uymuyorsa ya da veritabanına ulaşılamıyorsa sebebi ekranda yazar.

## Bilinen eksikler

- Kullanıcı girişi yok, uygulamayı tek görevlinin kullandığı varsayıldı.
- Çakışma kontrolü kayıttan hemen önce uygulamada yapılıyor. İki bilgisayardan tam aynı anda kayıt yapılırsa çakışma kaçabilir.
- Öğrenci numarasının biçimi kontrol edilmiyor, sadece boş olamaz.
- Pasife alınan danışman ekrandan tekrar aktif yapılamıyor.

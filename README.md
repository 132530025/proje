# Akademik Danışmanlık Randevuları

Nesne Yönelimli Programlama (IYZ2209) dönem projesi, G10.

Öğrenci: Recep Berkay Ünsal (bireysel)

Proje panosu: https://github.com/users/132530025/projects/2

## Amaç

Öğrencilerin danışman hocalarıyla görüşmek için kapıda beklemeden randevu aldığı bir Windows Forms uygulaması. Danışman uygun saatlerini girer, öğrenci boş saatlerden birini seçip randevu alır, danışman randevuyu onaylar.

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
- docs: Kapsam, sınıf diyagramı, veri modeli ve proje raporu

## Kurulum

Gerekenler: Windows, .NET 8 SDK (ya da Visual Studio 2022) ve bir MySQL 8 veritabanı. Bölüm sunucusu kullanılacaksa önce VPN'e bağlanılır.

1. Depoyu indir:

   ```
   git clone https://github.com/132530025/proje.git
   ```

2. phpMyAdmin'de kendi boş veritabanını seç. Sırayla `database/01_tablolar.sql` ve `database/02_ornek_veri.sql` dosyalarını çalıştır.
3. `Danismanlik.UI/ayarlar.ornek.json` dosyasını aynı klasöre `ayarlar.json` adıyla kopyala. Sunucu, port, veritabanı, kullanıcı ve şifre alanlarını doldur. Bu dosya `.gitignore` içinde olduğu için GitHub'a gitmez.
4. `Danismanlik.sln` dosyasını Visual Studio ile aç, `Danismanlik.UI` projesini başlangıç projesi yap ve çalıştır. Komut satırından çalıştırmak için:

   ```
   dotnet run --project Danismanlik.UI
   ```

## Örnek hesaplar

Örnek veri betiği aşağıdaki uydurma hesapları ekler. Hepsinin şifresi `ornek123`.

| Rol | Giriş |
|---|---|
| Danışman | Dr. Ayşe Yılmaz |
| Danışman | Doç. Dr. Mehmet Kaya |
| Öğrenci | 100000001 (Selin Aksoy) |
| Öğrenci | 100000002 (Kerem Tunç) |
| Öğrenci | 100000003 (Derya Koçak) |

Dr. Zeynep Demir pasif danışman örneğidir, giriş listesinde görünmez.

## Kullanım

1. Danışman adını seçip şifresiyle girer. Tarih ve saat seçip uygun saatlerini ekler.
2. Öğrenci numarası ve şifresiyle girer. İlk kez kullanıyorsa "Kayıt Ol" ile kayıt olur.
3. Öğrenci danışmanı, boş saatlerden birini ve görüşme türünü seçer, konuyu yazıp randevu alır. Randevu "Bekliyor" olarak listesine gelir.
4. Danışman gelen randevuyu seçip onaylar. Görüşmeden sonra not yazıp tamamlar.
5. Randevu tamamlanmadan önce öğrenci de danışman da iptal edebilir. Saat yeniden boşalır.
6. Danışman, "Danışmanlar" penceresinden yeni danışman ekler ya da ayrılan danışmanı pasife alır.

Bir işlem kurala uymuyorsa ya da veritabanına ulaşılamıyorsa sebebi ekranda yazar.

## Bilinen eksikler

- Şifre değiştirme ve "şifremi unuttum" yok.
- Çok kez yanlış şifre girilince hesap kilitlenmiyor.
- Başka bir bilgisayarda yapılan değişiklik "Yenile" düğmesine basınca görünür.
- Öğrenci ve danışman aynı randevuyu tam aynı anda değiştirirse son yapılan işlem kalır.
- Onaylı randevu, görüşme saati gelmeden de tamamlanabiliyor.
- Pasife alınan danışman ekrandan tekrar aktif yapılamıyor.

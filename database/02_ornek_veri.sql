-- Örnek kayıtlar. 01_tablolar.sql dosyasından sonra çalıştır.
-- İsimler ve öğrenci numaraları uydurmadır.
-- IGNORE: Aynı kayıt zaten varsa atlanır, betik tekrar çalıştırılabilir.

INSERT IGNORE INTO danisman (id, ad_soyad, aktif) VALUES
    (1, 'Dr. Ayşe Yılmaz', 1),
    (2, 'Doç. Dr. Mehmet Kaya', 1),
    (3, 'Dr. Zeynep Demir', 0);

INSERT IGNORE INTO randevu (id, danisman_id, ogrenci_no, tur, baslangic, konu, durum, gorusme_notu) VALUES
    (1, 1, '100000001', 'YuzYuze', '2026-12-21 10:00:00', 'Ders seçimi', 'Tamamlandı', 'Seçmeli dersler konuşuldu.'),
    (2, 1, '100000002', 'Online', '2027-01-18 11:00:00', 'Staj başvurusu', 'Onaylandı', ''),
    (3, 2, '100000003', 'YuzYuze', '2027-01-19 14:00:00', 'Bitirme projesi', 'Bekliyor', '');

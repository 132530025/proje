-- Örnek kayıtlar. 01_tablolar.sql dosyasından sonra çalıştır.
-- İsimler ve öğrenci numaraları uydurmadır. Örnek hesapların şifresi: ornek123
-- IGNORE: Aynı kayıt zaten varsa atlanır, betik tekrar çalıştırılabilir.

INSERT IGNORE INTO danisman (id, ad_soyad, aktif, sifre_ozeti) VALUES
    (1, 'Dr. Ayşe Yılmaz', 1, 'yWlLAh/gBSW/bBxgvoXUfA==:kgRAhfmlCM3WD9lyLlITCoe6s2U8FKIsEvBuxqdqcGQ='),
    (2, 'Doç. Dr. Mehmet Kaya', 1, 'v6FKR51wu971GDil6VlVeQ==:8STlM2kOZBM0RAJIVIfRU9kF22XztOT/On3j8nDtVpM='),
    (3, 'Dr. Zeynep Demir', 0, 'xg46Xl1kmAAxfacAO64KBA==:mLaUJbUH/E6S1psjsF6SnVvDZ6w5qoW9d8HDzNwoqdg=');

INSERT IGNORE INTO ogrenci (id, ogrenci_no, ad_soyad, sifre_ozeti) VALUES
    (1, '100000001', 'Selin Aksoy', 'yCei8EBmUzIcG9C98pwFVA==:QbXP/4ncytFvvxahRL5awhzY9zYG74q6GcEP9CpslOQ='),
    (2, '100000002', 'Kerem Tunç', 'GpqzLoXQMjO1oVE7vJxtLA==:/K3zhLYG3KG2Zh3q8zpgGgKksVENxD7Ku4+OWZUe020='),
    (3, '100000003', 'Derya Koçak', 'AyISf+MVYf1yzE0rZhN9oQ==:mWy/YrNdbCerARzR5NYJlfiNLNaAsFa/3Ohf+3bu22A=');

INSERT IGNORE INTO musait_saat (id, danisman_id, baslangic) VALUES
    (1, 1, '2026-12-21 10:00:00'),
    (2, 1, '2027-01-18 10:00:00'),
    (3, 1, '2027-01-18 10:20:00'),
    (4, 1, '2027-01-18 10:40:00'),
    (5, 2, '2027-01-19 14:00:00'),
    (6, 2, '2027-01-19 14:20:00');

INSERT IGNORE INTO randevu (id, ogrenci_id, saat_id, tur, konu, durum, gorusme_notu) VALUES
    (1, 1, 1, 'YuzYuze', 'Ders seçimi', 'Tamamlandı', 'Seçmeli dersler konuşuldu.'),
    (2, 2, 2, 'Online', 'Staj başvurusu', 'Onaylandı', ''),
    (3, 3, 5, 'YuzYuze', 'Bitirme projesi', 'Bekliyor', '');

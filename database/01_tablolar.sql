-- Akademik Danışmanlık Randevuları: tablolar
-- Önce kendi veritabanını seç, sonra bu dosyayı çalıştır.
-- Tablolar zaten varsa bir şey değişmez.

-- Şifrelerin kendisi değil özeti (hash) saklanır.
CREATE TABLE IF NOT EXISTS danisman (
    id INT NOT NULL AUTO_INCREMENT,
    ad_soyad VARCHAR(100) NOT NULL,
    aktif TINYINT(1) NOT NULL DEFAULT 1,
    sifre_ozeti VARCHAR(100) NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT uq_danisman_ad UNIQUE (ad_soyad)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_turkish_ci;

CREATE TABLE IF NOT EXISTS ogrenci (
    id INT NOT NULL AUTO_INCREMENT,
    ogrenci_no VARCHAR(20) NOT NULL,
    ad_soyad VARCHAR(100) NOT NULL,
    sifre_ozeti VARCHAR(100) NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT uq_ogrenci_no UNIQUE (ogrenci_no)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_turkish_ci;

-- Danışmanın görüşmeye ayırdığı saatler. Kaldırılan saat silinmez, acik = 0 olur.
CREATE TABLE IF NOT EXISTS musait_saat (
    id INT NOT NULL AUTO_INCREMENT,
    danisman_id INT NOT NULL,
    baslangic DATETIME NOT NULL,
    acik TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT fk_saat_danisman FOREIGN KEY (danisman_id) REFERENCES danisman (id)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_turkish_ci;

-- Her randevu bir öğrenciye ve bir saate aittir. Danışman, saat üzerinden bulunur.
-- aktif_saat_id: Randevu iptalse NULL, değilse saat_id olur. UNIQUE olduğu için
-- iki öğrenci aynı anda denese bile bir saate iki geçerli randevu yazılamaz.
CREATE TABLE IF NOT EXISTS randevu (
    id INT NOT NULL AUTO_INCREMENT,
    ogrenci_id INT NOT NULL,
    saat_id INT NOT NULL,
    tur VARCHAR(20) NOT NULL,
    konu VARCHAR(200) NOT NULL,
    durum VARCHAR(20) NOT NULL DEFAULT 'Bekliyor',
    gorusme_notu VARCHAR(500) NOT NULL DEFAULT '',
    aktif_saat_id INT GENERATED ALWAYS AS (IF(durum = 'İptal', NULL, saat_id)) VIRTUAL,
    PRIMARY KEY (id),
    CONSTRAINT uq_randevu_aktif_saat UNIQUE (aktif_saat_id),
    CONSTRAINT fk_randevu_ogrenci FOREIGN KEY (ogrenci_id) REFERENCES ogrenci (id),
    CONSTRAINT fk_randevu_saat FOREIGN KEY (saat_id) REFERENCES musait_saat (id)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_turkish_ci;

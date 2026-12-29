-- Akademik Danışmanlık Randevuları: tablolar
-- Önce kendi veritabanını seç, sonra bu dosyayı çalıştır.
-- Tablolar zaten varsa bir şey değişmez.

CREATE TABLE IF NOT EXISTS danisman (
    id INT NOT NULL AUTO_INCREMENT,
    ad_soyad VARCHAR(100) NOT NULL,
    aktif TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT uq_danisman_ad UNIQUE (ad_soyad)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_turkish_ci;

-- Her randevu bir danışmana aittir (danisman_id).
CREATE TABLE IF NOT EXISTS randevu (
    id INT NOT NULL AUTO_INCREMENT,
    danisman_id INT NOT NULL,
    ogrenci_no VARCHAR(20) NOT NULL,
    tur VARCHAR(20) NOT NULL,
    baslangic DATETIME NOT NULL,
    konu VARCHAR(200) NOT NULL,
    durum VARCHAR(20) NOT NULL DEFAULT 'Bekliyor',
    gorusme_notu VARCHAR(500) NOT NULL DEFAULT '',
    PRIMARY KEY (id),
    CONSTRAINT fk_randevu_danisman FOREIGN KEY (danisman_id) REFERENCES danisman (id)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_turkish_ci;

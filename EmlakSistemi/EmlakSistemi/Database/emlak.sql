-- Əmlak sistemi bazasının strukturu (SQLite)
-- Proqram ilk açılanda bu cədvəli özü yaradır (Baza.cs -> Yarat()).
-- Bu fayl yalnız məlumat üçündür, əl ilə icra etmək lazım deyil.

CREATE TABLE IF NOT EXISTS Emlaklar (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Basliq TEXT NOT NULL,   -- Elanın başlığı
    Unvan TEXT,             -- Ünvan
    Seher TEXT,             -- Şəhər
    Tip TEXT,               -- Mənzil / Həyət evi / Villa / Ofis / Torpaq
    OtaqSayi INTEGER,       -- Otaq sayı
    Sahe REAL,              -- Sahə (m²)
    Qiymet REAL,            -- Qiymət (AZN)
    Status TEXT,            -- Satışda / Rezerv / Satılıb
    SaticiAd TEXT,          -- Satıcının adı
    SaticiTel TEXT,         -- Satıcının telefonu
    AliciAd TEXT,           -- Alıcının adı
    AliciTel TEXT,          -- Alıcının telefonu
    Tesvir TEXT,            -- Əlavə məlumat
    Sekil TEXT,             -- Şəkil faylının adı (Images qovluğunda)
    Tarix TEXT              -- Elanın tarixi
);

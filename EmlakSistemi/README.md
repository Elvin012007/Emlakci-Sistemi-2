# Əmlak Mərkəzi — Ev alqı-satqısı sistemi (C# Windows Forms)

## Necə açmaq olar
1. `EmlakSistemi.sln` faylını **Visual Studio 2022** ilə açın.
   (Visual Studio Installer-də ".NET desktop development" bölməsi quraşdırılmış olmalıdır.)
2. Yuxarıda **Start** (F5) düyməsinə basın.
   İlk dəfə Visual Studio `Microsoft.Data.Sqlite` paketini avtomatik yükləyəcək (internet lazımdır).

## Verilənlər bazası
- Baza **SQLite**-dır, ayrıca server quraşdırmaq lazım deyil.
- Proqram ilk açılanda `emlak.db` faylını exe-nin yanında (`bin\Debug\net8.0-windows\`) özü yaradır
  və 6 nümunə elan əlavə edir.
- Cədvəlin strukturu: `EmlakSistemi\Database\emlak.sql`.
- Bazanı sıfırlamaq üçün `emlak.db` faylını silin, proqram yenidən yaradacaq.
- Bazaya bağlantı `Baza.cs` faylındadır (`SqliteConnection`, `SqliteCommand` — `SqlConnection`/`SqlCommand` ilə eyni üslub).

## Şəkillər
- Şəkillər `Images` qovluğunda saxlanılır, bazada yalnız faylın adı yazılır (məs. `ev1.png`).
- Yeni elanda "Şəkil seç..." ilə seçilən şəkil avtomatik `Images` qovluğuna köçürülür.
- Heç bir sabit disk yolu (`C:\...`) istifadə olunmur.

## Yoxlamalar (validasiya)
- Telefon: yalnız `+994 (XX) XXX-XX-XX` formatı, hərf yazmaq olmur. Operator kodları: 10, 50, 51, 55, 60, 70, 77, 99, 12.
- Ad, soyad: yalnız hərf, boşluq və defis, ən çox 50 simvol.
- Qiymət ən azı 1 000 AZN, sahə ən azı 10 m², mənfi ədəd yazmaq olmur.
- Başlıq ən azı 5 simvol, ünvan mütləqdir, təsvir ən çox 1000 simvol (sayğac var).
- Status "Satışda" olanda alıcı xanaları bağlıdır; "Rezerv" və "Satılıb" olanda alıcının adı və telefonu mütləqdir.
- Satıcı və alıcının nömrəsi eyni ola bilməz. Torpaq üçün otaq sayı bağlanır.
- Şəkil 5 MB-dan böyük ola bilməz və həqiqətən şəkil faylı olmalıdır.

## Fayllar
| Fayl | Nə edir |
|---|---|
| `Form1.cs` | Əsas pəncərə: elan kartları, axtarış/filtr, statistika, menyu (çap, rəng, əlaqə, çıxış), saat (timer1) |
| `Form2.cs` | Elan əlavə et / redaktə et / sil, satıcı və alıcı məlumatları, şəkil seçimi |
| `Baza.cs` | Baza yolu, cədvəlin yaradılması, nümunə məlumatlar |
| `Program.cs` | Proqramın başlanğıcı |

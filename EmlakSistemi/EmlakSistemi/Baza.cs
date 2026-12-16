using Microsoft.Data.Sqlite;

namespace EmlakSistemi
{
    // Verilənlər bazası ilə bağlı sadə köməkçi sinif
    internal class Baza
    {
        // emlak.db faylı proqramın (exe) yanında yaranır
        public static string Yol = "Data Source=" + Path.Combine(Application.StartupPath, "emlak.db");

        // Şəkillər qovluğu (proqramın yanında Images qovluğu)
        public static string SekilQovlugu = Path.Combine(Application.StartupPath, "Images");

        // Cədvəl yoxdursa yaradılır, boşdursa nümunə elanlar əlavə olunur
        public static void Yarat()
        {
            if (!Directory.Exists(SekilQovlugu))
            {
                Directory.CreateDirectory(SekilQovlugu);
            }

            using (SqliteConnection con = new SqliteConnection(Yol))
            {
                con.Open();
                SqliteCommand cmd = new SqliteCommand(@"CREATE TABLE IF NOT EXISTS Emlaklar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Basliq TEXT NOT NULL,
                    Unvan TEXT,
                    Seher TEXT,
                    Tip TEXT,
                    OtaqSayi INTEGER,
                    Sahe REAL,
                    Qiymet REAL,
                    Status TEXT,
                    SaticiAd TEXT,
                    SaticiTel TEXT,
                    AliciAd TEXT,
                    AliciTel TEXT,
                    Tesvir TEXT,
                    Sekil TEXT,
                    Tarix TEXT)", con);
                cmd.ExecuteNonQuery();

                cmd = new SqliteCommand("SELECT COUNT(*) FROM Emlaklar", con);
                long say = (long)cmd.ExecuteScalar();
                if (say == 0)
                {
                    NumuneElave(con, "Nərimanovda 3 otaqlı təmirli mənzil", "Təbriz küç. 45", "Bakı", "Mənzil", 3, 98, 185000, "Satışda", "Elvin Məmmədov", "+994 (50) 123-45-67", "", "", "Metroya 5 dəqiqə, kupçalı, əla təmir.", "ev2.png");
                    NumuneElave(con, "Mərdəkanda 2 mərtəbəli həyət evi", "Mərdəkan qəs., S.Yesenin küç. 12", "Bakı", "Həyət evi", 5, 220, 320000, "Satışda", "Aynur Quliyeva", "+994 (55) 222-33-44", "", "", "6 sot həyət, meyvə bağı, qaraj.", "ev1.png");
                    NumuneElave(con, "Novxanıda hovuzlu villa", "Novxanı, dəniz kənarı", "Bakı", "Villa", 6, 410, 750000, "Rezerv", "Rauf Həsənov", "+994 (70) 555-66-77", "Kamran Əliyev", "+994 (51) 777-88-99", "Hovuz, sauna, dənizə 200 metr.", "ev3.png");
                    NumuneElave(con, "28 Mayda ofis sahəsi", "28 May küç. 7", "Bakı", "Ofis", 4, 140, 260000, "Satılıb", "Günay Abbasova", "+994 (50) 999-00-11", "Orxan Kərimov", "+994 (55) 444-55-66", "Biznes mərkəzində, mərkəzi lokasiya.", "ev4.png");
                    NumuneElave(con, "Gəncədə həyət evi", "Kəpəz rayonu, Atatürk pr. 90", "Gəncə", "Həyət evi", 4, 160, 120000, "Satışda", "Vüsal Nəbiyev", "+994 (77) 321-65-98", "", "", "Qaz, su, işıq var. Sənədləri qaydasındadır.", "ev5.png");
                    NumuneElave(con, "Sumqayıtda yeni tikili", "12-ci mikrorayon", "Sumqayıt", "Mənzil", 2, 72, 89000, "Satılıb", "Leyla Rzayeva", "+994 (50) 678-12-34", "Murad Səfərov", "+994 (70) 111-22-33", "Yeni tikili, çıxarış var.", "ev6.png");
                }
            }
        }

        static void NumuneElave(SqliteConnection con, string basliq, string unvan, string seher, string tip, int otaq, double sahe, double qiymet, string status, string saticiAd, string saticiTel, string aliciAd, string aliciTel, string tesvir, string sekil)
        {
            SqliteCommand cmd = new SqliteCommand(@"INSERT INTO Emlaklar (Basliq, Unvan, Seher, Tip, OtaqSayi, Sahe, Qiymet, Status, SaticiAd, SaticiTel, AliciAd, AliciTel, Tesvir, Sekil, Tarix)
                VALUES (@basliq, @unvan, @seher, @tip, @otaq, @sahe, @qiymet, @status, @saticiAd, @saticiTel, @aliciAd, @aliciTel, @tesvir, @sekil, @tarix)", con);
            cmd.Parameters.AddWithValue("@basliq", basliq);
            cmd.Parameters.AddWithValue("@unvan", unvan);
            cmd.Parameters.AddWithValue("@seher", seher);
            cmd.Parameters.AddWithValue("@tip", tip);
            cmd.Parameters.AddWithValue("@otaq", otaq);
            cmd.Parameters.AddWithValue("@sahe", sahe);
            cmd.Parameters.AddWithValue("@qiymet", qiymet);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@saticiAd", saticiAd);
            cmd.Parameters.AddWithValue("@saticiTel", saticiTel);
            cmd.Parameters.AddWithValue("@aliciAd", aliciAd);
            cmd.Parameters.AddWithValue("@aliciTel", aliciTel);
            cmd.Parameters.AddWithValue("@tesvir", tesvir);
            cmd.Parameters.AddWithValue("@sekil", sekil);
            cmd.Parameters.AddWithValue("@tarix", DateTime.Now.ToString("dd.MM.yyyy"));
            cmd.ExecuteNonQuery();
        }
    }
}

using Microsoft.Data.Sqlite;
using System.Drawing.Drawing2D;

namespace EmlakSistemi
{
    public partial class Form2 : Form
    {
        // id = 0 olanda yeni elan, 0-dan böyük olanda mövcud elan redaktə olunur
        public Form2(int id)
        {
            InitializeComponent();
            elanId = id;
        }

        int elanId = 0;
        string sekilAdi = "";

        // Azərbaycanda istifadə olunan operator kodları
        // 10, 50, 51, 55, 60, 70, 77, 99 - mobil, 12 - Bakı şəhər nömrəsi
        string[] operatorKodlari = { "10", "50", "51", "55", "60", "70", "77", "99", "12" };

        Color mavi = Color.FromArgb(37, 99, 235);
        Color qirmizi = Color.FromArgb(220, 38, 38);

        private void Form2_Load(object sender, EventArgs e)
        {
            DizayniHazirla();
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
            numericUpDown1.Minimum = 1;
            pictureBox1.ImageLocation = Path.Combine(Baza.SekilQovlugu, "noimage.png");
            toolTip1.SetToolTip(maskedTextBox1, "Operator kodları: 10, 50, 51, 55, 60, 70, 77, 99, 12");
            toolTip1.SetToolTip(maskedTextBox2, "Operator kodları: 10, 50, 51, 55, 60, 70, 77, 99, 12");

            if (elanId == 0)
            {
                label1.Text = "Yeni elan";
                label2.Text = "Əmlak haqqında məlumatları daxil edin. * olan xanalar mütləqdir";
                button3.Visible = false;
            }
            else
            {
                label1.Text = "Elanı redaktə et";
                label2.Text = "Elan № " + elanId;
                MelumatlariYukle();
            }
            AliciXanalari();
            M2QiymetiniGoster();
        }

        // Seçilmiş elanın məlumatlarını bazadan oxuyub xanalara yazır
        void MelumatlariYukle()
        {
            try
            {
                using (SqliteConnection con = new SqliteConnection(Baza.Yol))
                {
                    con.Open();
                    SqliteCommand cmd = new SqliteCommand("SELECT * FROM Emlaklar WHERE Id = @id", con);
                    cmd.Parameters.AddWithValue("@id", elanId);
                    SqliteDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        textBox1.Text = dr["Basliq"].ToString();
                        textBox2.Text = dr["Unvan"].ToString();
                        comboBox1.Text = dr["Seher"].ToString();
                        comboBox2.Text = dr["Tip"].ToString();
                        numericUpDown1.Value = Hududda(Convert.ToDecimal(dr["OtaqSayi"]), numericUpDown1);
                        numericUpDown2.Value = Hududda(Convert.ToDecimal(dr["Sahe"]), numericUpDown2);
                        numericUpDown3.Value = Hududda(Convert.ToDecimal(dr["Qiymet"]), numericUpDown3);
                        comboBox3.Text = dr["Status"].ToString();
                        textBox3.Text = dr["SaticiAd"].ToString();
                        TelefonuYaz(maskedTextBox1, dr["SaticiTel"].ToString());
                        textBox5.Text = dr["AliciAd"].ToString();
                        TelefonuYaz(maskedTextBox2, dr["AliciTel"].ToString());
                        textBox7.Text = dr["Tesvir"].ToString();
                        sekilAdi = dr["Sekil"].ToString();
                        label17.Text = "Elan tarixi: " + dr["Tarix"].ToString();

                        string yol = Path.Combine(Baza.SekilQovlugu, sekilAdi);
                        if (sekilAdi != "" && File.Exists(yol))
                        {
                            pictureBox1.ImageLocation = yol;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məlumatlar oxunmadı:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bazadakı dəyər xananın icazə verilən həddindən çıxmasın
        decimal Hududda(decimal deger, NumericUpDown n)
        {
            if (deger < n.Minimum)
            {
                return n.Minimum;
            }
            if (deger > n.Maximum)
            {
                return n.Maximum;
            }
            return deger;
        }

        // Bazadakı nömrədən yalnız rəqəmləri götürüb maskaya yazır
        void TelefonuYaz(MaskedTextBox m, string tel)
        {
            string reqemler = "";
            foreach (char c in tel)
            {
                if (char.IsDigit(c))
                {
                    reqemler += c;
                }
            }
            if (reqemler.StartsWith("994"))
            {
                reqemler = reqemler.Substring(3);
            }
            if (reqemler.StartsWith("0"))
            {
                reqemler = reqemler.Substring(1);
            }
            if (reqemler.Length == 9)
            {
                m.Text = "+994 (" + reqemler.Substring(0, 2) + ") " + reqemler.Substring(2, 3) + "-" + reqemler.Substring(5, 2) + "-" + reqemler.Substring(7, 2);
            }
        }

        // Telefon xanası boşdurmu? (heç bir rəqəm yazılmayıb)
        bool TelefonBosdur(MaskedTextBox m)
        {
            m.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            string reqemler = m.Text;
            m.TextMaskFormat = MaskFormat.IncludeLiterals;
            return reqemler == "";
        }

        // Telefon nömrəsi tam yazılıbmı və operator kodu düzgündürmü?
        bool TelefonDuzdur(MaskedTextBox m)
        {
            if (!m.MaskCompleted)
            {
                MessageBox.Show("Telefon nömrəsini tam yazın.\nNümunə: +994 (50) 123-45-67", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                m.Focus();
                return false;
            }
            string kod = m.Text.Substring(6, 2);
            if (!operatorKodlari.Contains(kod))
            {
                MessageBox.Show("Operator kodu düzgün deyil: " + kod + "\nİcazə verilən kodlar: 10, 50, 51, 55, 60, 70, 77, 99, 12", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                m.Focus();
                return false;
            }
            return true;
        }

        // Artıq boşluqları silir: "  Bakı   şəhəri " -> "Bakı şəhəri"
        string Temizle(string s)
        {
            s = s.Trim();
            while (s.Contains("  "))
            {
                s = s.Replace("  ", " ");
            }
            return s;
        }

        // Ad, soyad xanalarına yalnız hərf, boşluq və defis yazmaq olar
        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        // Rəqəm xanalarına mənfi işarəsi yazmaq olmaz
        private void numericUpDown1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '-')
            {
                e.Handled = true;
            }
        }

        // Telefon xanasına basanda kursor ilk boş yerə keçir
        private void maskedTextBox1_Click(object sender, EventArgs e)
        {
            MaskedTextBox m = (MaskedTextBox)sender;
            if (TelefonBosdur(m))
            {
                m.Select(6, 0);
            }
        }

        // Sahə və ya qiymət dəyişəndə 1 m² qiyməti hesablanır
        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            M2QiymetiniGoster();
        }

        void M2QiymetiniGoster()
        {
            if (numericUpDown2.Value > 0 && numericUpDown3.Value > 0)
            {
                label21.Text = "1 m² = " + (numericUpDown3.Value / numericUpDown2.Value).ToString("N0") + " AZN";
            }
            else
            {
                label21.Text = "";
            }
        }

        // Təsvir xanasında simvol sayğacı
        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            label20.Text = textBox7.Text.Length + " / " + textBox7.MaxLength;
        }

        // Torpaq seçiləndə otaq sayı lazım deyil
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.Text == "Torpaq")
            {
                numericUpDown1.Minimum = 0;
                numericUpDown1.Value = 0;
                numericUpDown1.Enabled = false;
            }
            else
            {
                numericUpDown1.Enabled = true;
                numericUpDown1.Minimum = 1;
            }
        }

        // Status dəyişəndə alıcı xanaları açılır / bağlanır
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            AliciXanalari();
        }

        void AliciXanalari()
        {
            if (comboBox3.Text == "Satışda")
            {
                // satışda olan əmlakın hələ alıcısı yoxdur
                textBox5.Enabled = false;
                maskedTextBox2.Enabled = false;
                label15.Text = "ALICI (satışda olanda lazım deyil)";
                label15.ForeColor = Color.FromArgb(148, 163, 184);
                label18.Text = "Ad, soyad";
                label19.Text = "Telefon";
            }
            else
            {
                textBox5.Enabled = true;
                maskedTextBox2.Enabled = true;
                label15.Text = "ALICI";
                label15.ForeColor = mavi;
                label18.Text = "Ad, soyad *";
                label19.Text = "Telefon *";
            }
        }

        // Bütün xanaları yoxlayır, səhv varsa mesaj verir
        bool Yoxla()
        {
            if (Temizle(textBox1.Text).Length < 5)
            {
                MessageBox.Show("Başlıq ən azı 5 simvol olmalıdır", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }
            if (Temizle(textBox2.Text).Length < 3)
            {
                MessageBox.Show("Ünvanı daxil edin", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }
            if (numericUpDown2.Value < 10)
            {
                MessageBox.Show("Sahə ən azı 10 m² olmalıdır", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDown2.Focus();
                return false;
            }
            if (numericUpDown3.Value < 1000)
            {
                MessageBox.Show("Qiymət ən azı 1 000 AZN olmalıdır", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDown3.Focus();
                return false;
            }
            if (Temizle(textBox3.Text).Length < 3)
            {
                MessageBox.Show("Satıcının adını və soyadını daxil edin", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }
            if (!TelefonDuzdur(maskedTextBox1))
            {
                return false;
            }

            if (comboBox3.Text != "Satışda")
            {
                if (Temizle(textBox5.Text).Length < 3)
                {
                    MessageBox.Show(comboBox3.Text + " əmlak üçün alıcının adını və soyadını daxil edin", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox5.Focus();
                    return false;
                }
                if (!TelefonDuzdur(maskedTextBox2))
                {
                    return false;
                }
                if (maskedTextBox1.Text == maskedTextBox2.Text)
                {
                    MessageBox.Show("Satıcı və alıcının telefon nömrəsi eyni ola bilməz", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    maskedTextBox2.Focus();
                    return false;
                }
            }
            return true;
        }

        //şəkil seç
        private void button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileInfo fi = new FileInfo(openFileDialog1.FileName);
                if (fi.Length > 5 * 1024 * 1024)
                {
                    MessageBox.Show("Şəklin ölçüsü 5 MB-dan çox olmamalıdır", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    // faylın həqiqətən şəkil olduğunu yoxlayırıq
                    using (Image yoxla = Image.FromFile(openFileDialog1.FileName))
                    {
                    }
                    // Şəkil Images qovluğuna köçürülür, bazada yalnız faylın adı saxlanılır
                    sekilAdi = DateTime.Now.Ticks + Path.GetExtension(openFileDialog1.FileName).ToLower();
                    File.Copy(openFileDialog1.FileName, Path.Combine(Baza.SekilQovlugu, sekilAdi));
                    pictureBox1.ImageLocation = Path.Combine(Baza.SekilQovlugu, sekilAdi);
                }
                catch (Exception)
                {
                    MessageBox.Show("Seçilən fayl şəkil deyil və ya açıla bilmir", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //şəkli sil
        private void button5_Click(object sender, EventArgs e)
        {
            sekilAdi = "";
            pictureBox1.ImageLocation = Path.Combine(Baza.SekilQovlugu, "noimage.png");
        }

        //yadda saxla
        private void button2_Click(object sender, EventArgs e)
        {
            if (!Yoxla())
            {
                return;
            }

            string aliciAd = "";
            string aliciTel = "";
            if (comboBox3.Text != "Satışda")
            {
                aliciAd = Temizle(textBox5.Text);
                aliciTel = maskedTextBox2.Text;
            }

            string sql;
            if (elanId == 0)
            {
                sql = @"INSERT INTO Emlaklar (Basliq, Unvan, Seher, Tip, OtaqSayi, Sahe, Qiymet, Status, SaticiAd, SaticiTel, AliciAd, AliciTel, Tesvir, Sekil, Tarix)
                        VALUES (@basliq, @unvan, @seher, @tip, @otaq, @sahe, @qiymet, @status, @saticiAd, @saticiTel, @aliciAd, @aliciTel, @tesvir, @sekil, @tarix)";
            }
            else
            {
                sql = @"UPDATE Emlaklar SET Basliq=@basliq, Unvan=@unvan, Seher=@seher, Tip=@tip, OtaqSayi=@otaq, Sahe=@sahe, Qiymet=@qiymet,
                        Status=@status, SaticiAd=@saticiAd, SaticiTel=@saticiTel, AliciAd=@aliciAd, AliciTel=@aliciTel, Tesvir=@tesvir, Sekil=@sekil
                        WHERE Id=@id";
            }

            try
            {
                using (SqliteConnection con = new SqliteConnection(Baza.Yol))
                {
                    con.Open();
                    SqliteCommand cmd = new SqliteCommand(sql, con);
                    cmd.Parameters.AddWithValue("@basliq", Temizle(textBox1.Text));
                    cmd.Parameters.AddWithValue("@unvan", Temizle(textBox2.Text));
                    cmd.Parameters.AddWithValue("@seher", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@tip", comboBox2.Text);
                    cmd.Parameters.AddWithValue("@otaq", (int)numericUpDown1.Value);
                    cmd.Parameters.AddWithValue("@sahe", (double)numericUpDown2.Value);
                    cmd.Parameters.AddWithValue("@qiymet", (double)numericUpDown3.Value);
                    cmd.Parameters.AddWithValue("@status", comboBox3.Text);
                    cmd.Parameters.AddWithValue("@saticiAd", Temizle(textBox3.Text));
                    cmd.Parameters.AddWithValue("@saticiTel", maskedTextBox1.Text);
                    cmd.Parameters.AddWithValue("@aliciAd", aliciAd);
                    cmd.Parameters.AddWithValue("@aliciTel", aliciTel);
                    cmd.Parameters.AddWithValue("@tesvir", textBox7.Text.Trim());
                    cmd.Parameters.AddWithValue("@sekil", sekilAdi);
                    cmd.Parameters.AddWithValue("@tarix", DateTime.Now.ToString("dd.MM.yyyy"));
                    cmd.Parameters.AddWithValue("@id", elanId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yadda saxlanılmadı:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Məlumatlar yadda saxlanıldı", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        //sil
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Bu elan silinsinmi?", "Sual", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.Yes)
            {
                try
                {
                    using (SqliteConnection con = new SqliteConnection(Baza.Yol))
                    {
                        con.Open();
                        SqliteCommand cmd = new SqliteCommand("DELETE FROM Emlaklar WHERE Id = @id", con);
                        cmd.Parameters.AddWithValue("@id", elanId);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Elan silinmədi:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                MessageBox.Show("Elan silindi", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        //bağla
        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ---------- Dizayn ----------

        GraphicsPath YuvarlaqYol(Rectangle r, int d)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddArc(r.X, r.Y, d, d, 180, 90);
            gp.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            gp.CloseFigure();
            return gp;
        }

        void Yuvarlaqlasdir(Control c, int d)
        {
            c.Region = new Region(YuvarlaqYol(new Rectangle(0, 0, c.Width, c.Height), d));
        }

        void DizayniHazirla()
        {
            Yuvarlaqlasdir(panel3, 18);
            Yuvarlaqlasdir(panel4, 18);
            Yuvarlaqlasdir(panel5, 18);
            Yuvarlaqlasdir(pictureBox1, 14);
            Yuvarlaqlasdir(button1, 10);
            Yuvarlaqlasdir(button5, 10);
            Yuvarlaqlasdir(button2, 12);
            Yuvarlaqlasdir(button3, 12);
            Yuvarlaqlasdir(button4, 12);
        }

        // Başlıq paneli: qradiyent fon
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if (panel1.Width == 0 || panel1.Height == 0)
            {
                return;
            }
            using (LinearGradientBrush br = new LinearGradientBrush(panel1.ClientRectangle, panel1.BackColor, mavi, 0F))
            {
                e.Graphics.FillRectangle(br, panel1.ClientRectangle);
            }
        }
    }
}

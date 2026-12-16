using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace EmlakSistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Rənglər (bütün formada eyni üslub üçün)
        Color mavi = Color.FromArgb(37, 99, 235);
        Color yasil = Color.FromArgb(22, 163, 74);
        Color narinci = Color.FromArgb(234, 88, 12);
        Color qirmizi = Color.FromArgb(220, 38, 38);
        Color tundYazi = Color.FromArgb(15, 23, 42);
        Color bozYazi = Color.FromArgb(100, 116, 139);

        // Hansı menyu düyməsi seçilib
        Button secilmisDuyme = null;

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Baza.Yarat();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Verilənlər bazası açılmadı:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
            DuymeSec(button1);
            DizayniHazirla();
            timer1.Start();
            label3.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");
            ElanlariYukle();
        }

        // Elanları bazadan oxuyub kartlar şəklində göstərir
        void ElanlariYukle()
        {
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.Controls.Clear();

            string sql = "SELECT * FROM Emlaklar WHERE 1=1";
            if (textBox1.Text.Trim() != "")
            {
                sql += " AND (Basliq LIKE @axtar OR Unvan LIKE @axtar OR SaticiAd LIKE @axtar OR SaticiTel LIKE @axtar OR AliciAd LIKE @axtar)";
            }
            if (comboBox1.SelectedIndex > 0)
            {
                sql += " AND Seher = @seher";
            }
            if (comboBox2.SelectedIndex > 0)
            {
                sql += " AND Tip = @tip";
            }
            if (comboBox3.SelectedIndex > 0)
            {
                sql += " AND Status = @status";
            }
            sql += " ORDER BY Id DESC";

            int tapildi = 0;
            try
            {
                using (SqliteConnection con = new SqliteConnection(Baza.Yol))
                {
                    con.Open();
                    SqliteCommand cmd = new SqliteCommand(sql, con);
                    cmd.Parameters.AddWithValue("@axtar", "%" + textBox1.Text.Trim() + "%");
                    cmd.Parameters.AddWithValue("@seher", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@tip", comboBox2.Text);
                    cmd.Parameters.AddWithValue("@status", comboBox3.Text);
                    SqliteDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        KartYarat(
                            Convert.ToInt32(dr["Id"]),
                            dr["Basliq"].ToString(),
                            dr["Unvan"].ToString(),
                            dr["Seher"].ToString(),
                            dr["Tip"].ToString(),
                            Convert.ToInt32(dr["OtaqSayi"]),
                            Convert.ToDouble(dr["Sahe"]),
                            Convert.ToDecimal(dr["Qiymet"]),
                            dr["Status"].ToString(),
                            dr["Sekil"].ToString());
                        tapildi++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bazadan oxuyarkən xəta baş verdi:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (tapildi == 0)
            {
                Label bos = new Label();
                bos.Text = "Heç bir elan tapılmadı";
                bos.Font = new Font("Segoe UI", 14F);
                bos.ForeColor = bozYazi;
                bos.AutoSize = true;
                bos.Margin = new Padding(20);
                flowLayoutPanel1.Controls.Add(bos);
            }

            flowLayoutPanel1.ResumeLayout();
            label13.Text = tapildi + " elan";
            StatistikaYukle();
        }

        // Bir elan üçün kart (panel + şəkil + yazılar) yaradır
        void KartYarat(int id, string basliq, string unvan, string seher, string tip, int otaq, double sahe, decimal qiymet, string status, string sekil)
        {
            Panel kart = new Panel();
            kart.Size = new Size(282, 384);
            kart.BackColor = Color.White;
            kart.Margin = new Padding(10);
            kart.Cursor = Cursors.Hand;
            kart.Tag = id;
            kart.Paint += Kart_Paint;

            PictureBox pb = new PictureBox();
            pb.Size = new Size(282, 180);
            pb.Location = new Point(0, 0);
            pb.SizeMode = PictureBoxSizeMode.StretchImage;
            pb.BackColor = Color.FromArgb(226, 232, 240);
            pb.ImageLocation = SekilYolu(sekil);
            pb.Tag = id;
            pb.Click += Kart_Click;

            // Statusun rəngli nişanı (şəklin üstündə, solda)
            Label lblStatus = new Label();
            lblStatus.Text = status;
            lblStatus.AutoSize = false;
            lblStatus.Size = new Size(82, 26);
            lblStatus.Location = new Point(12, 12);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.White;
            lblStatus.BackColor = StatusRengi(status);
            pb.Controls.Add(lblStatus);

            // Əmlakın tipi (şəklin üstündə, sağda)
            Label lblTip = new Label();
            lblTip.Text = tip;
            lblTip.AutoSize = false;
            lblTip.Size = new Size(86, 26);
            lblTip.Location = new Point(282 - 86 - 12, 12);
            lblTip.TextAlign = ContentAlignment.MiddleCenter;
            lblTip.Font = new Font("Segoe UI Semibold", 9F);
            lblTip.ForeColor = Color.White;
            lblTip.BackColor = Color.FromArgb(15, 23, 42);
            pb.Controls.Add(lblTip);

            Label lblQiymet = new Label();
            lblQiymet.Text = qiymet.ToString("N0") + " AZN";
            lblQiymet.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblQiymet.ForeColor = tundYazi;
            lblQiymet.Location = new Point(14, 190);
            lblQiymet.AutoSize = true;

            Label lblM2 = new Label();
            if (sahe > 0)
            {
                lblM2.Text = "1 m² = " + (qiymet / (decimal)sahe).ToString("N0") + " AZN";
            }
            lblM2.Font = new Font("Segoe UI", 9F);
            lblM2.ForeColor = mavi;
            lblM2.Location = new Point(16, 222);
            lblM2.Size = new Size(250, 18);

            Label lblBasliq = new Label();
            lblBasliq.Text = basliq;
            lblBasliq.Font = new Font("Segoe UI Semibold", 10.5F);
            lblBasliq.ForeColor = tundYazi;
            lblBasliq.Location = new Point(14, 244);
            lblBasliq.Size = new Size(254, 42);
            lblBasliq.AutoEllipsis = true;

            Label lblInfo = new Label();
            if (tip == "Torpaq")
            {
                lblInfo.Text = sahe + " m²";
            }
            else
            {
                lblInfo.Text = otaq + " otaq   •   " + sahe + " m²";
            }
            lblInfo.Font = new Font("Segoe UI", 9.5F);
            lblInfo.ForeColor = bozYazi;
            lblInfo.Location = new Point(14, 290);
            lblInfo.Size = new Size(254, 20);

            Label lblUnvan = new Label();
            lblUnvan.Text = seher + ", " + unvan;
            lblUnvan.Font = new Font("Segoe UI", 9F);
            lblUnvan.ForeColor = bozYazi;
            lblUnvan.Location = new Point(14, 311);
            lblUnvan.Size = new Size(254, 20);
            lblUnvan.AutoEllipsis = true;

            Button btnBax = new Button();
            btnBax.Text = "Ətraflı / Redaktə";
            btnBax.FlatStyle = FlatStyle.Flat;
            btnBax.FlatAppearance.BorderSize = 0;
            btnBax.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 234, 254);
            btnBax.BackColor = Color.FromArgb(239, 246, 255);
            btnBax.ForeColor = mavi;
            btnBax.Font = new Font("Segoe UI Semibold", 10F);
            btnBax.Location = new Point(14, 338);
            btnBax.Size = new Size(254, 34);
            btnBax.Cursor = Cursors.Hand;
            btnBax.Tag = id;
            btnBax.Click += Kart_Click;

            kart.Click += Kart_Click;
            lblBasliq.Tag = id;
            lblBasliq.Click += Kart_Click;
            lblQiymet.Tag = id;
            lblQiymet.Click += Kart_Click;

            kart.Controls.Add(pb);
            kart.Controls.Add(lblQiymet);
            kart.Controls.Add(lblM2);
            kart.Controls.Add(lblBasliq);
            kart.Controls.Add(lblInfo);
            kart.Controls.Add(lblUnvan);
            kart.Controls.Add(btnBax);
            Yuvarlaqlasdir(kart, 18);
            Yuvarlaqlasdir(lblStatus, 12);
            Yuvarlaqlasdir(lblTip, 12);
            Yuvarlaqlasdir(btnBax, 10);
            flowLayoutPanel1.Controls.Add(kart);
        }

        // Kartın ətrafına nazik boz xətt çəkir
        void Kart_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath gp = YuvarlaqYol(new Rectangle(0, 0, p.Width - 1, p.Height - 1), 18))
            using (Pen pen = new Pen(Color.FromArgb(226, 232, 240), 2))
            {
                e.Graphics.DrawPath(pen, gp);
            }
        }

        // Yuvarlaq künclü düzbucaqlı (çəkmək və kəsmək üçün)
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

        // İstənilən elementin künclərini yuvarlaq edir
        void Yuvarlaqlasdir(Control c, int d)
        {
            c.Region = new Region(YuvarlaqYol(new Rectangle(0, 0, c.Width, c.Height), d));
        }

        // Formadakı panellərin və düymələrin künclərini yuvarlaq edir
        void DizayniHazirla()
        {
            Yuvarlaqlasdir(label15, 14);
            Yuvarlaqlasdir(panel5, 16);
            Yuvarlaqlasdir(panel6, 16);
            Yuvarlaqlasdir(panel7, 16);
            Yuvarlaqlasdir(panel8, 16);
            Yuvarlaqlasdir(panel9, 16);
            Yuvarlaqlasdir(button4, 12);
            Yuvarlaqlasdir(button5, 12);
            Yuvarlaqlasdir(button6, 10);
            Yuvarlaqlasdir(button7, 10);
        }

        // Pəncərənin ölçüsü dəyişəndə filtr paneli yenidən yuvarlaqlaşdırılır
        private void Form1_Resize(object sender, EventArgs e)
        {
            if (panel9.Width > 0)
            {
                Yuvarlaqlasdir(panel9, 16);
            }
        }

        // Başlıq paneli: soldan sağa rəng keçidi (qradiyent)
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

        // Karta (və ya içindəki düyməyə) basanda elan pəncərəsi açılır
        void Kart_Click(object sender, EventArgs e)
        {
            Control c = (Control)sender;
            int id = (int)c.Tag;
            Form2 f = new Form2(id);
            if (f.ShowDialog() == DialogResult.OK)
            {
                ElanlariYukle();
            }
        }

        string SekilYolu(string sekil)
        {
            string yol = Path.Combine(Baza.SekilQovlugu, sekil);
            if (sekil == "" || !File.Exists(yol))
            {
                yol = Path.Combine(Baza.SekilQovlugu, "noimage.png");
            }
            return yol;
        }

        Color StatusRengi(string status)
        {
            if (status == "Satılıb")
            {
                return qirmizi;
            }
            else if (status == "Rezerv")
            {
                return narinci;
            }
            else
            {
                return yasil;
            }
        }

        // Yuxarıdakı statistika kartlarını doldurur
        void StatistikaYukle()
        {
            try
            {
                using (SqliteConnection con = new SqliteConnection(Baza.Yol))
                {
                    con.Open();
                    SqliteCommand cmd = new SqliteCommand("SELECT COUNT(*) FROM Emlaklar", con);
                    label6.Text = cmd.ExecuteScalar().ToString();

                    cmd = new SqliteCommand("SELECT COUNT(*) FROM Emlaklar WHERE Status = 'Satışda'", con);
                    label8.Text = cmd.ExecuteScalar().ToString();

                    cmd = new SqliteCommand("SELECT COUNT(*) FROM Emlaklar WHERE Status = 'Satılıb'", con);
                    label10.Text = cmd.ExecuteScalar().ToString();

                    cmd = new SqliteCommand("SELECT IFNULL(SUM(Qiymet), 0) FROM Emlaklar WHERE Status = 'Satılıb'", con);
                    decimal cem = Convert.ToDecimal(cmd.ExecuteScalar());
                    label12.Text = cem.ToString("N0") + " AZN";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Statistika oxunmadı:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sol menyuda seçilmiş düyməni rəngləyir
        void DuymeSec(Button b)
        {
            if (secilmisDuyme != null)
            {
                secilmisDuyme.BackColor = Color.FromArgb(15, 23, 42);
                secilmisDuyme.ForeColor = Color.FromArgb(203, 213, 225);
            }
            secilmisDuyme = b;
            b.BackColor = Color.FromArgb(30, 41, 59);
            b.ForeColor = Color.White;
            // soldakı mavi zolaq seçilmiş düymənin yanına keçir
            panel10.Top = b.Top;
            panel10.Height = b.Height;
        }

        //bütün elanlar
        private void button1_Click(object sender, EventArgs e)
        {
            DuymeSec(button1);
            comboBox3.SelectedIndex = 0;
            ElanlariYukle();
        }

        //satışda olanlar
        private void button2_Click(object sender, EventArgs e)
        {
            DuymeSec(button2);
            comboBox3.SelectedIndex = 1;
            ElanlariYukle();
        }

        //satılanlar
        private void button3_Click(object sender, EventArgs e)
        {
            DuymeSec(button3);
            comboBox3.SelectedIndex = 3;
            ElanlariYukle();
        }

        //yeni elan
        private void button4_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2(0);
            if (f.ShowDialog() == DialogResult.OK)
            {
                ElanlariYukle();
            }
        }

        //proqramdan çıxış
        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Çıxış edilsinmi?", "Sual", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.Yes)
            {
                Close();
            }
        }

        //axtar
        private void button6_Click(object sender, EventArgs e)
        {
            ElanlariYukle();
        }

        //filtrləri təmizlə
        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
            DuymeSec(button1);
            ElanlariYukle();
        }

        // Axtarış xanasında Enter basanda axtarır
        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ElanlariYukle();
            }
        }

        // Saat
        private void timer1_Tick(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");
        }

        private void yeniElanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button4_Click(sender, e);
        }

        private void yenidənYükləToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ElanlariYukle();
        }

        private void çapEtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printDialog1.Document = printDocument1;
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void çapaBaxışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        // Çap olunan səhifə: bütün elanların siyahısı
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font basliqFont = new Font("Segoe UI", 16F, FontStyle.Bold);
            Font font = new Font("Segoe UI", 9F);
            Font qalinFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            int y = 50;
            e.Graphics.DrawString("Əmlak siyahısı - " + DateTime.Now.ToString("dd.MM.yyyy"), basliqFont, Brushes.Black, 50, y);
            y += 45;
            e.Graphics.DrawString("№", qalinFont, Brushes.Black, 50, y);
            e.Graphics.DrawString("Başlıq", qalinFont, Brushes.Black, 80, y);
            e.Graphics.DrawString("Şəhər", qalinFont, Brushes.Black, 400, y);
            e.Graphics.DrawString("Qiymət", qalinFont, Brushes.Black, 500, y);
            e.Graphics.DrawString("Status", qalinFont, Brushes.Black, 620, y);
            y += 25;
            e.Graphics.DrawLine(Pens.Gray, 50, y, 760, y);
            y += 8;

            using (SqliteConnection con = new SqliteConnection(Baza.Yol))
            {
                con.Open();
                SqliteCommand cmd = new SqliteCommand("SELECT * FROM Emlaklar ORDER BY Id", con);
                SqliteDataReader dr = cmd.ExecuteReader();
                int n = 1;
                while (dr.Read() && y < e.MarginBounds.Bottom)
                {
                    e.Graphics.DrawString(n.ToString(), font, Brushes.Black, 50, y);
                    e.Graphics.DrawString(dr["Basliq"].ToString(), font, Brushes.Black, 80, y);
                    e.Graphics.DrawString(dr["Seher"].ToString(), font, Brushes.Black, 400, y);
                    e.Graphics.DrawString(Convert.ToDecimal(dr["Qiymet"]).ToString("N0") + " AZN", font, Brushes.Black, 500, y);
                    e.Graphics.DrawString(dr["Status"].ToString(), font, Brushes.Black, 620, y);
                    y += 24;
                    n++;
                }
            }
        }

        private void çıxışEtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Çıxış edilsinmi?", "Sual", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.Yes)
            {
                Close();
            }
        }

        private void böyütToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void kiçiltToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }

        private void aşağıAtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void rəngDəyişToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.FullOpen = true;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    panel1.BackColor = cd.Color;
                    panel1.Invalidate();
                }
            }
        }

        private void telefonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("+994 55 852 32 30", "Əlaqə", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://gmail.com/") { UseShellExecute = true });
        }

        private void xəritəToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.google.com/maps") { UseShellExecute = true });
        }

        private void haqqındaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Əmlak Mərkəzi v1.0\nEv alqı-satqısı idarəetmə sistemi", "Haqqında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

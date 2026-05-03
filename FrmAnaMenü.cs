using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Globalization;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace YurtYonetimSistemi
{
    public partial class FrmAnaMenü : Form
    {
        public FrmAnaMenü()
        {
            InitializeComponent();
            this.FormClosing += FrmAnaMenü_FormClosing;
            panel1.Paint += panel1_Paint;
            panel1.Invalidate();

        }

        private void FrmAnaMenü_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Eğer uygulamanın tamamen kapanmasını istiyorsan
            Application.Exit();
        }

        private void HaftalikMenuPDF()
        {
            SqlConnection con = DbHelper.GetConnection();

            // Haftalık tarih aralığı (bugünden itibaren 7 gün)
            DateTime bugun = DateTime.Today;
            DateTime bitis = bugun.AddDays(6);

            SqlCommand cmd = new SqlCommand(
                @"SELECT MenuTarih, Kahvalti, Aksam FROM YemekMenusu
          WHERE MenuTarih BETWEEN @baslangic AND @bitis
          ORDER BY MenuTarih",
                con
            );

            cmd.Parameters.AddWithValue("@baslangic", bugun);
            cmd.Parameters.AddWithValue("@bitis", bitis);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            // PDF oluşturma
            Document doc = new Document(PageSize.A4, 25, 25, 30, 30);
            string pdfPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "HaftalikMenu.pdf");
            PdfWriter.GetInstance(doc, new FileStream(pdfPath, FileMode.Create));

            doc.Open();
            Paragraph baslik = new Paragraph(
    "Haftalık Yemek Menüsü\n\n",
    FontFactory.GetFont("Arial", 18, iTextSharp.text.Font.BOLD) // BOLD buraya taşındı
);


            PdfPTable table = new PdfPTable(3); // 3 sütun: Tarih, Kahvaltı, Akşam
            table.WidthPercentage = 100;

            // Başlıklar
            table.AddCell("Tarih");
            table.AddCell("Kahvalti");
            table.AddCell("Aksam");

            while (dr.Read())
            {
                table.AddCell(Convert.ToDateTime(dr["MenuTarih"]).ToString("dd/MM/yyyy"));
                table.AddCell(dr["Kahvalti"].ToString());
                table.AddCell(dr["Aksam"].ToString());
            }

            doc.Add(table);
            doc.Close();
            con.Close();

            MessageBox.Show("Haftalık menü PDF olarak oluşturuldu: " + pdfPath);
        }



        private void FrmAnaMenü_Load(object sender, EventArgs e)
        {
            btnDuyuruEkle.Visible = false; // herkes için gizli

            if (AktifKullanici.RolID == 3) // YÖNETİCİ
            {
                btnDuyuruEkle.Visible = true;
            }
            MenuOlustur();

            KullaniciRolunuYazdir();
            OdaBilgisiniLabelaYaz();
            RolVeOdaGoster();

            MakePictureBoxRound(picProfil);

            CamasirMakineDurumGetir();
            DuyurulariGetir();

            TarihiLabelaYaz();
            MenuLabelGetir();

            OvalPanelYap(panel1, 40);
            OvalPanelYap(panel2, 40);
            OvalPanelYap(panel3, 40);
            OvalPanelYap(panel4, 40);

            BildirimleriGetir();


            lblAdSoyad.Text = "Merhaba " + AktifKullanici.Ad + " " + AktifKullanici.Soyad;




            // Kullanıcının resmi var mı kontrol et
            if (AktifKullanici.Resim != null)
            {
                using (MemoryStream ms = new MemoryStream(AktifKullanici.Resim))
                {
                    picProfil.Image = System.Drawing.Image.FromStream(ms);
                }
            }
            else
            {
                // SQL'de resmi yoksa default göster
                picProfil.Image = System.Drawing.Image.FromFile(@"C:\Users\ceren\Desktop\Ö3.jpeg");
                // veya Resources kullanabilirsin
                // picProfil.Image = Properties.Resources.user;
            }
        }

        private void MenuOlustur()
        {
            switch (AktifKullanici.RolID)
            {
                case 1: // Öğrenci
                    btnMenuEkle.Visible = false; // Öğrenci görmez
                    break;

                case 2: // Personel
                    btnMenuEkle.Visible = true; // Sadece personel görür
                    break;

                case 3: // Yönetici
                    btnMenuEkle.Visible = false; // Yönetici görmez
                    break;
            }
        }
        private void RolVeOdaGoster()
        {
            // Aktif kullanıcının RolID'sine göre label ve oda görünürlüğü
            switch (AktifKullanici.RolID)
            {
                case 1: // Öğrenci
                    lblRol.Text = "Öğrenci";
                    lblOda.Visible = true;
                    break;

                case 2: // Personel
                    lblRol.Text = "Personel";
                    lblOda.Visible = false;
                    break;

                case 3: // Yönetici
                    lblRol.Text = "Yönetici";
                    lblOda.Visible = false;
                    break;

                default:
                    lblRol.Text = "Bilinmiyor";
                    lblOda.Visible = false;
                    break;
            }
        }

        private void KullaniciRolunuYazdir()
        {
            SqlConnection con = new SqlConnection(
                @"Server=.;Database=KYK_Dijital_Yasam_Kocu;Trusted_Connection=True;"
            );

            SqlCommand cmd = new SqlCommand(
                "SELECT RolID FROM Kullanicilar WHERE KullaniciID = @id",
                con
            );
            cmd.Parameters.AddWithValue("@id", AktifKullanici.KullaniciID);

            con.Open();
            object rolObj = cmd.ExecuteScalar();
            con.Close();

            if (rolObj == null)
            {
                lblRol.Text = "Rol bulunamadi";
                return;
            }

            int rolID = Convert.ToInt32(rolObj);

            switch (rolID)
            {
                case 1:
                    lblRol.Text = "Öğrenci";
                    break;
                case 2:
                    lblRol.Text = "Personel";
                    break;
                case 3:
                    lblRol.Text = "Yönetici";
                    break;
                default:
                    lblRol.Text = "Bilinmeyen Rol";
                    break;
            }
        }

        private void BildirimleriGetir()
        {
            bool veriVar = false;
            //pnlBildirimler.Controls.Clear();

            using (SqlConnection con = DbHelper.GetConnection())
            {
                string sql = @"SELECT BildirimID, Mesaj, Tarih
                       FROM Bildirimler
                       WHERE KullaniciID=@kid
                       ORDER BY Tarih DESC";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@kid", AktifKullanici.KullaniciID);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    veriVar = true;
                    int bildirimID = Convert.ToInt32(dr["BildirimID"]);
                    string mesaj = dr["Mesaj"].ToString();

                    Panel panel = new Panel();
                    //panel.Size = new Size(pnlBildirimler.Width - 10, 60); // pnlBildirimler.Width = 200 olduğu için 190 px genişlik
                    panel.BackColor = Color.LightYellow;
                    panel.BorderStyle = BorderStyle.FixedSingle;
                    panel.Margin = new Padding(5);

                    Label lblMesaj = new Label();
                    lblMesaj.Text = mesaj;
                    lblMesaj.AutoSize = false;
                    lblMesaj.Size = new Size(panel.Width - 10, panel.Height - 10); // panelin içine sığacak
                    lblMesaj.Location = new Point(5, 5);
                    lblMesaj.Font = new System.Drawing.Font("Arial", 10, FontStyle.Regular);

                    panel.Controls.Add(lblMesaj);

                    // panel.Size = new Size(pnlBildirimler.Width - 10, 60);
                    lblMesaj.Size = new Size(panel.Width - 10, panel.Height - 10);




                    panel.Tag = bildirimID; // ID'yi panel'e koyduk
                    panel.Click += (s, e) =>
                    {
                        int id = (int)((Panel)s).Tag; // Tag'den al
                        BildirimiOkunduYap(id);
                        panel.BackColor = Color.LightGray;
                    };

                    //pnlBildirimler.Controls.Add(panel);
                }

                con.Close();
            }

            if (!veriVar)
            {
                Label lbl = new Label();
                lbl.Text = "Yeni bildirim yok.";
                lbl.Size = new Size(350, 30);
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                //pnlBildirimler.Controls.Add(lbl);
            }


        }

        private void MakePictureBoxRound(PictureBox pb)
        {
            int size = Math.Min(pb.Width, pb.Height);
            pb.Width = size;
            pb.Height = size;

            // Yuvarlak region oluştur
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, pb.Width, pb.Height);
            pb.Region = new Region(path);

            // Resmi PictureBox'a tamamen sığdır
            pb.SizeMode = PictureBoxSizeMode.StretchImage;
        }


        private void BildirimiOkunduYap(int id)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Bildirimler WHERE BildirimID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDuyurular_Click(object sender, EventArgs e)
        {
            FrmDuyurular frm = new FrmDuyurular();
            frm.ShowDialog();
        }


        private void picBildirim_Click(object sender, EventArgs e)
        {
            //pnlBildirimler.Visible = !pnlBildirimler.Visible;
            // if (pnlBildirimler.Visible)
            BildirimleriGetir();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

            Panel panel = sender as Panel;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int cornerRadius = 40; // Köşe yuvarlaklığı
            Color neonColor = Color.White;
            float mainThickness = 6f;

            // Rounded rectangle path oluştur
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90); // sol üst
            path.AddArc(panel.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90); // sağ üst
            path.AddArc(panel.Width - cornerRadius, panel.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90); // sağ alt
            path.AddArc(0, panel.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90); // sol alt
            path.CloseFigure();

            // Paneli gradient ile doldur
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel.ClientRectangle,
                Color.SteelBlue,
                Color.MediumPurple,
                LinearGradientMode.Vertical))
            {
                g.FillPath(brush, path);
            }

            // Glow efekti
            for (int i = 40; i > 0; i--)
            {
                using (Pen pen = new Pen(Color.FromArgb(50 / i, neonColor), mainThickness + i))
                {
                    g.DrawPath(pen, path);
                }
            }

            // Ana parlak çizgi
            using (Pen pen = new Pen(neonColor, mainThickness))
            {
                g.DrawPath(pen, path);
            }


        }

        private void picProfil_Click(object sender, EventArgs e)
        {

        }

        private void lblOdaNoBlokKat_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int cornerRadius = 40; // Köşe yuvarlaklığı
            Color neonColor = Color.White;
            float mainThickness = 6f;

            // Rounded rectangle path oluştur
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90); // sol üst
            path.AddArc(panel.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90); // sağ üst
            path.AddArc(panel.Width - cornerRadius, panel.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90); // sağ alt
            path.AddArc(0, panel.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90); // sol alt
            path.CloseFigure();

            // Paneli gradient ile doldur
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel.ClientRectangle,
                Color.SteelBlue,
                Color.MediumPurple,
                LinearGradientMode.Vertical))
            {
                g.FillPath(brush, path);
            }

            // Glow efekti
            for (int i = 40; i > 0; i--)
            {
                using (Pen pen = new Pen(Color.FromArgb(50 / i, neonColor), mainThickness + i))
                {
                    g.DrawPath(pen, path);
                }
            }

            // Ana parlak çizgi
            using (Pen pen = new Pen(neonColor, mainThickness))
            {
                g.DrawPath(pen, path);
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int cornerRadius = 40; // Köşe yuvarlaklığı
            Color neonColor = Color.White;
            float mainThickness = 6f;

            // Rounded rectangle path oluştur
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90); // sol üst
            path.AddArc(panel.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90); // sağ üst
            path.AddArc(panel.Width - cornerRadius, panel.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90); // sağ alt
            path.AddArc(0, panel.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90); // sol alt
            path.CloseFigure();

            // Paneli gradient ile doldur
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel.ClientRectangle,
                Color.SteelBlue,
                Color.MediumPurple,
                LinearGradientMode.Vertical))
            {
                g.FillPath(brush, path);
            }

            // Glow efekti
            for (int i = 40; i > 0; i--)
            {
                using (Pen pen = new Pen(Color.FromArgb(50 / i, neonColor), mainThickness + i))
                {
                    g.DrawPath(pen, path);
                }
            }

            // Ana parlak çizgi
            using (Pen pen = new Pen(neonColor, mainThickness))
            {
                g.DrawPath(pen, path);
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

            Panel panel = sender as Panel;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int cornerRadius = 40; // Köşe yuvarlaklığı
            Color neonColor = Color.White;
            float mainThickness = 6f;

            // Rounded rectangle path oluştur
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90); // sol üst
            path.AddArc(panel.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90); // sağ üst
            path.AddArc(panel.Width - cornerRadius, panel.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90); // sağ alt
            path.AddArc(0, panel.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90); // sol alt
            path.CloseFigure();

            // Paneli gradient ile doldur
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel.ClientRectangle,
                Color.SteelBlue,
                Color.MediumPurple,
                LinearGradientMode.Vertical))
            {
                g.FillPath(brush, path);
            }

            // Glow efekti
            for (int i = 40; i > 0; i--)
            {
                using (Pen pen = new Pen(Color.FromArgb(50 / i, neonColor), mainThickness + i))
                {
                    g.DrawPath(pen, path);
                }
            }

            // Ana parlak çizgi
            using (Pen pen = new Pen(neonColor, mainThickness))
            {
                g.DrawPath(pen, path);
            }
        }


        void OvalPanelYap(Panel panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panel.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();
            panel.Region = new Region(path);
        }

        void MenuLabelGetir()
        {
            SqlConnection con = new SqlConnection(
                "Server=.;Database=KYK_Dijital_Yasam_Kocu;Trusted_Connection=True;"
            );

            SqlCommand cmd = new SqlCommand(
                "SELECT Kahvalti, Aksam FROM YemekMenusu WHERE MenuTarih = @tarih",
                con
            );

            cmd.Parameters.AddWithValue("@tarih", dtpTarih.Value.Date);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                lblKahvaltı.Text = "Kahvaltı: " + dr["Kahvalti"].ToString();
                lblAksam.Text = "Akşam: " + dr["Aksam"].ToString();
            }
            else
            {
                lblKahvaltı.Text = "Öğle: Menü yok";
                lblAksam.Text = "Akşam: Menü yok";
            }

            con.Close();
        }

        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            TarihiLabelaYaz();
            MenuLabelGetir();
        }
        void TarihiLabelaYaz()
        {
            lblTarih.Text = dtpTarih.Value.ToString(
                "dd MMMM dddd",
                new CultureInfo("tr-TR")
            );
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            FrmYemekhane frm = new FrmYemekhane();
            frm.ShowDialog();
        }

        private void CamasirMakineDurumGetir()
        {
            using (SqlConnection con = new SqlConnection("Server=.;Database=KYK_Dijital_Yasam_Kocu;Trusted_Connection=True;"))
            {
                // Tüm makineleri ve durumlarını alıyoruz
                SqlCommand cmd = new SqlCommand("SELECT MakineID, Durum FROM CamasirMakineleri", con);

                try
                {
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    List<string> satirlar = new List<string>();

                    while (dr.Read())
                    {
                        string makineID = dr["MakineID"].ToString();
                        string durum = dr["Durum"].ToString(); // Durum bilgisini alıyoruz
                        satirlar.Add("Makine " + makineID + " " + durum);
                    }

                    dr.Close();

                    if (satirlar.Count > 0)
                    {
                        lblBosMakineler.Text = string.Join(Environment.NewLine, satirlar);
                    }
                    else
                    {
                        lblBosMakineler.Text = "Makine kaydı yok";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }


        private void DuyurulariGetir()
        {
            lblDuyuru1.Text = "";
            lblDuyuru2.Text = "";
            lblDuyuru4.Text = "";

            using (SqlConnection con = DbHelper.GetConnection())
            {
                string query = @"
            SELECT DuyuruID, Icerik
            FROM (
                SELECT TOP 3 DuyuruID, Icerik
                FROM Duyurular
                ORDER BY DuyuruID DESC
            ) AS SonUc
            ORDER BY DuyuruID ASC";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                int sira = 0;
                while (dr.Read())
                {
                    string icerik = dr["Icerik"].ToString();

                    if (sira == 0) lblDuyuru1.Text = icerik;
                    else if (sira == 1) lblDuyuru2.Text = icerik;
                    else if (sira == 2) lblDuyuru3.Text = icerik;

                    sira++;
                }

                dr.Close();
            }
        }




        private void lblTarih_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void OdaBilgisiniLabelaYaz()
        {


            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();

                    string query = @"
                SELECT o.OgrenciID, o.OdaID
                FROM Kullanicilar k
                JOIN Ogrenciler o ON k.KullaniciID = o.KullaniciID
                WHERE k.TC = @tc AND k.RolID = 1";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@tc", AktifKullanici.TC);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                int odaID = Convert.ToInt32(dr["OdaID"]);

                                string mesaj;

                                switch (odaID)
                                {
                                    case 1: mesaj = "A Blok•Oda 101"; break;
                                    case 2: mesaj = "A Blok Oda 102"; break;
                                    case 3: mesaj = "A Blok Oda 103"; break;
                                    case 4: mesaj = "A Blok Oda 104"; break;
                                    case 5: mesaj = "A Blok Oda 105"; break;
                                    case 6: mesaj = "A Blok Oda 106"; break;
                                    case 7: mesaj = "A Blok Oda 107"; break;
                                    case 8: mesaj = "A Blok Oda 108"; break;
                                    case 9: mesaj = "A Blok Oda 109"; break;
                                    case 10: mesaj = "A Blok Oda 110"; break;
                                    case 11: mesaj = "B Blok Oda 101"; break;
                                    case 12: mesaj = "B Blok Oda 102"; break;
                                    case 13: mesaj = "B Blok Oda 103"; break;
                                    case 14: mesaj = "B Blok Oda 104"; break;
                                    case 15: mesaj = "B Blok Oda 105"; break;
                                    case 16: mesaj = "B Blok Oda 106"; break;
                                    case 17: mesaj = "B Blok Oda 107"; break;
                                    case 18: mesaj = "B Blok Oda 108"; break;
                                    case 19: mesaj = "B Blok Oda 109"; break;
                                    case 20: mesaj = "B Blok Oda 110"; break;
                                    default: mesaj = "Bilinmeyen Oda"; break;
                                }


                                lblOda.Text = mesaj; // FrmAnaMenü’deki Label
                            }
                            else
                            {
                                lblOda.Text = "Oda bilgisi bulunamadı.";
                            }
                        }
                    }

                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oda bilgisi alınırken hata oluştu: " + ex.Message);
            }
        }

        private void btnPDF_Click(object sender, EventArgs e)
        {
            HaftalikMenuPDF();
        }

        private void btnDuyuruEkle_Click(object sender, EventArgs e)
        {
            FrmDuyuruEkle frm = new FrmDuyuruEkle();
            frm.ShowDialog();
            DuyurulariGetir();  // 👈 Form kapanınca ana menü güncellenir

        }

        private void lnkTumDuyurular_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmDuyurular frm = new FrmDuyurular();
            frm.ShowDialog();
        }

        private void lblDuyuru3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnMenuEkle_Click(object sender, EventArgs e)
        {
            FrmYemekMenusuEkle frm = new FrmYemekMenusuEkle();
            frm.ShowDialog();
        }

        private void FrmAnaMenü_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}


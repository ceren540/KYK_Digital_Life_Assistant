

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text.pdf;
using System.IO;
using iTextSharp.text;
using System.Reflection.Emit;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace YurtYonetimSistemi
{
    public partial class FrmYemekhane : Form
    {
        int secilenPuan = 0; // Tıklanmış yıldız sayısı
        PictureBox[] yildizlar;
        string doluYol = Path.Combine(Application.StartupPath, "Images", "star_filled.png");
        string bosYol = Path.Combine(Application.StartupPath, "Images", "star_empty.png");

        public FrmYemekhane()
        {
            
            InitializeComponent();
            this.FormClosing += FrmYemekhane_FormClosing;
        }
        private void FrmYemekhane_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            this.Hide();
        }
        /*  private void SetPlaceholder(System.Windows.Forms.TextBox textBox, string placeholder)
          {
              textBox.Text = placeholder;
              textBox.ForeColor = Color.Gray;

              textBox.GotFocus += (s, e) =>
              {
                  if (textBox.Text == placeholder)
                  {
                      textBox.Text = "";
                      textBox.ForeColor = Color.Black;
                  }
              };

              textBox.LostFocus += (s, e) =>
              {
                  if (string.IsNullOrWhiteSpace(textBox.Text))
                  {
                      textBox.Text = placeholder;
                      textBox.ForeColor = Color.Gray;
                  }
              };
          }*/

        private void SetPlaceholder(System.Windows.Forms.TextBox textBox, string placeholder)
        {
            void CheckPlaceholder()
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.ForeColor = Color.Gray;
                    textBox.Text = placeholder;
                }
            }

            CheckPlaceholder();

            textBox.GotFocus += (s, e) =>
            {
                if (textBox.ForeColor == Color.Gray)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.LostFocus += (s, e) =>
            {
                CheckPlaceholder();
            };
        }

        private void FrmYemekhane_Load(object sender, EventArgs e)
        {
            SetPlaceholder(txtYorum, "Yorumunuzu yazınız...");


            DateTime seciliTarih = DateTime.Today; // Bugünün tarihi
            label1.Text = seciliTarih.ToString("dd/MM/yyyy");



            yildizlar = new PictureBox[] { picStar1, picStar2, picStar3, picStar4, picStar5 };

            // Başlangıçta hepsi boş
            for (int i = 0; i < yildizlar.Length; i++)
            {
                yildizlar[i].Image = System.Drawing.Image.FromFile(bosYol);
                yildizlar[i].Tag = i + 1; // Her PictureBox’a yıldız numarasını veriyoruz
                yildizlar[i].MouseEnter += Yildiz_MouseEnter;
                yildizlar[i].MouseLeave += Yildiz_MouseLeave;
                yildizlar[i].Click += Yildiz_Click;
            }

            if (!File.Exists(doluYol) || !File.Exists(bosYol))
            {
                MessageBox.Show("Görseller bulunamadı! Lütfen Images klasörünü kontrol edin.");
            }



            cmbOgun.Items.Add("Kahvalti");
            cmbOgun.Items.Add("Aksam");
            cmbOgun.SelectedIndex = 0;

            MenuGetir();
        }
        private void Yildiz_MouseEnter(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            int index = (int)pb.Tag;

            for (int i = 0; i < yildizlar.Length; i++)
            {
                yildizlar[i].Image = i < index
                    ? System.Drawing.Image.FromFile(doluYol)
                    : System.Drawing.Image.FromFile(bosYol);
            }
        }

        private void Yildiz_MouseLeave(object sender, EventArgs e)
        {
            for (int i = 0; i < yildizlar.Length; i++)
            {
                yildizlar[i].Image = i < secilenPuan
                    ? System.Drawing.Image.FromFile(doluYol)
                    : System.Drawing.Image.FromFile(bosYol);
            }
        }

        private void Yildiz_Click(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            secilenPuan = (int)pb.Tag; // Tıklanan yıldız numarası kadar puan
                                       // Yıldızları güncelle
            for (int i = 0; i < yildizlar.Length; i++)
            {
                yildizlar[i].Image = i < secilenPuan
                    ? System.Drawing.Image.FromFile(doluYol)
                    : System.Drawing.Image.FromFile(bosYol);
            }
        }

        void MenuGetir()
        {
            SqlConnection con = new SqlConnection(
      "Server=.;Database=KYK_Dijital_Yasam_Kocu;Trusted_Connection=True;"
);

            SqlCommand cmd = new SqlCommand(
                "SELECT Kahvalti, Aksam FROM YemekMenusu WHERE MenuTarih=@tarih",
                con
            );
            DateTime seciliTarih;
            if (!DateTime.TryParseExact(label1.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out seciliTarih))
            {
                MessageBox.Show("Geçersiz tarih formatı!");
                return;
            }


            // Parametreyi ekle
            cmd.Parameters.Add("@tarih", SqlDbType.Date).Value = seciliTarih;
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            con.Close();
        }
        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            
        }


        private void btnGonder_Click(object sender, EventArgs e)
        {
            // 1️⃣ Label'dan seçili tarihi alıyoruz
            DateTime seciliTarih = DateTime.ParseExact(label1.Text, "dd/MM/yyyy", null);

            using (SqlConnection con = new SqlConnection(
                "Server=.;Database=KYK_Dijital_Yasam_Kocu;Trusted_Connection=True;"))
            {
                // 🔴 1️⃣ AYNI KULLANICI AYNI TARİH + ÖĞÜN KONTROLÜ
                SqlCommand kontrolCmd = new SqlCommand(
                    @"SELECT COUNT(*) 
              FROM YemekGeriBildirim yg
              JOIN YemekMenusu ym ON yg.MenuID = ym.MenuID
              WHERE yg.KullaniciID=@kid
              AND yg.Ogün=@ogun
              AND ym.MenuTarih=@tarih", con
                );

                kontrolCmd.Parameters.AddWithValue("@kid", AktifKullanici.KullaniciID);
                kontrolCmd.Parameters.AddWithValue("@ogun", cmbOgun.Text);
                kontrolCmd.Parameters.AddWithValue("@tarih", seciliTarih);

                con.Open();
                int varMi = (int)kontrolCmd.ExecuteScalar();

                if (varMi > 0)
                {
                    MessageBox.Show("Bu öğün için zaten geri bildirim verdiniz ❗");
                    con.Close();
                    return;
                }

                // 🔴 2️⃣ EKLEME İŞLEMİ
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO YemekGeriBildirim
              (MenuID, KullaniciID, Ogün, Puan, Yorum)
              SELECT MenuID, @kid, @ogun, @puan, @yorum
              FROM YemekMenusu WHERE MenuTarih=@tarih", con
                );

                cmd.Parameters.AddWithValue("@kid", AktifKullanici.KullaniciID);
                cmd.Parameters.AddWithValue("@ogun", cmbOgun.Text); 
                cmd.Parameters.AddWithValue("@puan", secilenPuan);
                cmd.Parameters.AddWithValue("@yorum", txtYorum.Text);
                cmd.Parameters.AddWithValue("@tarih", seciliTarih);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Geri bildirim gönderildi ✅");
            }
        }



        private void btnPDF_Click(object sender, EventArgs e)
        {
            HaftalikMenuPDF();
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

        private void txtKahvalti_TextChanged(object sender, EventArgs e)
        {

        }
        private void cmbOgun_SelectedIndexChanged(object sender, EventArgs e)
        {
            string secilenOgun = cmbOgun.Text; // Kahvaltı veya Akşam
            DateTime seciliTarih = DateTime.ParseExact(label1.Text, "dd/MM/yyyy", null);

            SqlConnection con = new SqlConnection(
                "Server=.;Database=KYK_Dijital_Yasam_Kocu;Trusted_Connection=True;"
            );

            SqlCommand cmd = new SqlCommand(
                "SELECT Kahvalti, Aksam FROM YemekMenusu WHERE MenuTarih=@tarih",
                con
            );
            cmd.Parameters.AddWithValue("@tarih", seciliTarih);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                if (secilenOgun == "Kahvalti")
                {
                    lblyemek.Text = dr["Kahvalti"].ToString();
                }
                else if (secilenOgun == "Aksam")
                {
                    lblyemek.Text = dr["Aksam"].ToString();
                }
            }
            else
            {
                lblyemek.Text = "Bu tarihe ait menü yok";
            }

            con.Close();

            // Puanları sıfırla, yıldızları boş yap
            secilenPuan = 0;
            for (int i = 0; i < yildizlar.Length; i++)
            {
                yildizlar[i].Image = System.Drawing.Image.FromFile(bosYol);
            }

            if (txtYorum.ForeColor != Color.Gray) // Placeholder görünmüyorsa
            {
                txtYorum.Text = ""; // Kullanıcı yazısını temizle
                txtYorum.ForeColor = Color.Gray; // Placeholder rengi
                txtYorum.Focus(); // İsteğe bağlı: focus geri verilebilir
            }

            this.ActiveControl = null;
        }

        private void btnPDF_Click_1(object sender, EventArgs e)
        {

        }
    }
}






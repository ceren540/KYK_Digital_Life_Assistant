using System;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace YurtYonetimSistemi
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string girilenTC = txtTC.Text.Trim(); // TextBox'tan TC al

            if (string.IsNullOrEmpty(girilenTC))
            {
                MessageBox.Show("Lütfen TC giriniz.");
                return;
            }

            SqlConnection con = DbHelper.GetConnection();

            SqlCommand cmd = new SqlCommand(
    "SELECT KullaniciID, Ad, Soyad, RolID, Resim FROM Kullanicilar WHERE TC=@tc AND Sifre=@sifre",
    con
);



            cmd.Parameters.AddWithValue("@tc", txtTC.Text);
            cmd.Parameters.AddWithValue("@sifre", txtSifre.Text);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                AktifKullanici.KullaniciID = Convert.ToInt32(dr["KullaniciID"]);
                AktifKullanici.Ad = dr["Ad"].ToString();
                AktifKullanici.Soyad = dr["Soyad"].ToString();
                AktifKullanici.RolID = Convert.ToInt32(dr["RolID"]);
                AktifKullanici.TC = txtTC.Text.Trim(); // **Burayı ekledik**

                if (dr["Resim"] != DBNull.Value)
                    AktifKullanici.Resim = (byte[])dr["Resim"];
                else
                    AktifKullanici.Resim = null;

                FrmAnaMenü ana = new FrmAnaMenü();
                ana.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı TC veya şifre!");
            }

                con.Close();
            }

            void YuvarlakButonYap(System.Windows.Forms.Button btn, int radius)
            {
                GraphicsPath path = new GraphicsPath();
                path.StartFigure();

                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
                path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);

                path.CloseFigure();
                btn.Region = new Region(path);
            }
            private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
            {
                // Eğer uygulamanın tamamen kapanmasını istiyorsan
                Application.Exit();
            }

            private void LoginForm_Load(object sender, EventArgs e)
            {
                txtSifre.UseSystemPasswordChar = true;
                YuvarlakButonYap(btnGiris, 50);
                SetPlaceholder(txtTC, "Kullanıcı Adı");
                SetPlaceholder(txtSifre, "Şifre");
            }

            private void SetPlaceholder(System.Windows.Forms.TextBox textBox, string placeholder)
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
            }

            private void pictureBox1_Click(object sender, EventArgs e)
            {

            }

            private void pictureBox4_Click(object sender, EventArgs e)
            {
                txtSifre.UseSystemPasswordChar = !txtSifre.UseSystemPasswordChar;
            }
        }
    }


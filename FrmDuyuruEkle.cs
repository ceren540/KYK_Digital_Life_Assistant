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

namespace YurtYonetimSistemi
{
    public partial class FrmDuyuruEkle : Form
    {
        public FrmDuyuruEkle()
        {
            InitializeComponent();
        }

        private void FrmDuyuruEkle_FormClosing(object sender, FormClosingEventArgs e)
        {

            this.Hide();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) || txtBaslik.Text == "Başlığı giriniz..." ||
                string.IsNullOrWhiteSpace(txtIcerik.Text) || txtIcerik.Text == "Duyuruyu yazınız...")
            {
                MessageBox.Show("Başlık ve içerik boş bırakılamaz!");
                return;
            }


            SqlConnection con = DbHelper.GetConnection();

            SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Duyurular 
          (Baslik, Icerik, Tarih, EkleyenKullaniciID)
          VALUES (@baslik, @icerik, @tarih, @kullaniciID)",
                con
            );

            cmd.Parameters.AddWithValue("@baslik", txtBaslik.Text.Trim());
            cmd.Parameters.AddWithValue("@icerik", txtIcerik.Text.Trim());
            cmd.Parameters.AddWithValue("@tarih", DateTime.Now);
            cmd.Parameters.AddWithValue("@kullaniciID", AktifKullanici.KullaniciID);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Duyuru başarıyla eklendi 🎉");

            txtBaslik.Clear();
            txtIcerik.Clear();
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


        private void FrmDuyuruEkle_Load(object sender, EventArgs e)
        {
            SetPlaceholder(txtBaslik, "Başlığı giriniz...");
            SetPlaceholder(txtIcerik, "Duyuruyu yazınız...");
        }
    }
}

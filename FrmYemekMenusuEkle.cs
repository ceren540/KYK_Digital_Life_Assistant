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
    public partial class FrmYemekMenusuEkle : Form
    {
        public FrmYemekMenusuEkle()
        {
            InitializeComponent();
        }

        private void FrmYemekMenusuEkle_Load(object sender, EventArgs e)
        {
            // İsteğe bağlı: placeholder ekleyebilirsin
            SetPlaceholder(txtKahvalti, "Kahvaltı menüsünü giriniz...");
            SetPlaceholder(txtAksam, "Akşam menüsünü giriniz...");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kahvalti = txtKahvalti.Text.Trim();
            string aksam = txtAksam.Text.Trim();

            if (string.IsNullOrWhiteSpace(kahvalti) || kahvalti == "Kahvaltı menüsünü giriniz..." ||
                string.IsNullOrWhiteSpace(aksam) || aksam == "Akşam menüsünü giriniz...")
            {
                MessageBox.Show("Kahvaltı ve Akşam menüsü boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(
                      @"INSERT INTO YemekMenusu 
                      (MenuTarih, Kahvalti, Aksam)
                      VALUES (@tarih, @kahvalti, @aksam)", con
);

                    cmd.Parameters.Add("@tarih", SqlDbType.Date).Value = DateTime.Now.Date;
                    cmd.Parameters.AddWithValue("@kahvalti", kahvalti);
                    cmd.Parameters.AddWithValue("@aksam", aksam);



                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                MessageBox.Show("Menü başarıyla eklendi 🎉", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtKahvalti.Clear();
                txtAksam.Clear();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show(
                    "Bu tarih için zaten bir yemek menüsü eklenmiş 🍽️",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }



        }
        private void SetPlaceholder(TextBox textBox, string placeholder)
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
    }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace YurtYonetimSistemi
{
    public partial class CamasirForm : Form
    {
        public CamasirForm()
        {
            InitializeComponent();
        }

        private void CamasirForm_Load(object sender, EventArgs e)
        {
            MakineDurumlariniGetir();

            DataTable dt = new DataTable();

            dt.Columns.Add("MakineID");
            dt.Columns.Add("MakineNo");
            dt.Columns.Add("Durum");

            dt.Rows.Add(1, "M1", "Bos");
            dt.Rows.Add(2, "M2", "Dolu");
            dt.Rows.Add(3, "M3", "Calisiyor");
            dt.Rows.Add(4, "M4", "Bos");

        }

     



        private void MakineDurumlariniGetir()
        {
            flowLayoutPanelMakine.Controls.Clear();

            using (SqlConnection con = DbHelper.GetConnection())
            {
                string sql = "SELECT MakineID, MakineNo, Durum FROM CamasirMakineleri ORDER BY MakineID";
                SqlCommand cmd = new SqlCommand(sql, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Panel panel = new Panel();
                    panel.Size = new Size(150, 80);
                    panel.BorderStyle = BorderStyle.FixedSingle;
                    panel.Margin = new Padding(5);

                    Label lblNo = new Label();
                    lblNo.Text = "Makine: " + dr["MakineNo"].ToString();
                    lblNo.Location = new Point(10, 10);
                    lblNo.AutoSize = true;

                    Label lblDurum = new Label();
                    string durum = dr["Durum"].ToString();
                    lblDurum.Text = "Durum: " + durum;
                    lblDurum.Location = new Point(10, 40);
                    lblDurum.AutoSize = true;

                    switch (durum)
                    {
                        case "Bos":
                            panel.BackColor = Color.LightGreen;
                            break;
                        case "Calisiyor":
                            panel.BackColor = Color.Orange;
                            break;
                        case "Dolu":
                            panel.BackColor = Color.IndianRed;
                            break;
                    }

                    panel.Controls.Add(lblNo);
                    panel.Controls.Add(lblDurum);
                    flowLayoutPanelMakine.Controls.Add(panel);

                    if (durum == "Bos")
                    {
                        BildirimGonder(AktifKullanici.KullaniciID,
                            "Çamaşır makinesi " + dr["MakineNo"].ToString() + " artık boş, kullanabilirsiniz!");
                    }
                }

                con.Close();
            }
        }

        private void BildirimGonder(int kullaniciId, string mesaj)
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                string sql = "INSERT INTO Bildirimler(KullaniciID, Mesaj) VALUES(@kid, @mesaj)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@kid", kullaniciId);
                cmd.Parameters.AddWithValue("@mesaj", mesaj);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        private void btnBosYap_Click(object sender, EventArgs e)
        {

        }

        private void btnYenile_Click(object sender, EventArgs e)
        {

        }
    }
}

        /*
        void MakineleriGetir()
        {
            SqlConnection con = new SqlConnection(
                "Server=.;Database=veritabanı_odev;Trusted_Connection=True;"
            );

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT MakineID, MakineNo, Durum FROM CamasirhaneMakineleri",
                con
            );

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvMakineler.DataSource = dt;
        }


        private void btnYenile_Click(object sender, EventArgs e)
        {
            MakineleriGetir();
        }

        private void btnBosYap_Click(object sender, EventArgs e)
        {
            if (dgvMakineler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bir makine seçin!");
                return;
            }

            int makineID = Convert.ToInt32(
                dgvMakineler.SelectedRows[0].Cells["MakineID"].Value
            );

            SqlConnection con = DbHelper.GetConnection();
            SqlCommand cmd = new SqlCommand(
                "UPDATE CamasirhaneMakineleri SET Durum='Bos' WHERE MakineID=@id",
                con
            );
            cmd.Parameters.AddWithValue("@id", makineID);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Makine boş yapıldı. Trigger çalıştı!");
            MakineleriGetir();
        }

        private void cmbDurum_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnMakineEkle_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
       "Server=.;Database=veritabanı_odev;Trusted_Connection=True;"
   );

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO CamasirhaneMakineleri (MakineNo, Durum) VALUES (@no, @durum)",
                con
            );

            cmd.Parameters.AddWithValue("@no", txtMakineNo.Text);
            cmd.Parameters.AddWithValue("@durum", cmbDurum.SelectedItem.ToString());

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Makine başarıyla eklendi");

            MakineleriGetir();
        }

        private void btnCalistir_Click(object sender, EventArgs e)
        {
            int makineID = Convert.ToInt32(
       dgvMakineler.CurrentRow.Cells["MakineID"].Value
   );

            SqlConnection con = new SqlConnection(
                "Server=.;Database=veritabanı_odev;Trusted_Connection=True;"
            );

            SqlCommand cmd = new SqlCommand(
                "UPDATE CamasirhaneMakineleri SET Durum='Calisiyor' WHERE MakineID=@id",
                con
            );

            cmd.Parameters.AddWithValue("@id", makineID);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Makine çalıştırıldı");

            MakineleriGetir();
        }
    }
}
        */
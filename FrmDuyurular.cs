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
    public partial class FrmDuyurular : Form
    {
        public FrmDuyurular()
        {
            InitializeComponent();
        }

        private void FrmDuyurular_Load(object sender, EventArgs e)
        {
            DuyurulariGetir();
        }

        void DuyurulariGetir()
        {
            using (SqlConnection con = DbHelper.GetConnection())
            {
                string query = @"
            SELECT 
                DuyuruID,
                Icerik AS Duyuru,
                Tarih
            FROM Duyurular
            ORDER BY DuyuruID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }

    }
}

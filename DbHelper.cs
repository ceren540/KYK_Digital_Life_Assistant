using System.Data;
using System.Data.SqlClient;

namespace YurtYonetimSistemi
{
    class DbHelper
    {
        public static SqlConnection GetConnection()
        {
            SqlConnection con = new SqlConnection(
                "Server=localhost;Database=KYK_Dijital_Yasam_Kocu;Trusted_Connection=True;"
            );
            return con;
        }
    }
}

using System.Data;
using System.Data.SqlClient;

namespace PayrollManagementSystem.Models
{
    public class payrolldb
    {
        string conString =
            "Server=MSI\\SQLEXPRESS;Database=payrollmanagementsystem;Trusted_Connection=True;TrustServerCertificate=True";

        SqlConnection con;

        public payrolldb()
        {
            con = new SqlConnection(conString);
        }

        // LOGIN
        public LoginModel LoginCheck(LoginModel model)
        {
            LoginModel user = null;

            SqlCommand cmd =
                new SqlCommand("sp_Login", con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@Username",
                model.Username);

            cmd.Parameters.AddWithValue(
                "@Password",
                model.Password);

            con.Open();

            SqlDataReader dr =
                cmd.ExecuteReader();

            if (dr.Read())
            {
                user = new LoginModel();

                user.LoginId =
                    Convert.ToInt32(dr["LoginId"]);

                user.Username =
                    dr["Username"].ToString();

                user.UserType =
                    dr["UserType"].ToString();
            }

            con.Close();

            return user;
        }
    }
}

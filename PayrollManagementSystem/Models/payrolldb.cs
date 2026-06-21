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

        public int InsertDepartment(DepartmentModel obj)
        {
            SqlCommand cmd =
                new SqlCommand(
                "sp_InsertDepartment",
                con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@DepartmentName",
                obj.DepartmentName);

            con.Open();

            int i = cmd.ExecuteNonQuery();

            con.Close();

            return i;
        }

        public List<DepartmentModel> GetDepartments()
        {
            List<DepartmentModel> list =
                new List<DepartmentModel>();

            SqlCommand cmd =
                new SqlCommand(
                "sp_SelectDepartment",
                con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            con.Open();

            SqlDataReader dr =
                cmd.ExecuteReader();

            while (dr.Read())
            {
                DepartmentModel obj =
                    new DepartmentModel();

                obj.DepartmentId =
                    Convert.ToInt32(
                    dr["DepartmentId"]);

                obj.DepartmentName =
                    dr["DepartmentName"].ToString();

                list.Add(obj);
            }

            con.Close();

            return list;
        }

        public int DeleteDepartment(int id)
        {
            SqlCommand cmd =
                new SqlCommand(
                "sp_DeleteDepartment",
                con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@Id",
                id);

            con.Open();

            int i =
                cmd.ExecuteNonQuery();

            con.Close();

            return i;
        }

        public DepartmentModel GetDepartmentById(int id)
        {
            DepartmentModel obj =
                new DepartmentModel();

            SqlCommand cmd =
                new SqlCommand(
                "sp_SelectDepartmentById",
                con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@Id",
                id);

            con.Open();

            SqlDataReader dr =
                cmd.ExecuteReader();

            if (dr.Read())
            {
                obj.DepartmentId =
                    Convert.ToInt32(
                    dr["DepartmentId"]);

                obj.DepartmentName =
                    dr["DepartmentName"].ToString();
            }

            con.Close();

            return obj;
        }

        public int UpdateDepartment(
    DepartmentModel obj)
        {
            SqlCommand cmd =
                new SqlCommand(
                "sp_UpdateDepartment",
                con);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@Id",
                obj.DepartmentId);

            cmd.Parameters.AddWithValue(
                "@DepartmentName",
                obj.DepartmentName);

            con.Open();

            int i =
                cmd.ExecuteNonQuery();

            con.Close();

            return i;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace EMS.DAL
{
    public class DashboardDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["EMS"].ConnectionString;

        public int GetTotalEmployees(int companyId)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT COUNT(*) FROM Employees WHERE CompanyId=@CompanyId AND Status=1";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();

            int total = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return total;
        }

        public int GetTotalDepartments(int companyId)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT COUNT(*) FROM Departments WHERE CompanyId=@CompanyId AND Status=1";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();

            int total = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return total;
        }

        public int GetTotalExecutives(int companyId)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT COUNT(*) FROM Executives WHERE CompanyId=@CompanyId AND Status=1";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();

            int total = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return total;
        }

        public int GetActiveEmployees(int companyId)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT COUNT(*) FROM Employees WHERE CompanyId=@CompanyId AND Status=1";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();

            int total = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return total;
        }

    }
}
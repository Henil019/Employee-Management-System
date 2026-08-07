using EMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace EMS.DAL
{
    public class ExecutiveDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["EMS"].ConnectionString;
        public bool IsExecutiveExists(int companyId, int departmentId)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = @"SELECT COUNT(*)
                   FROM Executives
                   WHERE CompanyId=@CompanyId
                   AND DepartmentId=@DepartmentId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@CompanyId", companyId);
            cmd.Parameters.AddWithValue("@DepartmentId", departmentId);

            conn.Open();

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return count > 0;
        }
        public bool IsUsernameExists(string username)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT COUNT(*) FROM Executives WHERE Username=@Username";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@Username", username);

            conn.Open();

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return count > 0;
        }
        public bool IsEmailExists(string email)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT COUNT(*) FROM Executives WHERE Email=@Email";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@Email", email);

            conn.Open();

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return count > 0;
        }
        public bool IsMobileExists(string mobile)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT COUNT(*) FROM Executives WHERE MobileNo=@MobileNo";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@MobileNo", mobile);

            conn.Open();

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return count > 0;
        }
        public string GenerateExecutiveCode()
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT ISNULL(MAX(ExecutiveId),0)+1 FROM Executives";

            SqlCommand cmd = new SqlCommand(qry, conn);

            conn.Open();

            int nextId = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return "EXE" + nextId.ToString("000");
        }
        public bool AddExecutive(Executive obj)
        {
            try
            {
                SqlConnection conn = new SqlConnection(cs);

                string qry = @"INSERT INTO Executives
                       (
                           CompanyId,
                           DepartmentId,
                           ExecutiveCode,
                           FullName,
                           Email,
                           MobileNo,
                           Username,
                           Password,
                           ExecutiveType,
                           Status,
                           CreatedDate,
                           ModifiedDate
                       )
                       VALUES
                       (
                           @CompanyId,
                           @DepartmentId,
                           @ExecutiveCode,
                           @FullName,
                           @Email,
                           @MobileNo,
                           @Username,
                           @Password,
                           @ExecutiveType,
                           @Status,
                           @CreatedDate,
                           @ModifiedDate
                       )";

                SqlCommand cmd = new SqlCommand(qry, conn);

                cmd.Parameters.AddWithValue("@CompanyId", obj.CompanyId);
                cmd.Parameters.AddWithValue("@DepartmentId", obj.DepartmentId);
                cmd.Parameters.AddWithValue("@ExecutiveCode", obj.ExecutiveCode);
                cmd.Parameters.AddWithValue("@FullName", obj.FullName);
                cmd.Parameters.AddWithValue("@Email", obj.Email);
                cmd.Parameters.AddWithValue("@MobileNo", obj.MobileNo);
                cmd.Parameters.AddWithValue("@Username", obj.Username);
                cmd.Parameters.AddWithValue("@Password", obj.Password);
                cmd.Parameters.AddWithValue("@ExecutiveType", obj.ExecutiveType);
                cmd.Parameters.AddWithValue("@Status", obj.Status);
                cmd.Parameters.AddWithValue("@CreatedDate", obj.CreatedDate);
                cmd.Parameters.AddWithValue("@ModifiedDate", obj.ModifiedDate);

                conn.Open();

                int result = cmd.ExecuteNonQuery();

                conn.Close();

                return result > 0;
            }
            catch
            {
                throw;
            }
        }

        public List<Executive> GetExecutivesByCompanyId(int companyId)
        {
            List<Executive> list = new List<Executive>();

            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT * FROM Executives WHERE CompanyId=@CompanyId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Executive obj = new Executive();

                obj.ExecutiveId = Convert.ToInt32(dr["ExecutiveId"]);
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                obj.ExecutiveCode = dr["ExecutiveCode"].ToString();
                obj.FullName = dr["FullName"].ToString();
                obj.Email = dr["Email"].ToString();
                obj.MobileNo = dr["MobileNo"].ToString();
                obj.Username = dr["Username"].ToString();
                obj.Password = dr["Password"].ToString();
                obj.ExecutiveType = dr["ExecutiveType"].ToString();
                obj.Status = Convert.ToBoolean(dr["Status"]);
                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                if (dr["ModifiedDate"] != DBNull.Value)
                {
                    obj.ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"]);
                }

                list.Add(obj);
            }

            dr.Close();
            conn.Close();

            return list;
        }
        public Executive GetExecutiveById(int executiveId)
        {
            Executive obj = new Executive();

            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT * FROM Executives WHERE ExecutiveId=@ExecutiveId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@ExecutiveId", executiveId);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj.ExecutiveId = Convert.ToInt32(dr["ExecutiveId"]);
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                obj.ExecutiveCode = dr["ExecutiveCode"].ToString();
                obj.FullName = dr["FullName"].ToString();
                obj.Email = dr["Email"].ToString();
                obj.MobileNo = dr["MobileNo"].ToString();
                obj.Username = dr["Username"].ToString();
                obj.Password = dr["Password"].ToString();
                obj.ExecutiveType = dr["ExecutiveType"].ToString();
                obj.Status = Convert.ToBoolean(dr["Status"]);
                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                if (dr["ModifiedDate"] != DBNull.Value)
                {
                    obj.ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"]);
                }
            }

            dr.Close();
            conn.Close();

            return obj;
        }
        public bool UpdateExecutive(Executive obj)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = @"UPDATE Executives
                   SET
                       DepartmentId=@DepartmentId,
                       FullName=@FullName,
                       Email=@Email,
                       MobileNo=@MobileNo,
                       Username=@Username,
                       Password=@Password,
                       ExecutiveType=@ExecutiveType,
                       Status=@Status,
                       ModifiedDate=@ModifiedDate
                   WHERE ExecutiveId=@ExecutiveId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@DepartmentId", obj.DepartmentId);
            cmd.Parameters.AddWithValue("@FullName", obj.FullName);
            cmd.Parameters.AddWithValue("@Email", obj.Email);
            cmd.Parameters.AddWithValue("@MobileNo", obj.MobileNo);
            cmd.Parameters.AddWithValue("@Username", obj.Username);
            cmd.Parameters.AddWithValue("@Password", obj.Password);
            cmd.Parameters.AddWithValue("@ExecutiveType", obj.ExecutiveType);
            cmd.Parameters.AddWithValue("@Status", obj.Status);
            cmd.Parameters.AddWithValue("@ModifiedDate", obj.ModifiedDate);
            cmd.Parameters.AddWithValue("@ExecutiveId", obj.ExecutiveId);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }
        public List<Executive> GetExecutivesByDepartmentId(int departmentId)
        {
            List<Executive> list = new List<Executive>();

            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT * FROM Executives WHERE DepartmentId = @DepartmentId AND Status = 1 AND ExecutiveType != 'CEO'";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@DepartmentId", departmentId);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Executive obj = new Executive();

                obj.ExecutiveId = Convert.ToInt32(dr["ExecutiveId"]);
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                obj.ExecutiveCode = dr["ExecutiveCode"].ToString();
                obj.FullName = dr["FullName"].ToString();
                obj.Email = dr["Email"].ToString();
                obj.MobileNo = dr["MobileNo"].ToString();
                obj.Username = dr["Username"].ToString();
                obj.Password = dr["Password"].ToString();
                obj.ExecutiveType = dr["ExecutiveType"].ToString();
                obj.Status = Convert.ToBoolean(dr["Status"]);
                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                if (dr["ModifiedDate"] != DBNull.Value)
                {
                    obj.ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"]);
                }

                list.Add(obj);
            }

            dr.Close();
            conn.Close();

            return list;
        }

        public Executive ExecutiveLogin(Login obj)
        {
            Executive executive = null;

            SqlConnection conn = new SqlConnection(cs);

            string qry = @"SELECT * FROM Executives
                   WHERE Username = @Username
                   AND Password = @Password
                   AND Status = 1";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@Username", obj.Username);
            cmd.Parameters.AddWithValue("@Password", obj.Password);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                executive = new Executive();

                executive.ExecutiveId = Convert.ToInt32(dr["ExecutiveId"]);
                executive.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                executive.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                executive.ExecutiveCode = dr["ExecutiveCode"].ToString();
                executive.FullName = dr["FullName"].ToString();
                executive.Email = dr["Email"].ToString();
                executive.MobileNo = dr["MobileNo"].ToString();
                executive.Username = dr["Username"].ToString();
                executive.Password = dr["Password"].ToString();
                executive.ExecutiveType = dr["ExecutiveType"].ToString();
                executive.Status = Convert.ToBoolean(dr["Status"]);
                executive.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                if (dr["ModifiedDate"] != DBNull.Value)
                {
                    executive.ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"]);
                }
            }

            dr.Close();
            conn.Close();

            return executive;
        }
    }
}
using EMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace EMS.DAL
{
    public class DepartmentDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["EMS"].ConnectionString;

        public bool IsDepartmentExists(int companyId, string departmentName)
        {
            SqlConnection conn=new SqlConnection(cs);

            string qry = @"SELECT COUNT(*)
                               FROM Departments
                               WHERE CompanyId = @CompanyId
                               AND DepartmentName = @DepartmentName";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@CompanyId", companyId);
            cmd.Parameters.AddWithValue("@DepartmentName", departmentName);

            conn.Open();

            int count=Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            if (count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string GenerateDepartmentCode()
        {
            SqlConnection conn=new SqlConnection(cs);

            string qry = "SELECT ISNULL(MAX(DepartmentId),0)+1 FROM Departments";

            SqlCommand cmd= new SqlCommand(qry, conn);

            conn.Open();
            int nextId=Convert.ToInt32(cmd.ExecuteScalar());
            conn.Close();

            return "DEP"+nextId.ToString("000");
        }

        
        public bool AddDepartment(Department obj)
        {
            try
            {
                SqlConnection conn = new SqlConnection(cs);

                string qry = @"INSERT INTO Departments
                       (
                            CompanyId,
                            DepartmentName,
                            DepartmentCode,
                            Description,
                            Status,
                            CreatedDate,
                            ModifiedDate
                       )
                       VALUES
                       (
                            @CompanyId,
                            @DepartmentName,
                            @DepartmentCode,
                            @Description,
                            @Status,
                            @CreatedDate,
                            @ModifiedDate
                       )";

                SqlCommand cmd = new SqlCommand(qry, conn);

                cmd.Parameters.AddWithValue("@CompanyId", obj.CompanyId);
                cmd.Parameters.AddWithValue("@DepartmentName", obj.DepartmentName);
                cmd.Parameters.AddWithValue("@DepartmentCode", obj.DepartmentCode);
                if (obj.Description == null)
                {
                    cmd.Parameters.AddWithValue("@Description", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Description", obj.Description);
                }
                cmd.Parameters.AddWithValue("@Status", obj.Status);
                cmd.Parameters.AddWithValue("@CreatedDate", obj.CreatedDate);
                cmd.Parameters.AddWithValue("@ModifiedDate", obj.ModifiedDate);

                conn.Open();

                int result = cmd.ExecuteNonQuery();

                conn.Close();

                if (result > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Department> GetDepartmentsByCompanyId(int companyId)
        {
            List<Department> list = new List<Department>();

            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT * FROM Departments WHERE CompanyId = @CompanyId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Department obj = new Department();

                obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.DepartmentName = dr["DepartmentName"].ToString();
                obj.DepartmentCode = dr["DepartmentCode"].ToString();
                obj.Description = dr["Description"].ToString();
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

        
        public Department GetDepartmentById(int departmentId)
        {
            Department obj = new Department();

            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT * FROM Departments WHERE DepartmentId = @DepartmentId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@DepartmentId", departmentId);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.DepartmentName = dr["DepartmentName"].ToString();
                obj.DepartmentCode = dr["DepartmentCode"].ToString();
                obj.Description = dr["Description"].ToString();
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
        public bool UpdateDepartment(Department obj)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = @"UPDATE Departments
                   SET
                       DepartmentName = @DepartmentName,
                       Description = @Description,
                       Status = @Status,
                       ModifiedDate = @ModifiedDate
                   WHERE DepartmentId = @DepartmentId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@DepartmentName", obj.DepartmentName);

            if (obj.Description == null)
            {
                cmd.Parameters.AddWithValue("@Description", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@Description", obj.Description);
            }

            cmd.Parameters.AddWithValue("@Status", obj.Status);
            cmd.Parameters.AddWithValue("@ModifiedDate", obj.ModifiedDate);
            cmd.Parameters.AddWithValue("@DepartmentId", obj.DepartmentId);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            if (result > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
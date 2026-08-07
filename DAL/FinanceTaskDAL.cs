using EMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace EMS.DAL
{
    public class FinanceTaskDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["EMS"].ConnectionString;

        public bool AddTask(FinanceTask obj)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"INSERT INTO FinanceTasks 
                          (CompanyId, Title, Description, FinanceRole, AssignedToEmployeeId, Status, DueDate, CreatedDate, ModifiedDate) 
                          VALUES 
                          (@CompanyId, @Title, @Description, @FinanceRole, @AssignedToEmployeeId, @Status, @DueDate, @CreatedDate, @ModifiedDate)";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@CompanyId", obj.CompanyId);
            cmd.Parameters.AddWithValue("@Title", obj.Title);
            cmd.Parameters.AddWithValue("@Description", (object)obj.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FinanceRole", obj.FinanceRole);
            cmd.Parameters.AddWithValue("@AssignedToEmployeeId", obj.AssignedToEmployeeId);
            cmd.Parameters.AddWithValue("@Status", "Pending");
            cmd.Parameters.AddWithValue("@DueDate", obj.DueDate);
            cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public List<FinanceTask> GetTasksByCompanyId(int companyId)
        {
            List<FinanceTask> list = new List<FinanceTask>();
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"SELECT T.*, E.FirstName, E.LastName 
                           FROM FinanceTasks T
                           INNER JOIN Employees E ON T.AssignedToEmployeeId = E.EmployeeId
                           WHERE T.CompanyId = @CompanyId 
                           ORDER BY T.DueDate ASC";
            
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new FinanceTask
                {
                    TaskId = Convert.ToInt32(dr["TaskId"]),
                    CompanyId = Convert.ToInt32(dr["CompanyId"]),
                    Title = dr["Title"].ToString(),
                    Description = dr["Description"].ToString(),
                    FinanceRole = dr["FinanceRole"].ToString(),
                    AssignedToEmployeeId = Convert.ToInt32(dr["AssignedToEmployeeId"]),
                    Status = dr["Status"].ToString(),
                    DueDate = Convert.ToDateTime(dr["DueDate"]),
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"]),
                    AssignedToEmployeeName = dr["FirstName"].ToString() + " " + dr["LastName"].ToString()
                });
            }
            dr.Close();
            conn.Close();
            return list;
        }

        public List<FinanceTask> GetTasksByEmployeeId(int employeeId)
        {
            List<FinanceTask> list = new List<FinanceTask>();
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"SELECT T.*, E.FirstName, E.LastName 
                           FROM FinanceTasks T
                           INNER JOIN Employees E ON T.AssignedToEmployeeId = E.EmployeeId
                           WHERE T.AssignedToEmployeeId = @EmployeeId 
                           ORDER BY T.DueDate ASC";
            
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new FinanceTask
                {
                    TaskId = Convert.ToInt32(dr["TaskId"]),
                    CompanyId = Convert.ToInt32(dr["CompanyId"]),
                    Title = dr["Title"].ToString(),
                    Description = dr["Description"].ToString(),
                    FinanceRole = dr["FinanceRole"].ToString(),
                    AssignedToEmployeeId = Convert.ToInt32(dr["AssignedToEmployeeId"]),
                    Status = dr["Status"].ToString(),
                    DueDate = Convert.ToDateTime(dr["DueDate"]),
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"]),
                    AssignedToEmployeeName = dr["FirstName"].ToString() + " " + dr["LastName"].ToString()
                });
            }
            dr.Close();
            conn.Close();
            return list;
        }

        public FinanceTask GetTaskById(int taskId)
        {
            FinanceTask obj = new FinanceTask();
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"SELECT T.*, E.FirstName, E.LastName 
                           FROM FinanceTasks T
                           INNER JOIN Employees E ON T.AssignedToEmployeeId = E.EmployeeId
                           WHERE T.TaskId = @TaskId";
            
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@TaskId", taskId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                obj.TaskId = Convert.ToInt32(dr["TaskId"]);
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.Title = dr["Title"].ToString();
                obj.Description = dr["Description"].ToString();
                obj.FinanceRole = dr["FinanceRole"].ToString();
                obj.AssignedToEmployeeId = Convert.ToInt32(dr["AssignedToEmployeeId"]);
                obj.Status = dr["Status"].ToString();
                obj.DueDate = Convert.ToDateTime(dr["DueDate"]);
                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);
                obj.AssignedToEmployeeName = dr["FirstName"].ToString() + " " + dr["LastName"].ToString();
            }
            dr.Close();
            conn.Close();
            return obj;
        }

        public bool UpdateTask(FinanceTask obj)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"UPDATE FinanceTasks SET 
                           Title=@Title, 
                           Description=@Description, 
                           FinanceRole=@FinanceRole, 
                           AssignedToEmployeeId=@AssignedToEmployeeId, 
                           DueDate=@DueDate, 
                           ModifiedDate=@ModifiedDate 
                           WHERE TaskId=@TaskId";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@TaskId", obj.TaskId);
            cmd.Parameters.AddWithValue("@Title", obj.Title);
            cmd.Parameters.AddWithValue("@Description", (object)obj.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FinanceRole", obj.FinanceRole);
            cmd.Parameters.AddWithValue("@AssignedToEmployeeId", obj.AssignedToEmployeeId);
            cmd.Parameters.AddWithValue("@DueDate", obj.DueDate);
            cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool UpdateTaskStatus(int taskId, string status)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"UPDATE FinanceTasks SET 
                           Status=@Status, 
                           ModifiedDate=@ModifiedDate 
                           WHERE TaskId=@TaskId";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@TaskId", taskId);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool DeleteTask(int taskId)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = "DELETE FROM FinanceTasks WHERE TaskId=@TaskId";
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@TaskId", taskId);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }
    }
}

using EMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace EMS.DAL
{
    public class ProjectDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["EMS"].ConnectionString;

        public bool AddProject(Project obj)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"INSERT INTO Projects 
                          (CompanyId, ProjectName, Description, StartDate, EndDate, Status, CreatedDate, ModifiedDate) 
                          VALUES 
                          (@CompanyId, @ProjectName, @Description, @StartDate, @EndDate, @Status, @CreatedDate, @ModifiedDate)";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@CompanyId", obj.CompanyId);
            cmd.Parameters.AddWithValue("@ProjectName", obj.ProjectName);
            cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(obj.Description) ? (object)DBNull.Value : obj.Description);
            cmd.Parameters.AddWithValue("@StartDate", obj.StartDate);
            cmd.Parameters.AddWithValue("@EndDate", obj.EndDate);
            cmd.Parameters.AddWithValue("@Status", string.IsNullOrEmpty(obj.Status) ? "Active" : obj.Status);
            cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public List<Project> GetProjectsByCompanyId(int companyId)
        {
            List<Project> list = new List<Project>();
            SqlConnection conn = new SqlConnection(cs);
            string qry = "SELECT * FROM Projects WHERE CompanyId=@CompanyId ORDER BY CreatedDate DESC";
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Project
                {
                    ProjectId = Convert.ToInt32(dr["ProjectId"]),
                    CompanyId = Convert.ToInt32(dr["CompanyId"]),
                    ProjectName = dr["ProjectName"].ToString(),
                    Description = dr["Description"] != DBNull.Value ? dr["Description"].ToString() : "",
                    StartDate = Convert.ToDateTime(dr["StartDate"]),
                    EndDate = Convert.ToDateTime(dr["EndDate"]),
                    Status = dr["Status"].ToString(),
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                });
            }
            dr.Close();
            conn.Close();
            return list;
        }

        public Project GetProjectById(int projectId)
        {
            Project obj = new Project();
            SqlConnection conn = new SqlConnection(cs);
            string qry = "SELECT * FROM Projects WHERE ProjectId=@ProjectId";
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                obj.ProjectId = Convert.ToInt32(dr["ProjectId"]);
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.ProjectName = dr["ProjectName"].ToString();
                obj.Description = dr["Description"] != DBNull.Value ? dr["Description"].ToString() : "";
                obj.StartDate = Convert.ToDateTime(dr["StartDate"]);
                obj.EndDate = Convert.ToDateTime(dr["EndDate"]);
                obj.Status = dr["Status"].ToString();
                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);
            }
            dr.Close();
            conn.Close();
            return obj;
        }

        public bool UpdateProject(Project obj)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"UPDATE Projects SET 
                           ProjectName=@ProjectName, 
                           Description=@Description, 
                           StartDate=@StartDate, 
                           EndDate=@EndDate, 
                           Status=@Status, 
                           ModifiedDate=@ModifiedDate 
                           WHERE ProjectId=@ProjectId";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@ProjectId", obj.ProjectId);
            cmd.Parameters.AddWithValue("@ProjectName", obj.ProjectName);
            cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(obj.Description) ? (object)DBNull.Value : obj.Description);
            cmd.Parameters.AddWithValue("@StartDate", obj.StartDate);
            cmd.Parameters.AddWithValue("@EndDate", obj.EndDate);
            cmd.Parameters.AddWithValue("@Status", obj.Status);
            cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool DeleteProject(int projectId)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = "DELETE FROM Projects WHERE ProjectId=@ProjectId";
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@ProjectId", projectId);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }
    }
}

using EMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace EMS.DAL
{
    public class ProjectAssignmentDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["EMS"].ConnectionString;

        public bool AddAssignment(ProjectAssignment obj)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"INSERT INTO ProjectAssignments 
                          (ProjectId, EmployeeId, Role, AssignedDate) 
                          VALUES 
                          (@ProjectId, @EmployeeId, @Role, @AssignedDate)";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@ProjectId", obj.ProjectId);
            cmd.Parameters.AddWithValue("@EmployeeId", obj.EmployeeId);
            cmd.Parameters.AddWithValue("@Role", obj.Role);
            cmd.Parameters.AddWithValue("@AssignedDate", DateTime.Now);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public List<ProjectAssignment> GetAssignmentsByCompanyId(int companyId)
        {
            List<ProjectAssignment> list = new List<ProjectAssignment>();
            SqlConnection conn = new SqlConnection(cs);
            
            string qry = @"SELECT PA.AssignmentId, PA.ProjectId, PA.EmployeeId, PA.Role, PA.AssignedDate, 
                                  P.ProjectName, E.FirstName, E.LastName, E.EmployeeCode
                           FROM ProjectAssignments PA
                           INNER JOIN Projects P ON PA.ProjectId = P.ProjectId
                           INNER JOIN Employees E ON PA.EmployeeId = E.EmployeeId
                           WHERE P.CompanyId = @CompanyId
                           ORDER BY PA.AssignedDate DESC";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new ProjectAssignment
                {
                    AssignmentId = Convert.ToInt32(dr["AssignmentId"]),
                    ProjectId = Convert.ToInt32(dr["ProjectId"]),
                    EmployeeId = Convert.ToInt32(dr["EmployeeId"]),
                    Role = dr["Role"].ToString(),
                    AssignedDate = Convert.ToDateTime(dr["AssignedDate"]),
                    ProjectName = dr["ProjectName"].ToString(),
                    EmployeeName = dr["FirstName"].ToString() + " " + dr["LastName"].ToString(),
                    EmployeeCode = dr["EmployeeCode"].ToString()
                });
            }
            dr.Close();
            conn.Close();
            return list;
        }

        public List<ProjectAssignment> GetAssignmentsByEmployeeId(int employeeId)
        {
            List<ProjectAssignment> list = new List<ProjectAssignment>();
            SqlConnection conn = new SqlConnection(cs);
            
            string qry = @"SELECT PA.AssignmentId, PA.ProjectId, PA.EmployeeId, PA.Role, PA.AssignedDate, 
                                  P.ProjectName, P.StartDate, P.EndDate, P.Status, P.Description
                           FROM ProjectAssignments PA
                           INNER JOIN Projects P ON PA.ProjectId = P.ProjectId
                           WHERE PA.EmployeeId = @EmployeeId
                           ORDER BY PA.AssignedDate DESC";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new ProjectAssignment
                {
                    AssignmentId = Convert.ToInt32(dr["AssignmentId"]),
                    ProjectId = Convert.ToInt32(dr["ProjectId"]),
                    EmployeeId = Convert.ToInt32(dr["EmployeeId"]),
                    Role = dr["Role"].ToString(),
                    AssignedDate = Convert.ToDateTime(dr["AssignedDate"]),
                    ProjectName = dr["ProjectName"].ToString(),
                    ProjectStatus = dr["Status"].ToString(),
                    ProjectStartDate = dr["StartDate"] != DBNull.Value ? Convert.ToDateTime(dr["StartDate"]) : (DateTime?)null,
                    ProjectEndDate = dr["EndDate"] != DBNull.Value ? Convert.ToDateTime(dr["EndDate"]) : (DateTime?)null,
                    ProjectDescription = dr["Description"] != DBNull.Value ? dr["Description"].ToString() : ""
                });
            }
            dr.Close();
            conn.Close();
            return list;
        }

        public bool DeleteAssignment(int assignmentId)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = "DELETE FROM ProjectAssignments WHERE AssignmentId=@AssignmentId";
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@AssignmentId", assignmentId);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }
    }
}

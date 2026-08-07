using EMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace EMS.DAL
{
    public class LeaveDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["EMS"].ConnectionString;
        public bool AddLeave(Leave obj)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = @"INSERT INTO Leaves
                  (EmployeeId, LeaveType, FromDate, ToDate, TotalDays,
                   Reason, Status, ApprovedBy, ApprovedDate,
                   CreatedDate, ModifiedDate)
                   VALUES
                  (@EmployeeId, @LeaveType, @FromDate, @ToDate, @TotalDays,
                   @Reason, @Status, @ApprovedBy, @ApprovedDate,
                   @CreatedDate, @ModifiedDate)";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@EmployeeId", obj.EmployeeId);
            cmd.Parameters.AddWithValue("@LeaveType", obj.LeaveType);
            cmd.Parameters.AddWithValue("@FromDate", obj.FromDate);
            cmd.Parameters.AddWithValue("@ToDate", obj.ToDate);
            cmd.Parameters.AddWithValue("@TotalDays", obj.TotalDays);
            cmd.Parameters.AddWithValue("@Reason", obj.Reason);
            cmd.Parameters.AddWithValue("@Status", obj.Status);

            if (obj.ApprovedBy == null)
                cmd.Parameters.AddWithValue("@ApprovedBy", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ApprovedBy", obj.ApprovedBy);

            if (obj.ApprovedDate == null)
                cmd.Parameters.AddWithValue("@ApprovedDate", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ApprovedDate", obj.ApprovedDate);

            cmd.Parameters.AddWithValue("@CreatedDate", obj.CreatedDate);

            if (obj.ModifiedDate == null)
                cmd.Parameters.AddWithValue("@ModifiedDate", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ModifiedDate", obj.ModifiedDate);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

        public List<Leave> GetLeavesByCompanyId(int companyId)
        {
            List<Leave> list = new List<Leave>();

            SqlConnection conn = new SqlConnection(cs);

            string qry = @"SELECT L.*
                   FROM Leaves L
                   INNER JOIN Employees E
                   ON L.EmployeeId = E.EmployeeId
                   WHERE E.CompanyId=@CompanyId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Leave obj = new Leave();

                obj.LeaveId = Convert.ToInt32(dr["LeaveId"]);
                obj.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                obj.LeaveType = dr["LeaveType"].ToString();
                obj.FromDate = Convert.ToDateTime(dr["FromDate"]);
                obj.ToDate = Convert.ToDateTime(dr["ToDate"]);
                obj.TotalDays = Convert.ToInt32(dr["TotalDays"]);
                obj.Reason = dr["Reason"].ToString();
                obj.Status = dr["Status"].ToString();

                if (dr["ApprovedBy"] != DBNull.Value)
                    obj.ApprovedBy = Convert.ToInt32(dr["ApprovedBy"]);

                if (dr["ApprovedDate"] != DBNull.Value)
                    obj.ApprovedDate = Convert.ToDateTime(dr["ApprovedDate"]);

                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                if (dr["ModifiedDate"] != DBNull.Value)
                    obj.ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"]);

                list.Add(obj);
            }

            dr.Close();
            conn.Close();

            return list;
        }

        public List<Leave> GetLeavesByEmployeeId(int employeeId)
        {
            List<Leave> list = new List<Leave>();

            SqlConnection conn = new SqlConnection(cs);

            string qry = @"SELECT *
                   FROM Leaves
                   WHERE EmployeeId=@EmployeeId
                   ORDER BY CreatedDate DESC";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Leave obj = new Leave();

                obj.LeaveId = Convert.ToInt32(dr["LeaveId"]);
                obj.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                obj.LeaveType = dr["LeaveType"].ToString();
                obj.FromDate = Convert.ToDateTime(dr["FromDate"]);
                obj.ToDate = Convert.ToDateTime(dr["ToDate"]);
                obj.TotalDays = Convert.ToInt32(dr["TotalDays"]);
                obj.Reason = dr["Reason"].ToString();
                obj.Status = dr["Status"].ToString();

                if (dr["ApprovedBy"] != DBNull.Value)
                    obj.ApprovedBy = Convert.ToInt32(dr["ApprovedBy"]);

                if (dr["ApprovedDate"] != DBNull.Value)
                    obj.ApprovedDate = Convert.ToDateTime(dr["ApprovedDate"]);

                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                if (dr["ModifiedDate"] != DBNull.Value)
                    obj.ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"]);

                list.Add(obj);
            }

            dr.Close();
            conn.Close();

            return list;
        }

        public Leave GetLeaveById(int leaveId)
        {
            Leave obj = new Leave();

            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT * FROM Leaves WHERE LeaveId=@LeaveId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@LeaveId", leaveId);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj.LeaveId = Convert.ToInt32(dr["LeaveId"]);
                obj.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                obj.LeaveType = dr["LeaveType"].ToString();
                obj.FromDate = Convert.ToDateTime(dr["FromDate"]);
                obj.ToDate = Convert.ToDateTime(dr["ToDate"]);
                obj.TotalDays = Convert.ToInt32(dr["TotalDays"]);
                obj.Reason = dr["Reason"].ToString();
                obj.Status = dr["Status"].ToString();

                if (dr["ApprovedBy"] != DBNull.Value)
                    obj.ApprovedBy = Convert.ToInt32(dr["ApprovedBy"]);

                if (dr["ApprovedDate"] != DBNull.Value)
                    obj.ApprovedDate = Convert.ToDateTime(dr["ApprovedDate"]);

                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                if (dr["ModifiedDate"] != DBNull.Value)
                    obj.ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"]);
            }

            dr.Close();
            conn.Close();

            return obj;
        }

        public bool UpdateLeave(Leave obj)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = @"UPDATE Leaves
                   SET EmployeeId=@EmployeeId,
                       LeaveType=@LeaveType,
                       FromDate=@FromDate,
                       ToDate=@ToDate,
                       TotalDays=@TotalDays,
                       Reason=@Reason,
                       ModifiedDate=@ModifiedDate
                   WHERE LeaveId=@LeaveId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@LeaveId", obj.LeaveId);
            cmd.Parameters.AddWithValue("@EmployeeId", obj.EmployeeId);
            cmd.Parameters.AddWithValue("@LeaveType", obj.LeaveType);
            cmd.Parameters.AddWithValue("@FromDate", obj.FromDate);
            cmd.Parameters.AddWithValue("@ToDate", obj.ToDate);
            cmd.Parameters.AddWithValue("@TotalDays", obj.TotalDays);
            cmd.Parameters.AddWithValue("@Reason", obj.Reason);
            cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }
        public bool ApproveLeave(int leaveId, int executiveId)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = @"UPDATE Leaves
                   SET Status='Approved',
                       ApprovedBy=@ApprovedBy,
                       ApprovedDate=@ApprovedDate,
                       ModifiedDate=@ModifiedDate
                   WHERE LeaveId=@LeaveId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@LeaveId", leaveId);
            cmd.Parameters.AddWithValue("@ApprovedBy", executiveId);
            cmd.Parameters.AddWithValue("@ApprovedDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

        public bool RejectLeave(int leaveId, int executiveId)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = @"UPDATE Leaves
                   SET Status='Rejected',
                       ApprovedBy=@ApprovedBy,
                       ApprovedDate=@ApprovedDate,
                       ModifiedDate=@ModifiedDate
                   WHERE LeaveId=@LeaveId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@LeaveId", leaveId);
            cmd.Parameters.AddWithValue("@ApprovedBy", executiveId);
            cmd.Parameters.AddWithValue("@ApprovedDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

        public bool DeleteLeave(int leaveId)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "DELETE FROM Leaves WHERE LeaveId=@LeaveId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@LeaveId", leaveId);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

    }
}
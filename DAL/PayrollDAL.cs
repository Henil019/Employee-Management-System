using EMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace EMS.DAL
{
    public class PayrollDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["EMS"].ConnectionString;

        public bool AddPayroll(Payroll obj)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"INSERT INTO Payroll 
                          (PayrollCode, CompanyId, EmployeeId, BasicSalary, Bonus, Deduction, NetSalary, SalaryMonth, SalaryYear, PaymentStatus, PaymentDate, CreatedDate, ModifiedDate) 
                          VALUES 
                          (@PayrollCode, @CompanyId, @EmployeeId, @BasicSalary, @Bonus, @Deduction, @NetSalary, @SalaryMonth, @SalaryYear, @PaymentStatus, @PaymentDate, @CreatedDate, @ModifiedDate)";

            // Calculate NetSalary
            obj.NetSalary = obj.BasicSalary + obj.Bonus - obj.Deduction;

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@PayrollCode", obj.PayrollCode);
            cmd.Parameters.AddWithValue("@CompanyId", obj.CompanyId);
            cmd.Parameters.AddWithValue("@EmployeeId", obj.EmployeeId);
            cmd.Parameters.AddWithValue("@BasicSalary", obj.BasicSalary);
            cmd.Parameters.AddWithValue("@Bonus", obj.Bonus);
            cmd.Parameters.AddWithValue("@Deduction", obj.Deduction);
            cmd.Parameters.AddWithValue("@NetSalary", obj.NetSalary);
            cmd.Parameters.AddWithValue("@SalaryMonth", obj.SalaryMonth);
            cmd.Parameters.AddWithValue("@SalaryYear", obj.SalaryYear);
            cmd.Parameters.AddWithValue("@PaymentStatus", "Pending");
            cmd.Parameters.AddWithValue("@PaymentDate", DBNull.Value);
            cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public List<Payroll> GetPayrollsByCompanyId(int companyId)
        {
            List<Payroll> list = new List<Payroll>();
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"SELECT P.*, E.FirstName, E.LastName, E.EmployeeCode 
                           FROM Payroll P
                           INNER JOIN Employees E ON P.EmployeeId = E.EmployeeId
                           WHERE P.CompanyId = @CompanyId 
                           ORDER BY P.CreatedDate DESC";
            
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Payroll
                {
                    PayrollId = Convert.ToInt32(dr["PayrollId"]),
                    PayrollCode = dr["PayrollCode"].ToString(),
                    CompanyId = Convert.ToInt32(dr["CompanyId"]),
                    EmployeeId = Convert.ToInt32(dr["EmployeeId"]),
                    BasicSalary = Convert.ToDecimal(dr["BasicSalary"]),
                    Bonus = Convert.ToDecimal(dr["Bonus"]),
                    Deduction = Convert.ToDecimal(dr["Deduction"]),
                    NetSalary = Convert.ToDecimal(dr["NetSalary"]),
                    SalaryMonth = dr["SalaryMonth"].ToString(),
                    SalaryYear = Convert.ToInt32(dr["SalaryYear"]),
                    PaymentStatus = dr["PaymentStatus"].ToString(),
                    PaymentDate = dr["PaymentDate"] != DBNull.Value ? Convert.ToDateTime(dr["PaymentDate"]) : (DateTime?)null,
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"]),
                    EmployeeName = dr["FirstName"].ToString() + " " + dr["LastName"].ToString(),
                    EmployeeCode = dr["EmployeeCode"].ToString()
                });
            }
            dr.Close();
            conn.Close();
            return list;
        }

        public Payroll GetPayrollById(int payrollId)
        {
            Payroll obj = new Payroll();
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"SELECT P.*, E.FirstName, E.LastName, E.EmployeeCode 
                           FROM Payroll P
                           INNER JOIN Employees E ON P.EmployeeId = E.EmployeeId
                           WHERE P.PayrollId = @PayrollId";
            
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@PayrollId", payrollId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                obj.PayrollId = Convert.ToInt32(dr["PayrollId"]);
                obj.PayrollCode = dr["PayrollCode"].ToString();
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                obj.BasicSalary = Convert.ToDecimal(dr["BasicSalary"]);
                obj.Bonus = Convert.ToDecimal(dr["Bonus"]);
                obj.Deduction = Convert.ToDecimal(dr["Deduction"]);
                obj.NetSalary = Convert.ToDecimal(dr["NetSalary"]);
                obj.SalaryMonth = dr["SalaryMonth"].ToString();
                obj.SalaryYear = Convert.ToInt32(dr["SalaryYear"]);
                obj.PaymentStatus = dr["PaymentStatus"].ToString();
                obj.PaymentDate = dr["PaymentDate"] != DBNull.Value ? Convert.ToDateTime(dr["PaymentDate"]) : (DateTime?)null;
                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);
                obj.EmployeeName = dr["FirstName"].ToString() + " " + dr["LastName"].ToString();
                obj.EmployeeCode = dr["EmployeeCode"].ToString();
            }
            dr.Close();
            conn.Close();
            return obj;
        }

        public List<Payroll> GetPayrollsByEmployeeId(int employeeId)
        {
            List<Payroll> list = new List<Payroll>();
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"SELECT P.*, E.FirstName, E.LastName, E.EmployeeCode 
                           FROM Payroll P
                           INNER JOIN Employees E ON P.EmployeeId = E.EmployeeId
                           WHERE P.EmployeeId = @EmployeeId 
                           ORDER BY P.SalaryYear DESC, P.CreatedDate DESC";
            
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new Payroll
                {
                    PayrollId = Convert.ToInt32(dr["PayrollId"]),
                    PayrollCode = dr["PayrollCode"].ToString(),
                    CompanyId = Convert.ToInt32(dr["CompanyId"]),
                    EmployeeId = Convert.ToInt32(dr["EmployeeId"]),
                    BasicSalary = Convert.ToDecimal(dr["BasicSalary"]),
                    Bonus = Convert.ToDecimal(dr["Bonus"]),
                    Deduction = Convert.ToDecimal(dr["Deduction"]),
                    NetSalary = Convert.ToDecimal(dr["NetSalary"]),
                    SalaryMonth = dr["SalaryMonth"].ToString(),
                    SalaryYear = Convert.ToInt32(dr["SalaryYear"]),
                    PaymentStatus = dr["PaymentStatus"].ToString(),
                    PaymentDate = dr["PaymentDate"] != DBNull.Value ? Convert.ToDateTime(dr["PaymentDate"]) : (DateTime?)null,
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"]),
                    EmployeeName = dr["FirstName"].ToString() + " " + dr["LastName"].ToString(),
                    EmployeeCode = dr["EmployeeCode"].ToString()
                });
            }
            dr.Close();
            conn.Close();
            return list;
        }

        public bool UpdatePayroll(Payroll obj)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"UPDATE Payroll SET 
                           BasicSalary=@BasicSalary, 
                           Bonus=@Bonus, 
                           Deduction=@Deduction, 
                           NetSalary=@NetSalary, 
                           SalaryMonth=@SalaryMonth, 
                           SalaryYear=@SalaryYear, 
                           ModifiedDate=@ModifiedDate 
                           WHERE PayrollId=@PayrollId";

            // Recalculate NetSalary
            obj.NetSalary = obj.BasicSalary + obj.Bonus - obj.Deduction;

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@PayrollId", obj.PayrollId);
            cmd.Parameters.AddWithValue("@BasicSalary", obj.BasicSalary);
            cmd.Parameters.AddWithValue("@Bonus", obj.Bonus);
            cmd.Parameters.AddWithValue("@Deduction", obj.Deduction);
            cmd.Parameters.AddWithValue("@NetSalary", obj.NetSalary);
            cmd.Parameters.AddWithValue("@SalaryMonth", obj.SalaryMonth);
            cmd.Parameters.AddWithValue("@SalaryYear", obj.SalaryYear);
            cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool DeletePayroll(int payrollId)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = "DELETE FROM Payroll WHERE PayrollId=@PayrollId";
            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@PayrollId", payrollId);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool MarkAsPaid(int payrollId)
        {
            SqlConnection conn = new SqlConnection(cs);
            string qry = @"UPDATE Payroll SET 
                           PaymentStatus='Paid', 
                           PaymentDate=@PaymentDate, 
                           ModifiedDate=@ModifiedDate 
                           WHERE PayrollId=@PayrollId";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@PayrollId", payrollId);
            cmd.Parameters.AddWithValue("@PaymentDate", DateTime.Now);
            cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }
    }
}

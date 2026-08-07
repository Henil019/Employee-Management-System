using EMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace EMS.DAL
{
    public class EmployeeDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["EMS"].ConnectionString;
        public bool IsEmployeeExists(Employee obj)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = @"SELECT COUNT(*)
                   FROM Employees
                   WHERE Email = @Email
                   OR MobileNo = @MobileNo";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@Email", obj.Email);
            cmd.Parameters.AddWithValue("@MobileNo", obj.MobileNo);

            conn.Open();

            int count = Convert.ToInt32(cmd.ExecuteScalar());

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

        public bool IsUsernameExists(string username)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT COUNT(*) FROM Employees WHERE Username = @Username";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@Username", username);

            conn.Open();

            int count = Convert.ToInt32(cmd.ExecuteScalar());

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
        public string GenerateEmployeeCode()
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT ISNULL(MAX(EmployeeId),0) + 1 FROM Employees";

            SqlCommand cmd = new SqlCommand(qry, conn);

            conn.Open();

            int nextId = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return "EMP" + nextId.ToString("000");
        }
        public bool AddEmployee(Employee obj)
        {
            try
            {
                SqlConnection conn = new SqlConnection(cs);

                string qry = @"INSERT INTO Employees
                        (
                            CompanyId,
                            DepartmentId,
                            ExecutiveId,
                            EmployeeCode,
                            FirstName,
                            LastName,
                            Email,
                            MobileNo,
                            Username,
                            Password,
                            Gender,
                            DOB,
                            JoiningDate,
                            Designation,
                            Salary,
                            Address,
                            City,
                            State,
                            Country,
                            Pincode,
                           
                            Status,
                            CreatedDate,
                            ModifiedDate
                        )
                        VALUES
                        (
                            @CompanyId,
                            @DepartmentId,
                            @ExecutiveId,
                            @EmployeeCode,
                            @FirstName,
                            @LastName,
                            @Email,
                            @MobileNo,
                            @Username,
                            @Password,
                            @Gender,
                            @DOB,
                            @JoiningDate,
                            @Designation,
                            @Salary,
                            @Address,
                            @City,
                            @State,
                            @Country,
                            @Pincode,
                            
                            @Status,
                            @CreatedDate,
                            @ModifiedDate
                        )";

                SqlCommand cmd = new SqlCommand(qry, conn);

                cmd.Parameters.AddWithValue("@CompanyId", obj.CompanyId);
                cmd.Parameters.AddWithValue("@DepartmentId", obj.DepartmentId);
                cmd.Parameters.AddWithValue("@ExecutiveId", obj.ExecutiveId);
                cmd.Parameters.AddWithValue("@EmployeeCode", obj.EmployeeCode);
                cmd.Parameters.AddWithValue("@FirstName", obj.FirstName);
                cmd.Parameters.AddWithValue("@LastName", obj.LastName);
                cmd.Parameters.AddWithValue("@Email", obj.Email);
                cmd.Parameters.AddWithValue("@MobileNo", obj.MobileNo);
                cmd.Parameters.AddWithValue("@Username", obj.Username);
                cmd.Parameters.AddWithValue("@Password", obj.Password);
                cmd.Parameters.AddWithValue("@Gender", obj.Gender);
                cmd.Parameters.AddWithValue("@DOB", obj.DOB);
                cmd.Parameters.AddWithValue("@JoiningDate", obj.JoiningDate);
                cmd.Parameters.AddWithValue("@Designation", obj.Designation);
                cmd.Parameters.AddWithValue("@Salary", obj.Salary);
                cmd.Parameters.AddWithValue("@Address", obj.Address);
                cmd.Parameters.AddWithValue("@City", obj.City);
                cmd.Parameters.AddWithValue("@State", obj.State);
                cmd.Parameters.AddWithValue("@Country", obj.Country);
                cmd.Parameters.AddWithValue("@Pincode", obj.Pincode);
                //cmd.Parameters.AddWithValue("@ProfilePhoto", obj.ProfilePhoto);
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

        public List<Employee> GetEmployeesByCompanyAndDepartmentName(int companyId, string departmentName)
        {
            List<Employee> list = new List<Employee>();
            SqlConnection conn = new SqlConnection(cs);

            string qry = @"SELECT
                    E.*,
                    D.DepartmentName,
                    Ex.FullName AS ExecutiveName
                   FROM Employees E
                   INNER JOIN Departments D
                        ON E.DepartmentId = D.DepartmentId
                   INNER JOIN Executives Ex
                        ON E.ExecutiveId = Ex.ExecutiveId
                   WHERE E.CompanyId = @CompanyId AND D.DepartmentName = @DepartmentName
                   ORDER BY E.EmployeeId DESC";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@CompanyId", companyId);
            cmd.Parameters.AddWithValue("@DepartmentName", departmentName);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Employee obj = new Employee();

                obj.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                obj.ExecutiveId = Convert.ToInt32(dr["ExecutiveId"]);

                obj.EmployeeCode = dr["EmployeeCode"].ToString();
                obj.FirstName = dr["FirstName"].ToString();
                obj.LastName = dr["LastName"].ToString();
                obj.Email = dr["Email"].ToString();
                obj.MobileNo = dr["MobileNo"].ToString();
                obj.Username = dr["Username"].ToString();
                obj.Password = dr["Password"].ToString();
                obj.Gender = dr["Gender"].ToString();

                obj.DOB = Convert.ToDateTime(dr["DOB"]);
                obj.JoiningDate = Convert.ToDateTime(dr["JoiningDate"]);

                obj.Designation = dr["Designation"].ToString();
                obj.Salary = Convert.ToDecimal(dr["Salary"]);

                obj.Address = dr["Address"].ToString();
                obj.City = dr["City"].ToString();
                obj.State = dr["State"].ToString();
                obj.Country = dr["Country"].ToString();
                obj.Pincode = dr["Pincode"].ToString();

                obj.ProfilePhoto = dr["ProfilePhoto"].ToString();
                obj.Status = Convert.ToBoolean(dr["Status"]);
                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                if (dr["ModifiedDate"] != DBNull.Value)
                {
                    obj.ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"]);
                }

                obj.DepartmentName = dr["DepartmentName"].ToString();
                obj.ExecutiveName = dr["ExecutiveName"].ToString();

                list.Add(obj);
            }

            dr.Close();
            conn.Close();

            return list;
        }

        public List<Employee> GetEmployeesByCompanyId(int companyId)
        {
            List<Employee> list = new List<Employee>();

            SqlConnection conn = new SqlConnection(cs);

            string qry = @"SELECT
                    E.*,
                    D.DepartmentName,
                    Ex.FullName AS ExecutiveName
                   FROM Employees E
                   INNER JOIN Departments D
                        ON E.DepartmentId = D.DepartmentId
                   INNER JOIN Executives Ex
                        ON E.ExecutiveId = Ex.ExecutiveId
                   WHERE E.CompanyId = @CompanyId
                   ORDER BY E.EmployeeId DESC";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                Employee obj = new Employee();

                obj.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                obj.ExecutiveId = Convert.ToInt32(dr["ExecutiveId"]);

                obj.EmployeeCode = dr["EmployeeCode"].ToString();
                obj.FirstName = dr["FirstName"].ToString();
                obj.LastName = dr["LastName"].ToString();
                obj.Email = dr["Email"].ToString();
                obj.MobileNo = dr["MobileNo"].ToString();
                obj.Username = dr["Username"].ToString();
                obj.Password = dr["Password"].ToString();
                obj.Gender = dr["Gender"].ToString();

                obj.DOB = Convert.ToDateTime(dr["DOB"]);
                obj.JoiningDate = Convert.ToDateTime(dr["JoiningDate"]);

                obj.Designation = dr["Designation"].ToString();
                obj.Salary = Convert.ToDecimal(dr["Salary"]);

                obj.Address = dr["Address"].ToString();
                obj.City = dr["City"].ToString();
                obj.State = dr["State"].ToString();
                obj.Country = dr["Country"].ToString();
                obj.Pincode = dr["Pincode"].ToString();

                obj.ProfilePhoto = dr["ProfilePhoto"].ToString();

                obj.Status = Convert.ToBoolean(dr["Status"]);

                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                if (dr["ModifiedDate"] != DBNull.Value)
                {
                    obj.ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"]);
                }

                obj.DepartmentName = dr["DepartmentName"].ToString();
                obj.ExecutiveName = dr["ExecutiveName"].ToString();

                list.Add(obj);
            }

            dr.Close();
            conn.Close();

            return list;
        }
        public Employee GetEmployeeById(int employeeId)
        {
            Employee obj = new Employee();

            SqlConnection conn = new SqlConnection(cs);

            string qry = @"SELECT *
                   FROM Employees
                   WHERE EmployeeId = @EmployeeId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                obj.ExecutiveId = Convert.ToInt32(dr["ExecutiveId"]);

                obj.EmployeeCode = dr["EmployeeCode"].ToString();
                obj.FirstName = dr["FirstName"].ToString();
                obj.LastName = dr["LastName"].ToString();
                obj.Email = dr["Email"].ToString();
                obj.MobileNo = dr["MobileNo"].ToString();
                obj.Username = dr["Username"].ToString();
                obj.Password = dr["Password"].ToString();
                obj.Gender = dr["Gender"].ToString();

                obj.DOB = Convert.ToDateTime(dr["DOB"]);
                obj.JoiningDate = Convert.ToDateTime(dr["JoiningDate"]);

                obj.Designation = dr["Designation"].ToString();
                obj.Salary = Convert.ToDecimal(dr["Salary"]);

                obj.Address = dr["Address"].ToString();
                obj.City = dr["City"].ToString();
                obj.State = dr["State"].ToString();
                obj.Country = dr["Country"].ToString();
                obj.Pincode = dr["Pincode"].ToString();

                obj.ProfilePhoto = dr["ProfilePhoto"].ToString();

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
        public bool UpdateEmployee(Employee obj)
        {
            try
            {
                SqlConnection conn = new SqlConnection(cs);

                string qry = @"UPDATE Employees
                       SET
                            DepartmentId = @DepartmentId,
                            ExecutiveId = @ExecutiveId,
                            FirstName = @FirstName,
                            LastName = @LastName,
                            Email = @Email,
                            MobileNo = @MobileNo,
                            Username = @Username,
                            Password = @Password,
                            Gender = @Gender,
                            DOB = @DOB,
                            JoiningDate = @JoiningDate,
                            Designation = @Designation,
                            Salary = @Salary,
                            Address = @Address,
                            City = @City,
                            State = @State,
                            Country = @Country,
                            Pincode = @Pincode,
                            ProfilePhoto = @ProfilePhoto,
                            Status = @Status,
                            ModifiedDate = @ModifiedDate
                       WHERE EmployeeId = @EmployeeId";

                SqlCommand cmd = new SqlCommand(qry, conn);

                cmd.Parameters.AddWithValue("@EmployeeId", obj.EmployeeId);
                cmd.Parameters.AddWithValue("@DepartmentId", obj.DepartmentId);
                cmd.Parameters.AddWithValue("@ExecutiveId", obj.ExecutiveId);
                cmd.Parameters.AddWithValue("@FirstName", obj.FirstName);
                cmd.Parameters.AddWithValue("@LastName", obj.LastName);
                cmd.Parameters.AddWithValue("@Email", obj.Email);
                cmd.Parameters.AddWithValue("@MobileNo", obj.MobileNo);
                cmd.Parameters.AddWithValue("@Username", obj.Username);
                cmd.Parameters.AddWithValue("@Password", obj.Password);
                cmd.Parameters.AddWithValue("@Gender", obj.Gender);
                cmd.Parameters.AddWithValue("@DOB", obj.DOB);
                cmd.Parameters.AddWithValue("@JoiningDate", obj.JoiningDate);
                cmd.Parameters.AddWithValue("@Designation", obj.Designation);
                cmd.Parameters.AddWithValue("@Salary", obj.Salary);
                cmd.Parameters.AddWithValue("@Address", obj.Address);
                cmd.Parameters.AddWithValue("@City", obj.City);
                cmd.Parameters.AddWithValue("@State", obj.State);
                cmd.Parameters.AddWithValue("@Country", obj.Country);
                cmd.Parameters.AddWithValue("@Pincode", obj.Pincode);
                cmd.Parameters.AddWithValue("@ProfilePhoto", obj.ProfilePhoto);
                cmd.Parameters.AddWithValue("@Status", obj.Status);
                cmd.Parameters.AddWithValue("@ModifiedDate", obj.ModifiedDate);

                conn.Open();

                int result = cmd.ExecuteNonQuery();

                conn.Close();

                return result > 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public bool DeleteEmployee(int employeeId)
        {
            try
            {
                SqlConnection conn = new SqlConnection(cs);

                string qry = @"UPDATE Employees
                       SET
                            Status = 0,
                            ModifiedDate = @ModifiedDate
                       WHERE EmployeeId = @EmployeeId";

                SqlCommand cmd = new SqlCommand(qry, conn);

                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.Now);

                conn.Open();

                int result = cmd.ExecuteNonQuery();

                conn.Close();

                return result > 0;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Employee EmployeeLogin(Employee obj)
        {
            Employee employee = null;

            SqlConnection conn = new SqlConnection(cs);

            string qry = @"SELECT *
                   FROM Employees
                   WHERE Username=@Username
                   AND Password=@Password
                   AND Status=1";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@Username", obj.Username);
            cmd.Parameters.AddWithValue("@Password", obj.Password);

            conn.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                employee = new Employee();

                employee.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                employee.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                employee.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                employee.ExecutiveId = Convert.ToInt32(dr["ExecutiveId"]);

                employee.EmployeeCode = dr["EmployeeCode"].ToString();
                employee.FirstName = dr["FirstName"].ToString();
                employee.Email = dr["Email"].ToString();
                employee.MobileNo = dr["MobileNo"].ToString();

                employee.Username = dr["Username"].ToString();
                employee.Password = dr["Password"].ToString();

                employee.Status = Convert.ToBoolean(dr["Status"]);
            }

            dr.Close();

            conn.Close();

            return employee;
        }
        public Employee GetEmployeeProfile(int employeeId)
        {
            return GetEmployeeById(employeeId);
        }

        public bool UpdateEmployeeProfile(Employee obj)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = @"UPDATE Employees
                   SET FirstName=@FirstName,
                       Email=@Email,
                       MobileNo=@MobileNo,
                       Address=@Address
                   WHERE EmployeeId=@EmployeeId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@EmployeeId", obj.EmployeeId);
            cmd.Parameters.AddWithValue("@FullName", obj.FirstName);
            cmd.Parameters.AddWithValue("@Email", obj.Email);
            cmd.Parameters.AddWithValue("@MobileNo", obj.MobileNo);
            cmd.Parameters.AddWithValue("@Address", obj.Address);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

        public bool ChangePassword(int employeeId, string password)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = @"UPDATE Employees
                   SET Password=@Password
                   WHERE EmployeeId=@EmployeeId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
            cmd.Parameters.AddWithValue("@Password", password);

            conn.Open();

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result > 0;
        }

        public List<Employee> GetITEmployeesByCompanyId(int companyId)
        {
            List<Employee> list = new List<Employee>();
            SqlConnection conn = new SqlConnection(cs);

            // Fetch employees linked to an IT department. We can join with Departments table where DepartmentName like '%IT%' or '%Technology%'
            string qry = @"SELECT E.* 
                           FROM Employees E
                           INNER JOIN Departments D ON E.DepartmentId = D.DepartmentId
                           WHERE E.CompanyId = @CompanyId 
                           AND (D.DepartmentName LIKE '%IT%' OR D.DepartmentName LIKE '%Technology%')
                           ORDER BY E.FirstName, E.LastName";

            SqlCommand cmd = new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@CompanyId", companyId);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Employee obj = new Employee();
                obj.EmployeeId = Convert.ToInt32(dr["EmployeeId"]);
                obj.CompanyId = Convert.ToInt32(dr["CompanyId"]);
                obj.DepartmentId = Convert.ToInt32(dr["DepartmentId"]);
                obj.ExecutiveId = Convert.ToInt32(dr["ExecutiveId"]);
                obj.FirstName = dr["FirstName"].ToString();
                obj.LastName = dr["LastName"].ToString();
                obj.EmployeeCode = dr["EmployeeCode"].ToString();
                // other fields are not strictly necessary for dropdowns, but we can populate them if needed
                list.Add(obj);
            }
            dr.Close();
            conn.Close();

            return list;
        }
    }
}
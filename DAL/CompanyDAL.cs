using EMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.Mvc;

namespace EMS.DAL
{
    public class CompanyDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["EMS"].ConnectionString;

        public bool IsCompanyExists(int userId)
        {
            SqlConnection conn=new SqlConnection(cs);
            string qry = "SELECT COUNT(*) FROM Companies WHERE UserId = @UserId";
            SqlCommand cmd=new SqlCommand(qry, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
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

        public bool RegisterCompany(Company obj)
        {
            try
            {
                SqlConnection conn = new SqlConnection(cs);

                string qry = @"INSERT INTO Companies
                            (
                                UserId,
                                CompanyName,
                                CompanyCode,
                                Email,
                                Phone,
                                Website,
                                GSTNumber,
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
                                @UserId,
                                @CompanyName,
                                @CompanyCode,
                                @Email,
                                @Phone,
                                @Website,
                                @GSTNumber,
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
                cmd.Parameters.AddWithValue("@UserId", obj.UserId);
                cmd.Parameters.AddWithValue("@CompanyName", obj.CompanyName);
                cmd.Parameters.AddWithValue("@CompanyCode", obj.CompanyCode);
                cmd.Parameters.AddWithValue("@Email", obj.Email);
                cmd.Parameters.AddWithValue("@Phone", obj.Phone);
                cmd.Parameters.AddWithValue("@Website", obj.Website);
                cmd.Parameters.AddWithValue("@GSTNumber", obj.GSTNumber);
                cmd.Parameters.AddWithValue("@Address", obj.Address);
                cmd.Parameters.AddWithValue("@City", obj.City);
                cmd.Parameters.AddWithValue("@State", obj.State);
                cmd.Parameters.AddWithValue("@Country", obj.Country);
                cmd.Parameters.AddWithValue("@Pincode", obj.Pincode);
                //cmd.Parameters.AddWithValue("@Logo", obj.Logo);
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
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
            
        public string GenerateCompanyCode()
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT ISNULL(MAX(CompanyId),0)+1 FROM Companies";

            SqlCommand cmd = new SqlCommand(qry, conn);

            conn.Open();

            int nextId = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return "COMP" + nextId.ToString("000");
        }

        public Company GetCompanyBYUserId(int userId)
        {
            Company obj=new Company();

            SqlConnection conn=new SqlConnection(cs);
            string qry = "SELECT * FROM Companies WHERE UserId=@UserId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();
            SqlDataReader drd=cmd.ExecuteReader();

            if (drd.Read())
            {

                obj.CompanyId = Convert.ToInt32(drd["CompanyId"]);
                obj.UserId = Convert.ToInt32(drd["UserId"]);
                obj.CompanyName = drd["CompanyName"].ToString();
                obj.CompanyCode = drd["CompanyCode"].ToString();
                obj.Email = drd["Email"].ToString();
                obj.Phone = drd["Phone"].ToString();
                obj.Website = drd["Website"].ToString();
                obj.GSTNumber = drd["GSTNumber"].ToString();
                obj.Address = drd["Address"].ToString();
                obj.City = drd["City"].ToString();
                obj.State = drd["State"].ToString();
                obj.Country = drd["Country"].ToString();
                obj.Pincode = drd["Pincode"].ToString();
                obj.Logo = drd["Logo"].ToString();
                obj.Status = Convert.ToBoolean(drd["Status"]);
                obj.CreatedDate = Convert.ToDateTime(drd["CreatedDate"]);

                if (drd["ModifiedDate"] != DBNull.Value)
                {
                    obj.ModifiedDate = Convert.ToDateTime(drd["ModifiedDate"]);
                }
            }
            drd.Close();
            conn.Close();

            return obj;
        }
        public int GetCompanyIdByUserId(int userId)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT CompanyId FROM Companies WHERE UserId = @UserId";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@UserId", userId);

            conn.Open();

            int companyId = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();

            return companyId;
        }
        public bool UpdateCompany(Company obj)
        {
            try
            {
                SqlConnection conn = new SqlConnection(cs);

                string qry = @"UPDATE Companies
                       SET
                            CompanyName = @CompanyName,
                            Email = @Email,
                            Phone = @Phone,
                            Website = @Website,
                            GSTNumber = @GSTNumber,
                            Address = @Address,
                            City = @City,
                            State = @State,
                            Country = @Country,
                            Pincode = @Pincode,
                           
                            Status = @Status,
                            ModifiedDate = @ModifiedDate
                       WHERE CompanyId = @CompanyId";

                SqlCommand cmd = new SqlCommand(qry, conn);

                cmd.Parameters.AddWithValue("@CompanyName", obj.CompanyName);
                cmd.Parameters.AddWithValue("@Email", obj.Email);
                cmd.Parameters.AddWithValue("@Phone", obj.Phone);
                cmd.Parameters.AddWithValue("@Website", obj.Website);
                cmd.Parameters.AddWithValue("@GSTNumber", obj.GSTNumber);
                cmd.Parameters.AddWithValue("@Address", obj.Address);
                cmd.Parameters.AddWithValue("@City", obj.City);
                cmd.Parameters.AddWithValue("@State", obj.State);
                cmd.Parameters.AddWithValue("@Country", obj.Country);
                cmd.Parameters.AddWithValue("@Pincode", obj.Pincode);
                //cmd.Parameters.AddWithValue("@Logo", obj.Logo);
                cmd.Parameters.AddWithValue("@Status", obj.Status);
                cmd.Parameters.AddWithValue("@ModifiedDate", obj.ModifiedDate);
                cmd.Parameters.AddWithValue("@CompanyId", obj.CompanyId);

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
    }
}
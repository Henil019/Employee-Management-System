using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using EMS.Models;


namespace EMS.DAL
{
    public class UserDAL
    {
        string cs = ConfigurationManager.ConnectionStrings["EMS"].ConnectionString;

        public bool RegisterUser(User obj)
        {
            SqlConnection conn=new SqlConnection(cs);
            string qry = @"insert into Users
                (
                        FullName,
                        Email,
                        MobileNo,
                        Username,
                        Password,
                        Status
                )
                Values(@FullName,
                        @Email,
                        @MobileNo,
                        @Username,
                        @Password,
                        @Status
                )";
            SqlCommand cmd=new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@FullName", obj.FullName);
            cmd.Parameters.AddWithValue("@Email", obj.Email);
            cmd.Parameters.AddWithValue("@MobileNo", obj.MobileNo);
            cmd.Parameters.AddWithValue("@Username", obj.Username);
            cmd.Parameters.AddWithValue("@Password", obj.Password);
            cmd.Parameters.AddWithValue("@Status", true);

            conn.Open();

            int i =cmd.ExecuteNonQuery();

            conn.Close();

            if (i > 0)
            {
                return true;

            }
            else return false;
        }

        public bool IsEmailExists(string email)
        {
            SqlConnection conn = new SqlConnection(cs);

            string qry = "SELECT COUNT(*) FROM Users WHERE Email=@Email";

            SqlCommand cmd = new SqlCommand(qry, conn);

            cmd.Parameters.AddWithValue("@Email", email);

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

            string qry = "SELECT COUNT(*) FROM Users WHERE Username=@Username";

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
        public User Login(Login obj)
        {
            User user = null;

            SqlConnection conn = new SqlConnection(cs);

            string qry = @"SELECT 
                    UserId,
                    FullName,
                    Email,
                    MobileNo,
                    Username,
                    Password,
                    Status,
                    CreatedDate,
                    ModifiedDate
                   FROM Users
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
                user = new User();

                user.UserId = Convert.ToInt32(dr["UserId"]);

                user.FullName = dr["FullName"].ToString();

                user.Email = dr["Email"].ToString();

                user.MobileNo = dr["MobileNo"].ToString();

                user.Username = dr["Username"].ToString();

                user.Password = dr["Password"].ToString();

                user.Status = Convert.ToBoolean(dr["Status"]);

                user.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                if (dr["ModifiedDate"] != DBNull.Value)
                {
                    user.ModifiedDate = Convert.ToDateTime(dr["ModifiedDate"]);
                }
            }

            conn.Close();

            return user;
        }

    }
}
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Data;

namespace VistaraAirways.Models
{
    public class AdminRepository
    {
        public bool AdminCheck(string tusername,string tpassword)
        {
            string constr = ConfigurationManager.ConnectionStrings["con1"].ToString();
            bool flag = false;
            SqlConnection con =new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_adminn", con);
            cmd.CommandType =CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@username", tusername);
            cmd.Parameters.AddWithValue("@password", tpassword);
            flag = Convert.ToBoolean(cmd.ExecuteScalar());
            con.Close();
            return flag;
        }
        public bool EmpCheck(string tusername, string tpassword)
        {
            string constr = ConfigurationManager.ConnectionStrings["con1"].ToString();
            bool flag = false;
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_login", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@username", tusername);
            cmd.Parameters.AddWithValue("@password", tpassword);
            flag = Convert.ToBoolean(cmd.ExecuteScalar());
            con.Close();
            return flag;
        }
        public void addemp(empmodel obj)
        {
            string constr = ConfigurationManager.ConnectionStrings["con1"].ToString();
      
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("employee11", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@username", obj.Username);
            cmd.Parameters.AddWithValue("@password", obj.Password);
            cmd.ExecuteNonQuery();  
            con.Close();    
        }
    }
}
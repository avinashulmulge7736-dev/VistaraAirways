using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using VistaraAirways.Models;

namespace VistaraAirways.Models
{

    public class BookingRepository
    {
        private readonly string connectionString;

        public BookingRepository()
        {
            connectionString = ConfigurationManager.ConnectionStrings["con1"].ConnectionString;
        }

        public int GetFcodeByFname(string fname)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetFcodeByFname", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Fname", fname);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void InsertBooking(Booking booking)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("InsertBooking", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FlyDate", booking.FlyDate);
                cmd.Parameters.AddWithValue("@Pass_Name", booking.Pass_Name);
                cmd.Parameters.AddWithValue("@Addr", booking.Addr);
                cmd.Parameters.AddWithValue("@Phone", booking.Phone);
                cmd.Parameters.AddWithValue("@Class", booking.Class);
                cmd.Parameters.AddWithValue("@SeatNo", booking.SeatNo);
                cmd.Parameters.AddWithValue("@CrdtNo", booking.CrdtNo);
                cmd.Parameters.AddWithValue("@Fare", booking.Fare);
                cmd.Parameters.AddWithValue("@FCode", booking.FCode);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
       



        


        public List<string> GetAllFlightNames()
        {
            var flightNames = new List<string>();
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("GetAllFlightNames", con))
            {
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        flightNames.Add(reader.GetString(0));
                    }
                }
            }
            return flightNames;
        }
        public bool DeleteBooking(int fcode, string seatNo)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Booking WHERE FCode = @FCode AND SeatNo = @SeatNo";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FCode", fcode);
                cmd.Parameters.AddWithValue("@SeatNo", seatNo);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}
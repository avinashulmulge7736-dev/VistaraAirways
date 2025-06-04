using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace VistaraAirways.Models
{
    public class flightdetailsrepository
    {
        string constr = ConfigurationManager.ConnectionStrings["con1"].ToString();

        public void AddFlight(Flightdetails obj)
        {
            SqlConnection con = new SqlConnection(constr);
            
                SqlCommand cmd = new SqlCommand("spadd", con);
                cmd.CommandType = CommandType.StoredProcedure;

                // Flights table parameters
                cmd.Parameters.AddWithValue("@FCode", obj.FCode);
                cmd.Parameters.AddWithValue("@FName", obj.FName);
                cmd.Parameters.AddWithValue("@Source", obj.Source);
                cmd.Parameters.AddWithValue("@Destination", obj.Destination);
                cmd.Parameters.AddWithValue("@Arrival", obj.Arrival);
                cmd.Parameters.AddWithValue("@Departure", obj.Depature);

                // FlightStatus table parameters
                cmd.Parameters.AddWithValue("@Exe_Seats", obj.Exe_Seats);
                cmd.Parameters.AddWithValue("@Exe_Fare", obj.Exe_Fare);
                cmd.Parameters.AddWithValue("@Eco_Seats", obj.Eco_Seats);
                cmd.Parameters.AddWithValue("@Eco_Fare", obj.Eco_Fare);
                cmd.Parameters.AddWithValue("@Bus_Seats", obj.Bus_Seats);
                cmd.Parameters.AddWithValue("@Bus_Fare", obj.Bus_Fare);

                con.Open();
                cmd.ExecuteNonQuery();
               con.Close();
            
        }
        public List<Flightdetails> GetAllFlights()
        {
            List<Flightdetails> obj = new List<Flightdetails>();

            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("spview", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                con.Open();
                da.Fill(dt);
                con.Close();

                foreach (DataRow dr in dt.Rows)
                {
                    obj.Add(new Flightdetails()
                    {
                        FCode = Convert.ToInt32(dr["FCode"]),
                        FName = Convert.ToString(dr["FName"]),
                        Source = Convert.ToString(dr["Source"]),
                        Destination = Convert.ToString(dr["Destination"]),
                        Arrival = Convert.ToDateTime(dr["Arrival"]),
                        Depature = Convert.ToDateTime(dr["Depature"]),
                        Exe_Seats = Convert.ToInt32(dr["Exe_Seats"]),
                        Exe_Fare = Convert.ToDecimal(dr["Exe_Fare"]),
                        Eco_Seats = Convert.ToInt32(dr["Eco_Seats"]),
                        Eco_Fare = Convert.ToDecimal(dr["Eco_Fare"]),
                        Bus_Seats = Convert.ToInt32(dr["Bus_Seats"]),
                        Bus_Fare = Convert.ToDecimal(dr["Bus_Fare"]),
                    });
                
            }
            return obj;
        }

        public void UpdateFlight(Flightdetails obj)
        {

            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("spupdate", con);
                cmd.CommandType = CommandType.StoredProcedure;

                // Add all parameters
                cmd.Parameters.AddWithValue("@FCode", obj.FCode);
                cmd.Parameters.AddWithValue("@FName", obj.FName);
                cmd.Parameters.AddWithValue("@Source", obj.Source);
                cmd.Parameters.AddWithValue("@Destination", obj.Destination);
                cmd.Parameters.AddWithValue("@Arrival", obj.Arrival);
                cmd.Parameters.AddWithValue("@Departure", obj.Depature);
                cmd.Parameters.AddWithValue("@Exe_Seats", obj.Exe_Seats);
                cmd.Parameters.AddWithValue("@Exe_Fare", obj.Exe_Fare);
                cmd.Parameters.AddWithValue("@Eco_Seats", obj.Eco_Seats);
                cmd.Parameters.AddWithValue("@Eco_Fare", obj.Eco_Fare);
                cmd.Parameters.AddWithValue("@Bus_Seats", obj.Bus_Seats);
                cmd.Parameters.AddWithValue("@Bus_Fare", obj.Bus_Fare);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            
        }
        public void DeleteFlight(int fcode)
        {
            SqlConnection con = new SqlConnection(constr);
            
                SqlCommand cmd = new SqlCommand("spdelete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FCode", fcode);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            
        }
        //---Passenger Details to display to admin
        public List<Booking> Show()
        {
            List<Booking> obj = new List<Booking>();

            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetBookings", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();

            foreach (DataRow row in dt.Rows)
            {
                obj.Add(new Booking()
                {
                    FlyDate = Convert.ToDateTime(row["FlyDate"]),
                    Pass_Name = Convert.ToString(row["Pass_Name"]),
                    Addr = Convert.ToString(row["Addr"]),
                    Phone = Convert.ToString(row["Phone"]),
                    Class = Convert.ToString(row["Class"]),
                    SeatNo = Convert.ToString(row["SeatNo"]),
                    CrdtNo = Convert.ToString(row["CrdtNo"]),
                    Fare = Convert.ToDecimal(row["Fare"]),
                    FCode = Convert.ToInt32(row["FCode"])
                });

            }
            return obj;
        }
        



    }
}
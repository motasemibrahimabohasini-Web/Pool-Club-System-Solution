using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoolClubDataAcces
{
    public class clsReservationData
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public static int AddNewReservation(DateTime reserveDate, int reserveTimeMinutes, double amount, int customerID, int userID, int tableID)
        {
            int reserveID = -1;

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_AddNewReservation", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReserveDate", reserveDate);
                cmd.Parameters.AddWithValue("@ReserveTimeMinutes", reserveTimeMinutes);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@TableID", tableID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int id))
                    {
                        reserveID = id;
                    }
                }
                catch (Exception ex)
                {
                    // Log the error
                }
            }

            return reserveID;
        }

        public static bool UpdateReservation(int reserveID, DateTime reserveDate, int reserveTimeMinutes, double amount, int customerID, int userID, int tableID)
        {
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_UpdateReservation", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReserveID", reserveID);
                cmd.Parameters.AddWithValue("@ReserveDate", reserveDate);
                cmd.Parameters.AddWithValue("@ReserveTimeMinutes", reserveTimeMinutes);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@CustomerID", customerID);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@TableID", tableID);

                try
                {
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Log error
                }
            }

            return rowsAffected > 0;
        }

        public static bool DeleteReservation(int reserveID)
        {
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_DeleteReservation", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReserveID", reserveID);

                try
                {
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Log error
                }
            }

            return rowsAffected > 0;
        }

        public static DataTable GetAllReservations()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllReservations", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    dt.Load(reader);
                }
                catch (Exception ex)
                {
                    // Log error
                }
            }

            return dt;
        }

        public static bool GetReservationByID(int reserveID, ref DateTime reserveDate, ref int reserveTimeMinutes, ref double amount, ref int customerID, ref int userID, ref int tableID)
        {
            bool isFound = false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetReservationByID", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReserveID", reserveID);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        reserveDate = (DateTime)reader["ReserveDate"];
                        reserveTimeMinutes = (int)reader["ReserveTimeMinutes"];
                        amount = (double)reader["Amount"];
                        customerID = (int)reader["CustomerID"];
                        userID = (int)reader["UserID"];
                        tableID = (int)reader["TableID"];
                        isFound = true;
                    }
                }
                catch (Exception ex)
                {
                    // Log error
                }
            }

            return isFound;
        }
    }
}

using PoolClubDataAcces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PoolClubBusinessLayer
{
    public class clsReservation
    {
        enum enMode { Add = 1, Update = 2 }
        public int ReserveID { get; set; }
        public DateTime ReserveDate { get; set; }
        public int ReserveTimeMinutes { get; set; }
        public double Amount { get; set; }
        public int CustomerID { get; set; }
        public int UserID { get; set; }
        public int TableID { get; set; }

         enMode Mode { get; set; } = enMode.Add;

        public clsReservation()
        {
            Mode = enMode.Add;
        }

        private clsReservation(int reserveID, DateTime reserveDate, int reserveTimeMinutes, double amount, int customerID, int userID, int tableID)
        {
            ReserveID = reserveID;
            ReserveDate = reserveDate;
            ReserveTimeMinutes = reserveTimeMinutes;
            Amount = amount;
            CustomerID = customerID;
            UserID = userID;
            TableID = tableID;
            Mode = enMode.Update;
        }

        public bool GetReservationByID(int reserveID)
        {
            DateTime date = DateTime.MinValue;
            int time = 0;
            double amount = 0;
            int customerID = 0, userID = 0, tableID = 0;

            bool isFound = clsReservationData.GetReservationByID(reserveID, ref date, ref time, ref amount, ref customerID, ref userID, ref tableID);

            if (isFound)
            {
                ReserveID = reserveID;
                ReserveDate = date;
                ReserveTimeMinutes = time;
                Amount = amount;
                CustomerID = customerID;
                UserID = userID;
                TableID = tableID;
                Mode = enMode.Update;
            }
            return isFound;
        }

        public bool Save()
        {
            GeneralClassesLibrary1.clsUtil.WriteToRegistry("New Reservation Have Been insert into Database", System.Diagnostics.EventLogEntryType.Information,"Pool Club", "Application");
            if (Mode == enMode.Add)
            {
                ReserveID = clsReservationData.AddNewReservation(ReserveDate, ReserveTimeMinutes, Amount, CustomerID, UserID, TableID);
                if (ReserveID > 0)
                {
                    Mode = enMode.Update;
                    return true;
                }
                return false;
            }
            else
            {
                return clsReservationData.UpdateReservation(ReserveID, ReserveDate, ReserveTimeMinutes, Amount, CustomerID, UserID, TableID);
            }
        }

        public static bool Delete(int reserveID)
        {
            return clsReservationData.DeleteReservation(reserveID);
        }

        public static DataTable GetAllReservations()
        {
            return clsReservationData.GetAllReservations();
        }
    }

}

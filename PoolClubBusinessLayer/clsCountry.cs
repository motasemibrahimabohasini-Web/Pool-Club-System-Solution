
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoolClubDataAcces
{
    public class clsCountry
    {
        public int CountryID;
        public string CountryName;
        public clsCountry()
        {
            this.CountryID = -1;
            this.CountryName = "";
        }
        public clsCountry(int CountryID , string CountryName) 
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
        
        }
        public static clsCountry FindByID(int CountryID)
        {
            string CountryName = "";
            if( clsCountryData.GetCountryInfoByID(CountryID , ref CountryName ))
            {
                return new clsCountry(CountryID,CountryName );
            }
            else
            {
                return null;
            }
           
            
               


        }
        public static clsCountry FindByName(string CountryName)
        {
            int CountryID =-1;
            if (clsCountryData.GetCountryInfoByName(CountryName, ref CountryID))
            {
                return new clsCountry(CountryID, CountryName);
            }
            else
            {
                return null;
            }

            



        }
        public static DataTable GetAllCountries()
        {
            return clsCountryData.GetAllCountries();
        }
    }
}

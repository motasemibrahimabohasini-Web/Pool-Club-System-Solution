using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Security.Policy;

using PoolClubDataAcces;
namespace PoolClubBusinessLayer
{
    public class clsPerson
    {
        enum enMode { AddNew = 1 , Update =  2 }

        public int    PersonID {  get; set; }
        public string NationalNO {  get; set; }
        public string FirstName { get; set; }
        public string SecondName {  get; set; }
        public string ThirdName { get; set; }
        public string LastName {  get; set; }
        public string FullName { get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; } }
        public DateTime DateOfBirth { get; set; }
        public short Gender {  get; set; }
        
        public string Adress {  get; set; }
    

        public string Phone {  get; set; }
        public string Email {  get; set; }
        public int NationalityCountryID {  get; set; }
        public string ImagePath {  get; set; }

        enMode Mode = enMode.AddNew;
        public clsCountry CountryInfo;

        public clsPerson()
        {
            PersonID = -1;
            NationalNO = string.Empty;
            FirstName = string.Empty;
            SecondName = string.Empty;
            ThirdName = string.Empty;
            LastName = string.Empty;
            DateOfBirth = DateTime.MinValue;
            Gender = -1;
            Adress = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            NationalityCountryID = -1;
            ImagePath = string.Empty;
            CountryInfo = new clsCountry();
            Mode = enMode.AddNew;
            

        }

        clsPerson(int PersonID ,string FirstName , string SecondName ,string ThirdName , string LastName, string NationalNo,
            DateTime DateOfBirth , short Gender , string Adress , string Phone , string Email , int NationalityCountryID ,string ImagePath )
        {
            this.PersonID = PersonID;
            this.NationalNO = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.LastName = LastName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gender = Gender;
            this.Adress = Adress;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            CountryInfo = clsCountry.FindByID( NationalityCountryID );
            this.ImagePath = ImagePath;
            this.Mode = enMode.Update;

        }


        public static clsPerson Find(int PersonID)
        {
            string NationalNo = "";
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.MinValue;
            short Gender = -1;
            string Adress = "";
            string Phone = "";
            string Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";
            if (clsPersonData.GetPersonInfoByID(PersonID , ref FirstName,ref SecondName,ref ThirdName,ref LastName,ref NationalNo,
                ref DateOfBirth,ref Gender,ref Adress,ref Phone,ref Email,ref NationalityCountryID,ref ImagePath))
            {
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName,LastName, NationalNo,DateOfBirth,Gender,Adress,Phone,
                    Email,NationalityCountryID,ImagePath);

            }
            return null;
            
            

        }
        public static clsPerson FindWithUserID(int UserID)
        {
            int PersonID = -1;  
            string NationalNo = "";
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.MinValue;
            short Gender = -1;
            string Adress = "";
            string Phone = "";
            string Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";
            if (clsPersonData.GetPersonInfoByUserID(UserID,ref PersonID, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref NationalNo,
                ref DateOfBirth, ref Gender, ref Adress, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName, NationalNo, DateOfBirth, Gender, Adress, Phone,
                    Email, NationalityCountryID, ImagePath);

            }
            return null;



        }
        public static clsPerson Find( string NationalNo)
        {
            int PersonID = -1;
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.MinValue;
            short Gender = -1;
            string Adress = "";
            string Phone = "";
            string Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";

            bool IsFound = clsPersonData.GetPersonInfoByNationalNo(NationalNo, ref PersonID, ref SecondName, ref ThirdName, ref LastName, ref NationalNo,
                ref DateOfBirth, ref Gender, ref Adress, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath);
            if (IsFound)
            {
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName, NationalNo, DateOfBirth, Gender, Adress, Phone,
                    Email, NationalityCountryID, ImagePath);

            }
            return null;
           



        }


        private bool AddNewPerson()
        {
            PersonID = clsPersonData.AddNewPerson(FirstName, SecondName, ThirdName, LastName,
                NationalNO, DateOfBirth, Gender, Adress, Phone, Email, NationalityCountryID, ImagePath);
            
            return this.PersonID != -1;

        }
        private bool UpdatePerson()
        {
            
            return clsPersonData.UpdatePerson(PersonID,FirstName, SecondName, ThirdName, LastName,
                NationalNO, DateOfBirth, Gender, Adress, Phone, Email, NationalityCountryID, ImagePath);

            

        }

        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }
        public static bool IsPersonExist(int PersonID)
        {
            return clsPersonData.IsPersonExist(PersonID);
        }
        public static bool IsPersonExist(string NationaNo)
        {
            return clsPersonData.IsPersonExist(NationaNo);
        }
        public static bool DeletePerson(int PersonID)
        {
            return clsPersonData.DeletePerson(PersonID);
        }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    
                    this.Mode = enMode.Update;
                    return this.AddNewPerson();
                    


                case enMode.Update:
                    return this.UpdatePerson();
                    
                    
            }
            return false;
        }









    }
}

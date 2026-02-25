using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Security.Policy;
using static GeneralClassesLibrary1.clsUtil;

using PoolClubDataAcces;



namespace PoolClubBusinessLayer
{
    public class clsUser
    {
        enum enMode { AddNew = 1, Update = 2 }
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }    
        public bool IsActive {  get; set; }
        public clsPerson PersonInfo { get; set; }
        enMode Mode = enMode.AddNew;
        

        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.UserName = "";
            this.Password = "";
            this.IsActive = false;
            Mode = enMode.AddNew;


        }

        clsUser(int UserID, int PersonID , string UserName , string 
            Password , bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.Mode = enMode.Update;
            PersonInfo = clsPerson.Find(PersonID);

        }


        public static clsUser FindByUserID(int UserID)
        {
           
            int PersonID = -1;
            string UserName = "";
            string Password = "";
            bool IsActive = false;
            if (clsUserData.GetUserInfoByUserID(UserID,ref PersonID,ref UserName,ref Password,ref IsActive ))
            {
                return new clsUser(UserID, PersonID,UserName,Password,IsActive);

            }
            return null;



        }
        public static clsUser FindByUsernameAndPassword(string Username , string Password)
        {
            int UserID = -1;
            int PersonID = -1;
            bool IsActive = false;
            if (clsUserData.GetUserInfoByUsernameAndPassword(Username,Password, ref UserID,ref PersonID , ref IsActive))
            {
                return new clsUser(UserID, PersonID, Username, Password, IsActive);

            }

            return null;



        }
        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "";
            string Password = "";
            bool IsActive = false;
            if (clsUserData.GetUserInfoByPersonID( PersonID,ref UserID, ref UserName, ref Password, ref IsActive))
            {
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);

            }
            return null;



        }


        private bool AddNewUser()
        {
            string HashPassWord = EncryptePassword( Password);
            UserID = clsUserData.AddNewUser( PersonID, UserName, HashPassWord, IsActive);

            return this.UserID != -1;

        }
        private bool UpdateUser()
        {

            
            return clsUserData.UpdateUser(UserID, PersonID, UserName,Password, IsActive);



        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }
        public static bool IsUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }
        public static bool IsUserExist(string NationaNo)
        {
            return clsUserData.IsUserExist(NationaNo);
        }
        public static bool ChangePassword(int UserID, string Password)
        {
            
            string HashPassWord = EncryptePassword(Password);
            return clsUserData.ChangePassword(UserID, HashPassWord);
        }
        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }


        public bool Save()
        {
           
            switch (Mode)
            {
                case enMode.AddNew:


                    this.Mode = enMode.Update;
                    return this.AddNewUser();



                case enMode.Update:
                    return this.UpdateUser();


            }
            return false;
        }









    }
}
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System;

public class clsUserData
{
    private static readonly string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

    public static bool GetUserInfoByUserID(int UserID, ref int PersonID, ref string UserName,
        ref string Password, ref bool IsActive)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand("sp_GetUserByUserID", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        isFound = true;
                        PersonID = (int)reader["PersonID"];
                        UserName = (string)reader["UserName"];
                        Password = (string)reader["Password"];
                        IsActive = (bool)reader["IsActive"];
                    }
                }
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
                isFound = false;
            }
        }

        return isFound;
    }

    public static bool GetUserInfoByPersonID(int PersonID, ref int UserID, ref string UserName,
        ref string Password, ref bool IsActive)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand("sp_GetUserByPersonID", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        isFound = true;
                        UserID = (int)reader["UserID"];
                        UserName = (string)reader["UserName"];
                        Password = (string)reader["Password"];
                        IsActive = (bool)reader["IsActive"];
                    }
                }
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
                isFound = false;
            }
        }

        return isFound;
    }

    public static bool GetUserInfoByUsernameAndPassword(string UserName, string Password,
        ref int UserID, ref int PersonID, ref bool IsActive)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand("sp_GetUserByUsernameAndPassword", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

            try
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        isFound = true;
                        UserID = (int)reader["UserID"];
                        PersonID = (int)reader["PersonID"];
                        // UserName and Password parameters can be updated here if needed
                        IsActive = (bool)reader["IsActive"];
                    }
                }
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
                isFound = false;
            }
        }

        return isFound;
    }

    public static int AddNewUser(int PersonID, string UserName, string Password, bool IsActive)
    {
        int UserID = -1;

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand("sp_AddUser", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    UserID = insertedID;
                }
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
            }
        }

        return UserID;
    }

    public static bool UpdateUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
    {
        int rowsAffected = 0;

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand("sp_UpdateUser", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
                return false;
            }
        }

        return rowsAffected > 0;
    }

    public static DataTable GetAllUsers()
    {
        DataTable dt = new DataTable();

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand("sp_GetAllUsers", connection))
        {
            command.CommandType = CommandType.StoredProcedure;

            try
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                        dt.Load(reader);
                }
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
            }
        }

        return dt;
    }

    public static bool DeleteUser(int UserID)
    {
        int rowsAffected = 0;

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand("sp_DeleteUser", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
            }
        }

        return rowsAffected > 0;
    }

    public static bool IsUserExist(int UserID)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand("sp_IsUserExistByUserID", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                var result = command.ExecuteScalar();
                isFound = (result != null && Convert.ToInt32(result) == 1);
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
                isFound = false;
            }
        }

        return isFound;
    }

    public static bool IsUserExist(string UserName)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand("sp_IsUserExistByUserName", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                var result = command.ExecuteScalar();
                isFound = (result != null && Convert.ToInt32(result) == 1);
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
                isFound = false;
            }
        }

        return isFound;
    }

    public static bool IsUserExistForPerson(int PersonID)
    {
        bool isFound = false;

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand("sp_IsUserExistByPersonID", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                var result = command.ExecuteScalar();
                isFound = (result != null && Convert.ToInt32(result) == 1);
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
                isFound = false;
            }
        }

        return isFound;
    }

    public static bool ChangePassword(int UserID, string NewPassword)
    {
        int rowsAffected = 0;

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlCommand command = new SqlCommand("sp_ChangePassword", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@NewPassword", NewPassword);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
                return false;
            }
        }

        return rowsAffected > 0;
    }
}


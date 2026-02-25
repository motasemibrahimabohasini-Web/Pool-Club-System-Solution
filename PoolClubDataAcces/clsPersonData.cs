using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public static class clsPersonData
{
    public static bool GetPersonInfoByID(int PersonID, ref string FirstName, ref string SecondName,
        ref string ThirdName, ref string LastName, ref string NationalNo, ref DateTime DateOfBirth,
        ref short Gendor, ref string Address, ref string Phone, ref string Email,
        ref int NationalityCountryID, ref string ImagePath)
    {
        bool isFound = false;
        string query = "sp_GetPersonByID";

        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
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

                        FirstName = (string)reader["FirstName"];
                        SecondName = (string)reader["SecondName"];

                        ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"] : "";
                        LastName = (string)reader["LastName"];
                        NationalNo = (string)reader["NationalNo"];
                        DateOfBirth = (DateTime)reader["DateOfBirth"];
                        Gendor = Convert.ToInt16(reader["Gendor"]);
                        Address = (string)reader["Address"];
                        Phone = (string)reader["Phone"];
                        Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : "";
                        NationalityCountryID = (int)reader["NationalityCountryID"];
                        ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";
                    }
                    else
                    {
                        isFound = false;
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

    public static bool GetPersonInfoByUserID(int UserID, ref int PersonID, ref string FirstName, ref string SecondName,
        ref string ThirdName, ref string LastName, ref string NationalNo, ref DateTime DateOfBirth,
        ref short Gendor, ref string Address, ref string Phone, ref string Email,
        ref int NationalityCountryID, ref string ImagePath)
    {
        bool isFound = false;
        string query = "sp_GetPersonByUserID";

        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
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
                        FirstName = (string)reader["FirstName"];
                        SecondName = (string)reader["SecondName"];
                        ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"] : "";
                        LastName = (string)reader["LastName"];
                        NationalNo = (string)reader["NationalNo"];
                        DateOfBirth = (DateTime)reader["DateOfBirth"];
                        Gendor = Convert.ToInt16(reader["Gendor"]);
                        Address = (string)reader["Address"];
                        Phone = (string)reader["Phone"];
                        Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : "";
                        NationalityCountryID = (int)reader["NationalityCountryID"];
                        ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";
                    }
                    else
                    {
                        isFound = false;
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

    public static bool GetPersonInfoByNationalNo(string NationalNo, ref int PersonID, ref string FirstName, ref string SecondName,
        ref string ThirdName, ref string LastName, ref DateTime DateOfBirth,
        ref short Gendor, ref string Address, ref string Phone, ref string Email,
        ref int NationalityCountryID, ref string ImagePath)
    {
        bool isFound = false;
        string query = "sp_GetPersonByNationalNo";

        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        isFound = true;

                        PersonID = (int)reader["PersonID"];
                        FirstName = (string)reader["FirstName"];
                        SecondName = (string)reader["SecondName"];
                        ThirdName = reader["ThirdName"] != DBNull.Value ? (string)reader["ThirdName"] : "";
                        LastName = (string)reader["LastName"];
                        DateOfBirth = (DateTime)reader["DateOfBirth"];
                        Gendor = Convert.ToInt16(reader["Gendor"]);
                        Address = (string)reader["Address"];
                        Phone = (string)reader["Phone"];
                        Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : "";
                        NationalityCountryID = (int)reader["NationalityCountryID"];
                        ImagePath = reader["ImagePath"] != DBNull.Value ? (string)reader["ImagePath"] : "";
                    }
                    else
                    {
                        isFound = false;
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

    public static int AddNewPerson(string FirstName, string SecondName,
        string ThirdName, string LastName, string NationalNo, DateTime DateOfBirth,
        short Gendor, string Address, string Phone, string Email,
        int NationalityCountryID, string ImagePath)
    {
        int PersonID = -1;
        string query = "sp_AddPerson";

        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", string.IsNullOrEmpty(ThirdName) ? (object)DBNull.Value : ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(Email) ? (object)DBNull.Value : Email);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            command.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(ImagePath) ? (object)DBNull.Value : ImagePath);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    PersonID = insertedID;
                }
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
            }
        }

        return PersonID;
    }

    public static bool UpdatePerson(int PersonID, string FirstName, string SecondName,
        string ThirdName, string LastName, string NationalNo, DateTime DateOfBirth,
        short Gendor, string Address, string Phone, string Email,
        int NationalityCountryID, string ImagePath)
    {
        int rowsAffected = 0;
        string query = "sp_UpdatePerson";

        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", string.IsNullOrEmpty(ThirdName) ? (object)DBNull.Value : ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(Email) ? (object)DBNull.Value : Email);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            command.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(ImagePath) ? (object)DBNull.Value : ImagePath);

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

    public static bool DeletePerson(int PersonID)
    {
        int rowsAffected = 0;
        string query = "sp_DeletePerson";

        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@PersonID", PersonID);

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

    public static bool IsPersonExist(int PersonID)
    {
        bool exists = false;
        string query = "sp_IsPersonExistByID";

        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int count))
                {
                    exists = count > 0;
                }
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
            }
        }

        return exists;
    }

    public static bool IsPersonExist(string NationalNo)
    {
        bool exists = false;
        string query = "sp_IsPersonExistByNationalNo";

        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int count))
                {
                    exists = count > 0;
                }
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
            }
        }

        return exists;
    }

    public static DataTable GetAllPeople()
    {
        DataTable dt = new DataTable();
        string query = "sp_GetAllPeople";

        using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        using (SqlCommand command = new SqlCommand(query, connection))
        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
        {
            command.CommandType = CommandType.StoredProcedure;

            try
            {
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                GeneralClassesLibrary1.clsUtil.WriteToRegistry(ex.Message, System.Diagnostics.EventLogEntryType.Error, "Pool Club", "Application");
            }
        }

        return dt;
    }
}

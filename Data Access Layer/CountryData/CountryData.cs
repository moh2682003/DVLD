using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactAccessLayer
{
    public class CountryData
    {
        public static bool CountryIsExist(string CountryName)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(AccessString.Connection);

            string Query = "SELECT * FROM Countries Where CountryName = @CountryName";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                IsFound = reader.HasRows;

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return IsFound;
        }
        public static bool CountryFindByID( int CountryID, ref string CountryName,ref string Code , ref string PhoneCode)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(AccessString.Connection);

            string Query = "SELECT * FROM Countries Where CountryID = @CountryID ";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    CountryName = (string)reader["CountryName"];

                    if (reader["Code"] != System.DBNull.Value)
                        Code = (string)reader["Code"];
                    else Code = "";

                    if (reader["PhoneCode"] != System.DBNull.Value)
                        PhoneCode = (string)reader["PhoneCode"];
                    else PhoneCode = "";

                        reader.Close();
                }
                else IsFound = false;
            }
            catch (Exception ex)
            {
                IsFound = false;
                Console.WriteLine(ex.Message);
            }
            finally { connection.Close(); }
            return IsFound;
        }
        public static bool CountryFindByCountryName(string CountryName, ref int CountryID,ref string Code , ref string PhoneCode)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(AccessString.Connection);

            string Query = "SELECT * FROM Countries WHERE CountryName = @CountryName ";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFound = true;
                    CountryID = (int)reader["CountryID"];

                    if (reader["Code"] != System.DBNull.Value)
                        Code = (string)reader["Code"];
                    else Code = "";

                    if (reader["PhoneCode"] != System.DBNull.Value)
                        PhoneCode = (string)reader["PhoneCode"];
                    else PhoneCode = "";
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return IsFound;
        }
        public static int AddNewCountries(string CountryName, string Code , string PhoneCode)
        {
            int CountryID = -1;
            SqlConnection connection = new SqlConnection(AccessString.Connection);

            string Query = @"INSERT INTO Countries
          (CountryName,Code,PhoneCode)
     VALUES
           (@CountryName,@Code,@PhoneCode)

             SELECT SCOPE_IDENTITY();";


            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);
            command.Parameters.AddWithValue("@Code", Code);
            command.Parameters.AddWithValue("@PhoneCode",PhoneCode);
            

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                    CountryID = InsertedID;
                else Console.WriteLine("Somthing Wrong");
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return CountryID;
        }
        public static bool UpDateCountryInfo (int CountryID , string CountryName , string Code, string PhoneCode)
        {
            int RowEffected = 0;

            SqlConnection connection = new SqlConnection (AccessString.Connection);

            string Query = @"UPDATE Countries
                          SET CountryName = @CountryName ,
                            Code = @Code ,
                            PhoneCode = @PhoneCode 
                        WHERE CountryID = @CountryID";

            SqlCommand command = new SqlCommand (Query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);
            command.Parameters.AddWithValue("@CountryName", CountryName);
            command.Parameters.AddWithValue("@Code", Code);
            command.Parameters.AddWithValue("@PhoneCode", PhoneCode);


            try
            {
                connection.Open();
                RowEffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return RowEffected > 0;

        }
        public static bool DeleteCountry(int CountryID)
        {
            int RowEffected = 0;

            SqlConnection connection = new SqlConnection(AccessString.Connection);

            string Query = @"DELETE FROM Countries
                             WHERE CountryID = @CountryID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();
                RowEffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return RowEffected > 0;

        }
        public static DataTable GetAllCountry()
        {
            DataTable dataTable = new DataTable();

            SqlConnection connection = new SqlConnection(AccessString.Connection);

            string Query = "SELECT * FROM Countries";

            SqlCommand command = new SqlCommand(Query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    dataTable.Load(reader);
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return dataTable;
        }

    }
}

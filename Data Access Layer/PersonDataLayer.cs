using DVLD.Data_Access_Layer;
using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PersonData
{
    public class PersonDataLayer
    {
        public static bool FindPeopleByID(int PersonID, ref string FirstlName, ref string MidName, ref string LastName, ref DateTime DataOFBirth,
            ref string Phone, ref string Email, ref string Country, ref string NationilityNumber,
            ref string ImagePath, ref string Address, ref string Gender , ref int Age)
        {
            bool IsFind = false;

            SqlConnection Connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT * FROM Person WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, Connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFind = true;
                    FirstlName = (string)Reader["FirstName"];
                    MidName = (string)Reader["MidelName"];
                    LastName = (string)Reader["LastName"];
                    DataOFBirth = (DateTime)Reader["BirthDay"];
                    Phone = (string)Reader["Phone"];
                    Email = (string)Reader["Email"];
                    Country = (string)Reader["Country"];
                    NationilityNumber = (string)Reader["NationalityNumber"];
                    Address = (string)Reader["Address"];
                    Gender = (string)Reader["Gender"];
                    Age = (int)Reader["Age"]; 


                    if (Reader["ImagePath"] != DBNull.Value)
                    {
                        ImagePath = (string)Reader["ImagePath"];
                    }
                    else { ImagePath = ""; }

                }
                else { IsFind = false; }
                Reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            finally { Connection.Close(); }

            return IsFind;
        }

        public static DataTable SearchByName(string FirstName, string MidName, string LastName)
        {
            DataTable dtTable = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = @"SELECT * FROM Person WHERE FirstName LIKE @FirstName + '%' 
                            AND (MidName LIKE @MidName + '%')
                             AND (LastName LIKE @LastName + '%')";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@MidName", MidName);
            command.Parameters.AddWithValue("@LastName", LastName);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dtTable.Load(reader);
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }


            return dtTable;
        }

        public static int AddNewPerson(string FirstName, string MidName, string LastName, DateTime BirthDay
            , string Phone, string Email, string Country, string NationilityNumber, string ImagePath
            , string Address, string Gender)
        {
            int PersonID = -1;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = @"INSERT INTO Person
           (FirstName
           ,MidelName
           ,LastName
           ,BirthDay
           ,Phone
           ,Email
           ,NationalityNumber
           ,ImagePath
           ,Address
           ,Country
           ,Gender)
     VALUES
           (@FirstName
           ,@MidelName
           ,@LastName 
           ,@BirthDay 
           ,@Phone
           ,@Email
           ,@NationalityNumber
           ,@ImagePath
           ,@Address
           ,@Country
           ,@Gender)

        SELECT SCOPE_IDENTITY ();
";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@MidelName", MidName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@BirthDay", BirthDay);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@NationalityNumber", NationilityNumber);
            command.Parameters.AddWithValue("@ImagePath", ImagePath);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Country", Country);
            command.Parameters.AddWithValue("@Gender", Gender);


            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    PersonID = insertedID;
                }


            }
            catch (Exception ex) { Console.WriteLine("Error" + ex.Message); }
            finally { connection.Close(); }

            return PersonID;
        }


        public static bool UpDatePerson(int PersonID, string FirstName, string MidName, string LastName
            , DateTime BirthDay, string Phone, string Email, string Country, string NationialNumber,
            string ImagePath, string Address, string Gender)
        {
            int RowEffected = 0;



            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = @"UPDATE Person
   SET FirstName = @FirstName
      ,MidelName = @MidName
      ,LastName = @LastName 
      ,BirthDay = @BirthDay
      ,Phone = @Phone
      ,Email = @Email
      ,NationalityNumber = @NationalityNumber
      ,ImagePath = @ImagePath
      ,Address = @Address
      ,Country = @Country
      ,Gender = @Gender
 WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@MidName", MidName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@BirthDay", BirthDay);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@NationalityNumber", NationialNumber);

            command.Parameters.AddWithValue("@ImagePath", ImagePath ?? string.Empty);

            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Country", Country);
            command.Parameters.AddWithValue("@Gender", Gender);

            try
            {
                connection.Open();

                RowEffected = command.ExecuteNonQuery();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }


            return RowEffected > 0;
        }

        public static bool DeletePerson(int PersonID)
        {
            int RowEffected = 0;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = @"DELETE FROM Person
                            WHERE   PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, connection);


            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                RowEffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return RowEffected > 0;
        }

        public static DataTable GetAllPersons()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT  [PersonID] , [FirstName] , [MidelName] , [LastName] , [BirthDay] , [Phone] , [Email] , [NationalityNumber] , [Address]  , [Country] , [Gender] , [Age]  From Person\r\n";

            SqlCommand command = new SqlCommand(Query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return dt;
        }


        public static bool FindByNationalNumber(ref int PersonID, ref string FirstName, ref string MidName, ref string LastName,
            ref DateTime BirthDay, ref string Phone, ref string Email, ref string Country, string NationalNumber,
            ref string ImagePath, ref string Address, ref string Gender , ref int Age)
        {
            bool IsFind = false;


            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT * FROM Person WHERE NationalityNumber = @NationalNumber";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@NationalNumber", NationalNumber);

            try
            {
                connection.Open();
                SqlDataReader Reader = command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFind = true;
                    PersonID = (int)Reader["PersonID"];
                    FirstName = (string)Reader["FirstName"];
                    MidName = (string)Reader["MidelName"];
                    LastName = (string)Reader["LastName"];
                    BirthDay = (DateTime)Reader["BirthDay"];
                    Phone = (string)Reader["Phone"];
                    Email = (string)Reader["Email"];
                    Country = (string)Reader["Country"];
                    Address = (string)Reader["Address"];
                    Gender = (string)Reader["Gender"];
                    Age = (int)Reader["Age"];

                    
                }
                Reader.Close();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }


            return IsFind;
        }

        public static bool IsPersonExist(string NationalNumber)
        {
            bool isFind = false;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT * FROM Person WHERE NationalityNumber = @NationalNumber";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@NationalNumber", NationalNumber);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFind = reader.HasRows;
                reader.Close();
                return isFind;

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return isFind;

        }
    }
}

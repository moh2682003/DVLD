using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Data_Access_Layer.UserData
{
    internal class UserDataLayer
    {
       public static int AddNewUser (string UserName , string PassWordHash , bool IsActive, int PersonID)
        {
            int UserID  = -1;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = @"

INSERT INTO Users 
           (PersonID
           ,UserName
           ,PasswordHash
           ,IsActive)
     VALUES
           (@PersonID
           ,@UserName 
           ,@PasswordHash 
           ,@IsActive)

    SELECT SCOPE_IDENTITY ();"; 

           SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@PasswordHash", PassWordHash);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    UserID = InsertedID; 
                }
            }
            catch (Exception ex){ Console.WriteLine(ex.Message); }
            finally {connection.Close();}


            return UserID;  

        }

        public static bool IsUserExistByPerson(int PersonID)
        {
            bool isExist = false;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT 1 FROM Users Where PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isExist = reader.HasRows;
                reader.Close();
                return isExist;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return isExist;
        }

        public static bool isUserExistByUserName (string UserName)
        {
            bool isExist = false; 

            SqlConnection connection = new SqlConnection( DataAccess.Connection);

            string Query = "SELECT 1 FROM Users WHERE UserName = @UserName "; 

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserName", UserName); 

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader(); 
                isExist = reader.HasRows;
                reader.Close();
                return isExist;
            }catch (Exception ex) { Console.WriteLine(ex.Message) ; }
            finally { connection.Close(); }

            return isExist;

        }

        public  static bool UpDateUser (int UserID,string UserName , bool IsActive )
        {
            int RowEffected = 0; 


            SqlConnection connection = new SqlConnection ( DataAccess.Connection);

            string Query = @"UPDATE Users
   SET
      UserName = @UserName 
     
      ,IsActive = @IsActive
 WHERE UserID = @UserID ";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@UserName", UserName);
           
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection.Open();
                RowEffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message ); }    
            finally { connection.Close(); }

            return RowEffected > 0;
        }


        public static bool UpDataPassWord( int UserID,string NewPassword)
        {
            int RowEffected = 0; 

            SqlConnection connection = new SqlConnection ( DataAccess.Connection);

            string Query = @"UPDATE Users
   SET
      PassWordHash  =  @NewPassword 
    
 WHERE UserID = @UserID ";

            SqlCommand command = new SqlCommand (Query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@NewPassword", NewPassword);

            try
            {
                connection.Open();
                RowEffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return RowEffected > 0;

        }
    
        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable ();

            SqlConnection connection = new SqlConnection ( DataAccess.Connection);

            string Query = @"SELECT U.UserID, U.PersonID,
       P.FirstName + ' ' + P.MidelName + ' ' + P.LastName AS FullName,
       U.UserName, U.IsActive
FROM Users U
INNER JOIN Person P ON U.PersonID = P.PersonID"; 

            SqlCommand command = new SqlCommand (Query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    dt.Load(reader);
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return dt; 
        }

        public static bool FindUserByID (int UserID  , ref string UserName , ref string PassWordHash , ref bool IsActive, ref int PersonID)
        {
            bool isFind = false;

            SqlConnection connection = new SqlConnection ( DataAccess.Connection);

            string Query = "SELECT * From Users WHERE UserID = @UserID"; 

            SqlCommand command = new SqlCommand (Query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    UserName = (string)reader["UserName"];
                    PassWordHash = (string)reader["PassWordHash"];
                    IsActive = (bool)reader["IsActive"];
                    PersonID = (int)reader["PersonID"];
                    isFind = true;
                }
                else
                    isFind = false;
                reader.Close();
            } catch (Exception ex) { Console.WriteLine(ex.Message);  }
            finally { connection.Close(); }

            return isFind;
        }

        public static bool DeleteUser(int UserID)
        {
            int RowEffected = 0;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "DELETE FROM Users WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                RowEffected = command.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return RowEffected > 0;
        }


        public static bool Login(string UserName , string PasswordHash , ref int UserID , ref bool IsActive , ref int PersonID)
        {
            bool LoginSuuc = false ;

            SqlConnection connection = new SqlConnection( DataAccess.Connection);

            string Query = "SELECT * FROM Users WHERE UserName = @UserName AND PasswordHash = @PasswordHash"; 

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@PasswordHash", PasswordHash);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                   
                    UserID = (int)reader["UserID"];
                    IsActive = (bool)reader["IsActive"];
                    PersonID = (int)reader["PersonID"];
                    LoginSuuc = true;
                }
                else
                    LoginSuuc = false;
            }
            catch(Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            
           return LoginSuuc;
        }


        public static bool FindUserByUserName(ref int UserID,  string UserName, ref string PassWordHash, ref bool IsActive, ref int PersonID)
        {
            bool isFind = false;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT * From Users WHERE UserName = @UserName";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    UserID = (int)reader["UserID"];
                    PassWordHash = (string)reader["PassWordHash"];
                    IsActive = (bool)reader["IsActive"];
                    PersonID = (int)reader["PersonID"];
                    isFind = true;
                }
                else
                    isFind = false;
                reader.Close();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return isFind;
        }


    }
}

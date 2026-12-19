using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Data_Access_Layer
{
    public class LocalDrivingLicenseApplicationsDataLayer
    {
        public static int AddNewLocalDrivingLicenseApplications (  int ApplicationID , int LicenseClassID)
        {
            int LocalDriverID = -1; 

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = @"INSERT INTO LocalDrivingLicenseApplications
           (ApplicationID
           ,LicenseClassID)
     VALUES
           (@ApplicationID
           ,@LicenseClassID )

SELECT SCOPE_IDENTITY (); "; 

            SqlCommand command  = new SqlCommand (Query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID); 
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open ();

                object Result = command.ExecuteScalar ();

                if (Result != null && int.TryParse(Result.ToString() , out int InsertedID) )
                {
                    LocalDriverID = InsertedID;
                }
            }
            catch (Exception ex) {  Console.WriteLine (ex.Message); }   
            finally {connection.Close();}


            return LocalDriverID; 
        }

        public static DataTable GetAllLocalDrivingLicenseApplications ()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT * FROM LocalDrivingLicenseApplications";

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
            catch (Exception ex){ Console.WriteLine(ex.Message);  }
            finally { connection.Close();  }


            return dt; 

        }

        public static bool UpdateLocalDrivingLicenseApplicationsByID(int LocalDrivingLicenseApplicationsID ,  int ApplicationID , int LicenseClassID)
        {
            int RowEffected = 0;

            SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Query = @"UPDATE LocalDrivingLicenseApplications
   SET ApplicationID = @ApplicationID
      ,LicenseClassID = @LicenseClassID
 WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationsID"; 
            
            SqlCommand command = new SqlCommand (Query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationsID", LocalDrivingLicenseApplicationsID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID); 

            try
            {
                connection.Open ();

                RowEffected = command.ExecuteNonQuery();
            }catch(Exception ex) { Console.WriteLine(ex.Message);  }
            finally { connection.Close(); }

            return RowEffected > 0; 
        }

        public static bool FindLocalDrivingLicenseApplicationsID (int LocalDrivingLicenseApplicationsID , ref  int ApplicationID  , ref int LicenseClassID)
        {
            bool isFind = false;

            SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Query = "SELECT * FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationsID"; 

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationsID", LocalDrivingLicenseApplicationsID); 

            try
            {
                connection.Open () ;

                SqlDataReader reader = command.ExecuteReader ();

                if (reader.Read ())
                {
                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                    isFind = true;
                }
                else isFind = false;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message) ; } finally { connection.Close(); }


            return isFind; 
        }

        public static bool GetApplicationsByID(ref int LocalDrivingLicenseApplicationsID,  int ApplicationID, ref int LicenseClassID)
        {
            bool isFind = false;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT * FROM LocalDrivingLicenseApplications WHERE ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    LocalDrivingLicenseApplicationsID = (int)reader["LocalDrivingLicenseApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                    isFind = true;
                }
                else isFind = false;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }


            return isFind;
        }

       
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Data_Access_Layer.Application
{
    internal class ApplicationDataLayer
    {
        public static int AddNewApplication ( int ApplicantPersonID, DateTime ApplicationDate ,
            int ApplicationTypeID ,byte ApplicationStatus , DateTime LastStatusDate  ,
           decimal PaidFees , int CreatedByUserID )
        {
            int ApplicationID = -1; 

            SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Query = @"INSERT INTO Applications
           ( ApplicantPersonID
           ,ApplicationDate
           ,ApplicationTypeID
           ,ApplicationStatus
           ,LastStatusDate
           ,PaidFees
           ,CreatedByUserID)
     VALUES
          ( @ApplicantPersonID,
           @ApplicationDate, 
           @ApplicationTypeID, 
           @ApplicationStatus, 
           @LastStatusDate, 
           @PaidFees, 
           @CreatedByUserID) 
 SELECT SCOPE_IDENTITY ();";
            
            SqlCommand command = new SqlCommand (Query, connection);

           
            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID); 
            command.Parameters.AddWithValue("@ApplicationDate", ApplicationDate); 
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open ();
                object Result = command.ExecuteScalar ();

                if (Result != null  && int.TryParse(Result.ToString() , out int InsertedID)  )
                {
                    ApplicationID = InsertedID;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message);  }
            finally {connection.Close();}

            return ApplicationID; 

            
        }
    
    
        public static bool UpDateApplication (int ApplicationID ,byte ApplicationStatus , DateTime LastStatusDate , 
            decimal PaidFees )
        {
            int RowEffected = 0;

            SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Query = @"UPDATE Applications
   SET 
      ApplicationStatus = @ApplicationStatus
      ,LastStatusDate = @LastStatusDate
      ,PaidFees = @PaidFees
 WHERE ApplicationID = @ApplicantID"; 

            SqlCommand command = new SqlCommand (Query, connection);

            command.Parameters.AddWithValue("@ApplicantID", ApplicationID);
            command.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            command.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);

            try
            {
                connection.Open ();
                RowEffected = command.ExecuteNonQuery ();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally {connection.Close();}

            return RowEffected > 0; 
        }
    
   
        public static bool FindApplicationByID( int ApplicationID, ref int ApplicantPersonID,ref DateTime ApplicationDate, 
            ref int ApplicationTypeID,ref byte ApplicationStatus,ref DateTime LastStatusDate,
           ref decimal PaidFees,ref int CreatedByUserID)
        {
            bool IsFind = false;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT * FROM Applications WHERE ApplicationID = @ApplicationID"; 

            SqlCommand command = new SqlCommand (Query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID); 

            try
            {
                connection.Open ();
                SqlDataReader reader = command.ExecuteReader ();

                if (reader.Read ())
                {
                    ApplicantPersonID = (int)reader["ApplicantPersonID"];
                    ApplicationDate = (DateTime)reader["ApplicationDate"];
                    LastStatusDate = (DateTime)reader["LastStatusDate"];
                    ApplicationStatus = (byte)reader["ApplicationStatus"];
                    ApplicationTypeID = (int)reader["ApplicationTypeID"];
                    PaidFees = (decimal)reader["PaidFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];

                    IsFind = true;  
                }
                else 
                    IsFind = false;

            }catch (Exception ex) { Console.WriteLine( ex.Message); }
            finally {connection.Close();}

            return IsFind; 
        }
    
    
        public static DataTable GetAllApplications ()
        {
            DataTable dt = new DataTable ();

            SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Query = @"SELECT 
    LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,
    Applications.ApplicationID, 
    LicenseClasses.ClassName, 
    (Person.FirstName + ' ' + ISNULL(Person.MidelName + ' ', '') + Person.LastName) AS FullName, 
    Applications.ApplicationDate, 
    CASE Applications.ApplicationStatus
        WHEN 1 THEN 'New'
        WHEN 2 THEN 'Cancelled'
        WHEN 3 THEN 'Completed'
        ELSE 'Unknown'
    END AS Status, 
    Person.NationalityNumber
FROM 
    Applications 
    INNER JOIN Person ON Applications.ApplicantPersonID = Person.PersonID 
    INNER JOIN LocalDrivingLicenseApplications ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
    INNER JOIN LicenseClasses ON LocalDrivingLicenseApplications.LicenseClassID = LicenseClasses.LicenseClassID

"; 

            SqlCommand command = new SqlCommand (Query, connection);

            try
            {
                connection.Open ();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load (reader);
                }

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally {  connection.Close();}

            return dt; 

        }
        
        public static bool DosePersonHaveSameActiveApplication (int ApplicantPersonID, int LicenseClassID)
        {
            bool Active = false;

            SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Query = "\r\nSELECT TOP 1 1 FROM DosePersonHaveSameActiveApplication WHERE ApplicantPersonID = @ApplicantPersonID AND LicenseClassID = @LicenseClassID AND ApplicationStatus IN (1, 3)\r\n";

            SqlCommand command = new SqlCommand (Query, connection);

            command.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open ();
                Active = command.ExecuteScalar() != null;  
            }
            catch(Exception ex) { Console.WriteLine(ex.Message);   }
            finally { connection.Close();}

            return Active; 
        }



    }
}

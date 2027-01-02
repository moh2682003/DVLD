using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Data_Access_Layer
{
    internal class TestAppointmentsDataLayer
    {
        public static int AddTestAppointments(int AppointmentsDateID, int TestTypeID, int LocalDrivingAppID,
            DateTime AppointmentsDate, decimal PaidFees, int CreatedUserID, bool isLocked, int? RetakeTestID)
        {
            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = @"INSERT INTO TestAppointments
           (TestTypeID
           ,LocalDrivingAppID
           ,AppointmentsDate
           ,PaidFees
           ,CreatedUserID
           ,isLocked
           ,ReTakeTestAppID)
     VALUES
           (@TestTypeID
           ,@LocalDrivingAppID
           ,@AppointmentsDate
           ,@PaidFees
           ,@CreatedUserID
           ,@isLocked
           ,@RetakeTestID)

SELECT SCOPE_IDENTITY()";


            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingAppID", LocalDrivingAppID);
            command.Parameters.AddWithValue("@AppointmentsDate", AppointmentsDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedUserID", CreatedUserID);
            command.Parameters.AddWithValue("@isLocked", isLocked);
            if (RetakeTestID != -1 && RetakeTestID != null)
            {
                command.Parameters.AddWithValue("@RetakeTestID", RetakeTestID);
            }
            else
                command.Parameters.AddWithValue("@RetakeTestID", DBNull.Value);



            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    AppointmentsDateID = InsertedID;
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return AppointmentsDateID;
        }


        public static bool UpDateAppointments(int AppointmentsID, int TestTypeID, int LocalDrivingAppID,
            DateTime AppointmentsDate, decimal PaidFees, int CreatedUserID, bool isLocked, int? RetakeTestID)
        {
            int RowEffected = 0;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = @"UPDATE TestAppointments
            SET TestTypeID = @TestTypeID
            ,LocalDrivingAppID = @LocalDrivingAppID
            ,AppointmentsDate = @AppointmentsDate
            ,PaidFees = @PaidFees
            ,CreatedUserID = @CreatedUserID
            ,isLocked = @isLocked
            ,ReTakeTestAppID = @ReTakeTestAppID
            WHERE TestAppointmentID = @TestAppointmentID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", AppointmentsID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingAppID", LocalDrivingAppID);
            command.Parameters.AddWithValue("@AppointmentsDate", AppointmentsDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedUserID", CreatedUserID);
            command.Parameters.AddWithValue("@isLocked", isLocked);
            if (RetakeTestID != null && RetakeTestID != -1)
            {
                command.Parameters.AddWithValue("@ReTakeTestAppID", RetakeTestID);

            }
            else
                command.Parameters.AddWithValue("@RetakeTestAppID", DBNull.Value);


            try
            {
                connection.Open();
                RowEffected = command.ExecuteNonQuery();

            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return RowEffected > 0;
        }


        public static bool FindAppointments(int AppointmentsID, ref int TestTypeID, ref int LocalDrivingAppID,
            ref DateTime AppoinomentsData, ref decimal PaidFees, ref int CreatedUserID, ref bool IsLocked, ref int? RetakeTestID)
        {
            bool IsFind = false;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = @"SELECT * FROM TestAppointments WHERE TestAppointmentID =  @TestAppointmentsID ";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@TestAppointmentsID", AppointmentsID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IsFind = true;
                    TestTypeID = (int)reader["TestTypeID"];
                    LocalDrivingAppID = (int)reader["LocalDrivingAppID"];
                    AppoinomentsData = (DateTime)reader["AppointmentsDate"];
                    PaidFees = (decimal)reader["PaidFees"];
                    CreatedUserID = (int)reader["CreatedUserID"];
                    IsLocked = (bool)reader["isLocked"];
                    if (reader["RetakeTestAppID"] != DBNull.Value)
                    {
                        RetakeTestID = (int)reader["RetakeTestAppID"];
                    }
                    else RetakeTestID = null;
                }
                else
                    IsFind = false;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }
            return IsFind;
        }


        public static DataTable ScreenAppointments(int LocalDrivingAppID, int TestTypeID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT TestAppointmentID,AppointmentsDate,PaidFees,isLocked FROM TestAppointments " +
                "WHERE LocalDrivingAppID = @LocalDrivingAppID\r\n  AND TestTypeID = @TestTypeID\r\nORDER BY AppointmentsDate DESC;";

            SqlCommand command = new SqlCommand(Query, connection);


            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingAppID", LocalDrivingAppID);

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


        public static bool? HasOpenAppointments(int LocalAppID, int TestTypeID)
        {
            bool? HasOpenAppo = null;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = @"SELECT COUNT(*) AS OpenCount
FROM TestAppointments
WHERE LocalDrivingAppID = @LocalAppID
  AND TestTypeID = @TestTypeID
  AND isLocked = 0;";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LocalAppID", LocalAppID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null)
                {
                    HasOpenAppo = Convert.ToBoolean(Result);
                }


            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return HasOpenAppo;
        }


        public static int TrialCount(int LocalAppID, int TestTypeID)
        {
            int Count = -1 ;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = @"SELECT COUNT(*) AS OpenCount
FROM TestAppointments
WHERE LocalDrivingAppID = @LocalAppID
  AND TestTypeID = @TestTypeID ;";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LocalAppID", LocalAppID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null)
                {
                    Count = Convert.ToInt32(Result);
                }


            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return Count;
        }


        public static bool? HasPassedTest(int LocalAppID , int TestTypeID)
        {
            bool? HasPassed = null; 

             SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Query = @"SELECT COUNT(*) AS PassedCount
FROM TestAppointments TA
INNER JOIN Tests T ON T.TestAppoID = TA.TestAppointmentID
WHERE TA.LocalDrivingAppID = @LocalAppID
  AND TA.TestTypeID = @TestTypeID
  AND T.TestResult = 1;"; 

            SqlCommand command = new SqlCommand (Query, connection);

            command.Parameters.AddWithValue("@LocalAppID", LocalAppID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open ();

                object Result = command.ExecuteScalar();

                if (Result != null)
                {
                    HasPassed = Convert.ToBoolean(Result);
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); } 
            finally { connection.Close(); }

            return HasPassed;
        }
    }

   
}



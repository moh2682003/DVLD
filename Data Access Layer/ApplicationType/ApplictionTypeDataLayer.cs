using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Data_Access_Layer.ApplicationType
{
    internal class ApplictionTypeDataLayer
    {
        public static DataTable GetAllApplicatioType()
        {
            DataTable dt = new DataTable ();

            SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Query = "SELECT * FROM Application_Type ";

            SqlCommand command = new SqlCommand(Query , connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader ();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close ();
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message);  } 
            finally { connection.Close (); }

            return dt ;
        }
    
        public static bool FindApplicatioType(int ID , ref string Title , ref decimal Fees)
        {
            bool IsFind = false ;

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT * FROM Application_Type WHERE ID = @ID "; 

            SqlCommand command = new SqlCommand(Query , connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader ();  

                if (reader.Read())
                {
                    Title = (string)reader["Title"];
                    Fees = (decimal)reader["Fees"];
                    IsFind = true;
                }
                else 
                    IsFind = false;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close (); }

            return IsFind; 

        }
    
        
        public static bool UpDateApplicationType (int ID , string Title , decimal Fees) 
        {
            int RowEffected = 0; 
            SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Query = @"UPDATE Application_Type
         SET Title = @Title, 
        Fees = @Fees  
        WHERE ID = @ID";  


            SqlCommand command = new SqlCommand (Query , connection);

            command.Parameters.AddWithValue ("@ID", ID);
            command.Parameters.AddWithValue ("@Title", Title);
            command.Parameters.AddWithValue ("@Fees", Fees);

            try
            {
                connection.Open();
                RowEffected = command.ExecuteNonQuery(); 
            }
            catch (Exception ex) { Console.WriteLine(ex.Message ); }
            finally { connection.Close (); }
            return  RowEffected > 0 ;
        }


    
    }
}

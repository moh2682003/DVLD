using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Data_Access_Layer.TestType
{
    internal class TestTypeDataLayer
    {
        
        public static DataTable GetAllTestType ()
        {
            DataTable dt =  new DataTable ();

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Qurey = "SELECT * FROM Test_Type";

            SqlCommand command = new SqlCommand (Qurey, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader ();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                    reader.Close();
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return dt ;
        }

        public static bool FindTestType (int ID , ref string Title , ref string Description  , ref decimal Fees)
        {
            bool IsFind = false;

            SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Query = @"SELECT *FROM Test_Type WHERE ID = @ID"; 

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue ("@ID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    Title = (string)reader["Title"];    
                    Description = (string)reader["Description"];
                    Fees = (decimal)reader["Fees"]; 
                    IsFind = true;
                    reader.Close();
                }
                else IsFind = false;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return IsFind;
        }

        public static bool UpDateTestType (int ID , string Title , string Desc , decimal Fees)
        {
            int RowEffected = 0; 

            SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Qurey = @"UPDATE Test_Type
   SET Title = @Title, 
      Description = @Description, 
      Fees = @Fees
 WHERE ID = @ID"; 

            SqlCommand command = new SqlCommand (Qurey, connection);

            command.Parameters.AddWithValue ("@ID", ID);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Description", Desc);
            command.Parameters.AddWithValue("@Fees", Fees); 

            try
            {
                connection.Open();
                RowEffected = command.ExecuteNonQuery(); 
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { connection.Close(); }

            return RowEffected >  0 ;
            
        }

    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Data_Access_Layer.LicensesClassesDataLayer
{
    internal class LicensesClassesDataLayer
    {
        public static DataTable GetAllLicensesClass()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccess.Connection);

            string Query = "SELECT * FROM LicenseClasses"; 

            SqlCommand command = new SqlCommand (Query, connection);

            try
            {
                connection.Open();

             SqlDataReader reader = command.ExecuteReader();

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


        public static bool FindLicenses ( int ID , ref string ClassName , ref string ClassDescription , ref byte MinimumAllowedAge , ref decimal Fees  , ref byte DefaultValidityLength)
        {
            bool isFind = false;

            SqlConnection connection = new SqlConnection (DataAccess.Connection);

            string Qurey = "SELECT *FROM LicenseClasses WHERE LicenseClassID = @ID";

            SqlCommand command = new SqlCommand(Qurey, connection);

            command.Parameters.AddWithValue ("@ID" , ID );

            try
            {
                connection.Open ();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ClassName = (string)reader["ClassName"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValidityLength = (byte)reader["DefaultValidityLength"];
                    Fees = (decimal)reader["ClassFees"];

                    reader.Close ();    
                    isFind = true;
                }
                else
                {
                    isFind = false;
                }
            }catch (Exception ex) { Console.WriteLine(ex.Message ); }   
            finally { connection.Close(); }
            return isFind; 
        }
    }
}

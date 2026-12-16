using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Data_Access_Layer.CountryData
{
    internal class CountryDataLayer
    {

        public static DataTable GetAllCountry ()
        {
            DataTable dt  = new DataTable ();

            SqlConnection connection = new SqlConnection(DataAccess.Connection); 

            

            string Query = "SELECT CountryName FROM Countries ORDER BY CountryName";
            
            SqlCommand command = new SqlCommand(Query, connection);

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
            catch (Exception ex) {Console.WriteLine(ex.ToString());}
            finally {connection.Close();}
            
            return dt ;
        }

    }
}

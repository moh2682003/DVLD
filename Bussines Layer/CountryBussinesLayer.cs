using DVLD.Data_Access_Layer.CountryData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Bussines_Layer.Country
{
    internal class CountryBussinesLayer
    {
        public static DataTable GetAllCountry ()
        {
            return CountryDataLayer.GetAllCountry ();
        }
    }
}

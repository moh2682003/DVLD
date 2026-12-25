using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Data_Access_Layer
{
    internal class DataAccess
    {
        public static string Connection =
            ConfigurationManager.ConnectionStrings["DVLDConnection"]?.ConnectionString;
    }
}

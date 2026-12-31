using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Helpers
{
    internal class FilterHelper
    {

        public static void ApplyFilter(string columnName, string value , DataView dv)
        {
            if (dv == null) return;


            if (string.IsNullOrWhiteSpace(value))
            {
                dv.RowFilter = "";
                return;
            }
            DataColumn col = dv.Table.Columns[columnName];

            if (col == null)
                return;
            if (col.DataType == typeof(int))
            {
                if (int.TryParse(value.Trim(), out int number))
                    dv.RowFilter = $"[{columnName}] = {number}";
                else
                    dv.RowFilter = "";

                return;
            }

            string SafeValue = value.Trim().Replace("'", "''");

            dv.RowFilter = $"[{columnName}] LIKE '{SafeValue}%'";


        }
    }

}


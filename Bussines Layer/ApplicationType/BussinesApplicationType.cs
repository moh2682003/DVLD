using DVLD.Data_Access_Layer.ApplicationType;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Bussines_Layer.ApplicationType
{

    public class clsApplicationType
    {
        public int ID { get; set; }

        public string Title { get; set; }

        public decimal Fees { get; set; }

        public clsApplicationType(int id, string title, decimal fees)
        {
            this.ID = id;
            this.Title = title;
            this.Fees = fees;
        }

        public static DataTable GetAllApplcationType()
        {
            return ApplictionTypeDataLayer.GetAllApplicatioType();
        }

        public static clsApplicationType FindApplicationByID(int id)
        {
            string Title = string.Empty;
            decimal Fees = 0;

            if (ApplictionTypeDataLayer.FindApplicatioType(id, ref Title, ref Fees))
                return new clsApplicationType(id, Title, Fees);

            return null;
        }

        private static bool UpdateApplicationType(int ID, string Title, decimal Fees)
        {
            return ApplictionTypeDataLayer.UpDateApplicationType(ID, Title, Fees);
        }

        public bool Update ()
        {
            return UpdateApplicationType(this.ID, this.Title, this.Fees);
        }



    }
}


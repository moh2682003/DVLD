using DVLD.Data_Access_Layer.TestType;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Bussines_Layer.TestType
{
   public class clsTestType
    {
        public int ID {  get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public decimal Fees { get; set; }

        public clsTestType(int id , string title , string Des , decimal fees)
        {
            this.ID = id;
            this.Title = title;
            this.Description = Des;
            this.Fees = fees;
        }

        public static DataTable GetAllTestType ()
        {
            return TestTypeDataLayer.GetAllTestType();  
        }

       public static clsTestType FindTestTypeByID(int ID)
        {
            string Title = string.Empty , Description = string.Empty ;
            decimal Fees = 0 ;

            if (TestTypeDataLayer.FindTestType(ID ,ref Title ,ref Description ,ref Fees))
                return new clsTestType (ID ,Title ,Description ,Fees);

            return null; 
        }

        bool _UpDateTestType (int ID , string title , string Des , decimal Fees)
        {
            return TestTypeDataLayer.UpDateTestType(ID ,title ,Des ,Fees);
        }

        public bool Update ()
        {
            return _UpDateTestType(this.ID , this.Title ,this.Description ,this.Fees);
        }

    }
        
}

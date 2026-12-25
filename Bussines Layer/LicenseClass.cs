using DVLD.Data_Access_Layer.LicensesClassesDataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Bussines_Layer.LicencesClasses
{
    public class clsLicenseClass
    {
         public int LicenseClassID {  get; set; }

        public string ClassName { get; set; }

        public string ClassDescription { get; set; }

        public byte MinimumAllowedAge { get; set; }

        public byte DefaultValidityLength  { get; set; }

        public decimal ClassFees { get; set; }

        public clsLicenseClass()
        {
            this.LicenseClassID = -1; 
            ClassName = string.Empty;
            ClassDescription = string.Empty;
            MinimumAllowedAge = 0;
            DefaultValidityLength = 0;
            ClassFees = 0;
        }

        clsLicenseClass(int licenseClassID, string className, string classDescription, byte minimumAllowedAge, byte defaultValidityLength, decimal classFees)
        {
            LicenseClassID = licenseClassID;
            ClassName = className;
            ClassDescription = classDescription;
            MinimumAllowedAge = minimumAllowedAge;
            DefaultValidityLength = defaultValidityLength;
            ClassFees = classFees;
        }

        public static DataTable GetAllLicenses ()
        {
            return LicensesClassesDataLayer.GetAllLicensesClass(); 
        }

        public static clsLicenseClass FindLicense (int ID)
        {
            string ClassName = string.Empty , ClassDescription = string.Empty;
            byte minimumAllowedAge = 0 , defaultValidityLength = 0;
            decimal Fees = 0;

            if (LicensesClassesDataLayer.FindLicenses(ID , ref ClassName , ref ClassDescription , 
                ref minimumAllowedAge , ref Fees  , ref defaultValidityLength))
            { 
                return new clsLicenseClass(ID , ClassName , ClassDescription , minimumAllowedAge, defaultValidityLength , Fees);
            }
            return null;
        }

    }
}

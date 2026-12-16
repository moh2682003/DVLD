using DVLD.Data_Access_Layer.Application;
using DVLD.UserPresntion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Bussines_Layer.Application
{
    public class clsApplication
    {
       public  int ApplicationID {  get; set; }

        public int ApplicantPersonID { get; set; }

        public int ApplicationTypeID { get; set; }

        public byte ApplicationStatus { get; set; }

        public DateTime ApplicationDate { get; set; }

        public DateTime LastStatusDate {  get; set; }
    
        public decimal PaidFees { get; set; }

        public int CreatedUserID { get; set; }

        enum enMode { AddNew = 1, UpDate = 2 };

        enMode _Mode = enMode.AddNew;

        clsApplication (int applicationID, int applicationPersonID, int applicationTypeID, byte applicationStatus, DateTime applicationDate, DateTime lastStatusDate, decimal paidFees, int createdUserID, enMode mode)
        {
            this.ApplicationID = applicationID;
            this.ApplicantPersonID = applicationPersonID;
            this.ApplicationTypeID = applicationTypeID;
            this.ApplicationStatus = applicationStatus;
            this.ApplicationDate = applicationDate;
            this.LastStatusDate = lastStatusDate;
            this.PaidFees = paidFees;
            this.CreatedUserID = createdUserID;
            this._Mode = mode;
        }

       public clsApplication()
        {
            ApplicationID = -1;
            ApplicantPersonID = -1; ApplicationTypeID = -1;
            _Mode = enMode.AddNew;
            ApplicationDate = DateTime.Now;
            LastStatusDate = DateTime.Now; PaidFees = 0;
            ApplicationStatus = 1;
            CreatedUserID = -1; 
        }

        bool _AddNewApplication ()
        {    
           
            ApplicationID = ApplicationDataLayer.AddNewApplication(this.ApplicantPersonID, this.ApplicationDate,
            this.ApplicationTypeID, this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedUserID ) ;
            
            return ApplicationID != -1 ;
        }

        bool _UpdateApplication ()
        {
            return ApplicationDataLayer.UpDateApplication(this.ApplicationID, this.ApplicationStatus, this.LastStatusDate
                , PaidFees); 
        }

       
        public bool Save ()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplication())
                    {
                       _Mode =  enMode.UpDate; 
                        return true ;
                    }
                    break; 
                case enMode.UpDate:
                    return _UpdateApplication ();
            }
            return false ;
        }

    }


}

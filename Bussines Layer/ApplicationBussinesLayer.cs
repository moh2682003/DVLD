using DVLD.Bussines_Layer.LicencesClasses;
using DVLD.Data_Access_Layer.Application;
using DVLD.Helpers;
using DVLD.UserPresntion;
using System;
using System.Collections.Generic;
using System.Data;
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

        public enApplicationStatus ApplicationStatus { get; set; }

        public DateTime ApplicationDate { get; set; }

        public DateTime LastStatusDate {  get; set; }
    
        public decimal PaidFees { get; set; }

        public int CreatedUserID { get; set; }

        enum enMode { AddNew = 1, UpDate = 2 };

        enMode _Mode = enMode.AddNew;

        clsApplication (int applicationID, int applicationPersonID, int applicationTypeID, enApplicationStatus applicationStatus, DateTime applicationDate, DateTime lastStatusDate, decimal paidFees, int createdUserID)
        {
            this.ApplicationID = applicationID;
            this.ApplicantPersonID = applicationPersonID;
            this.ApplicationTypeID = applicationTypeID;
            this.ApplicationStatus = applicationStatus;
            this.ApplicationDate = applicationDate;
            this.LastStatusDate = lastStatusDate;
            this.PaidFees = paidFees;
            this.CreatedUserID = createdUserID;
            this._Mode = enMode.UpDate;

        }

        public clsApplication()
        {
            ApplicationID = -1;
            ApplicantPersonID = -1; ApplicationTypeID = -1;
            _Mode = enMode.AddNew;
            ApplicationDate = DateTime.Now;
            LastStatusDate = DateTime.Now; PaidFees = 0;
            ApplicationStatus = enApplicationStatus.New;
            CreatedUserID = -1; 
        }

        bool _AddNewApplication ()
        {    
           
            ApplicationID = ApplicationDataLayer.AddNewApplication(this.ApplicantPersonID, this.ApplicationDate,
            this.ApplicationTypeID, (byte)this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedUserID ) ;
            
            return ApplicationID != -1 ;
        }

        bool _UpdateApplication ()
        {
            return ApplicationDataLayer.UpDateApplication(this.ApplicationID, (byte)this.ApplicationStatus, this.LastStatusDate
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

        public static DataTable GetAllApplications ()
        {
            return ApplicationDataLayer.GetAllApplications();
        }

        public static clsApplication FindApplication (int ApplicationID)
        {
            int ApplicatioPersonID = -1, CreatedByUserID = -1, ApplicationTypeID = -1; ;
            enApplicationStatus ApplicationStatus = enApplicationStatus.New; 
            DateTime ApplicationDate = DateTime.Now , LastStatus = DateTime.Now ;
            decimal PaidFees = 0; 
            byte b = (byte)ApplicationStatus;

            if (ApplicationDataLayer.FindApplicationByID(ApplicationID , ref ApplicatioPersonID, ref ApplicationDate,
              ref ApplicationTypeID ,ref  b , ref LastStatus , ref PaidFees , 
              ref CreatedByUserID ))
            {
                ApplicationStatus = (enApplicationStatus)b;
                return new clsApplication(ApplicationID, ApplicatioPersonID, ApplicationTypeID,
                      ApplicationStatus, ApplicationDate, LastStatus, PaidFees, CreatedByUserID ); 
            }
            return null; 
        }

        public static bool DoseApplicationActive (int ApplicantPersonID ,int LicenseClassID)
        {
            return ApplicationDataLayer.DosePersonHaveSameActiveApplication(ApplicantPersonID, LicenseClassID);
        }

    }


}

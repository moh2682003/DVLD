using DVLD.Bussines_Layer.Application;
using DVLD.Bussines_Layer.LicencesClasses;
using DVLD.Data_Access_Layer;
using System;
using System.Data;

namespace DVLD.Bussines_Layer
{
   public enum enMode { AddNew = 1 ,  Update = 2 } 

    public class clsLocalDrivingLicenseApplication : clsApplication
    {
        public int LocalDrivingLicenseApplicationID {  get; set; }

        public int LicenseClassID { get; set; }

        public enMode Mode;
        public clsLocalDrivingLicenseApplication ()
        {
            LocalDrivingLicenseApplicationID = -1; 
            LicenseClassID = -1;
            Mode = enMode.AddNew;
        }

        clsLocalDrivingLicenseApplication(int localDrivingLicenseApplicationID , int application,int licenseClassID)
        {
            LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            LicenseClassID = licenseClassID;
            Mode = enMode.Update;
        }

        public static DataTable GetAllLocalDrivingLicenseApplication ()
        {
            return LocalDrivingLicenseApplicationsDataLayer.GetAllLocalDrivingLicenseApplications();
        }

        bool _AddNewLocalDrivingLicenseApplication ()
        {
            LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationsDataLayer.AddNewLocalDrivingLicenseApplications(ApplicationID, LicenseClassID); 

            return LocalDrivingLicenseApplicationID != -1;
        }

        bool _UpdateLocalDrivingLicenseApplication()
        {
            return LocalDrivingLicenseApplicationsDataLayer.UpdateLocalDrivingLicenseApplicationsByID(LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID);
        }

       public bool Save ()
        {

            if (Mode == enMode.AddNew)
            {
                if(!base.Save())
                    return false;
                if (!_AddNewLocalDrivingLicenseApplication())
                    return false;
                if (base.ApplicationID <= 0 )
                    return false;

                Mode = enMode.Update;
                return true;
            }

            if(!base.Save() ) return false;

            return _UpdateLocalDrivingLicenseApplication ();

        }

        void _CopyBaseApplication(clsApplication application)
        {
            this.ApplicantPersonID = application.ApplicantPersonID;
            this.ApplicationID = application.ApplicationID;
            this.ApplicationDate = application.ApplicationDate;
            this.ApplicationStatus = application.ApplicationStatus;
            this.ApplicationTypeID = application.ApplicationTypeID;
            this.CreatedUserID = application.CreatedUserID;
            this.LastStatusDate = application.LastStatusDate;
            this.PaidFees = application.PaidFees;
        }

        public static clsLocalDrivingLicenseApplication FindLocalDrivingLicenseApplicationID(int LocalDrivingLicenseApplicationID)
        {
            int ApplicationID = -1 , LicenseClassID = -1 ;

            if (!LocalDrivingLicenseApplicationsDataLayer.FindLocalDrivingLicenseApplicationsID(LocalDrivingLicenseApplicationID , ref ApplicationID , ref LicenseClassID)) 
                return null;

            clsApplication application = clsApplication.FindApplication(ApplicationID);

            if (application == null) return null;

            clsLocalDrivingLicenseApplication localApplication = new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID);

            localApplication._CopyBaseApplication(application);

            return localApplication; 

        }

        public static clsLocalDrivingLicenseApplication FindByApplicationID (int ApplicationID)
        {
            int LocalDrivingLicenseApplicationID = -1  , LicenseClassID = -1 ;

            if (!LocalDrivingLicenseApplicationsDataLayer.GetApplicationsByID(ref LocalDrivingLicenseApplicationID ,ApplicationID , ref LicenseClassID))
                return null;

            clsApplication application = clsApplication.FindApplication(ApplicationID);

            if (application == null)
                return null;

            clsLocalDrivingLicenseApplication localApplication = new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID);

            localApplication._CopyBaseApplication(application);

            return localApplication;
        }
    }


}

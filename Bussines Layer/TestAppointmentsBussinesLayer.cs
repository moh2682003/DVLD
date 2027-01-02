using DVLD.Data_Access_Layer;
using DVLD.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Bussines_Layer
{
   public class clsTestAppointments
   {
       public int TestAppointmentID {  get; set; }

       public int TestTypeID { get; set; }

       public int LocalDrivingAppID { get; set; }

       public DateTime AppointmentDate { get; set; }
        
       public decimal PaidFees { get; set; }

       public int CreatedUser {  get; set; }

       public bool IsLocked { get; set; }

       public int? RetakeTest {  get; set; }

       public enMode Mode = enMode.AddNew;

       public  clsTestAppointments ()
        {
            this.TestAppointmentID = -1; 
            this.TestTypeID = -1;
            this.LocalDrivingAppID = -1;
            this.AppointmentDate = DateTime.Now;
            this.PaidFees = 0; 
            this.CreatedUser = -1;
            this.IsLocked = false;
            this.RetakeTest = null ;
            Mode = enMode.AddNew;
        }

        clsTestAppointments (int testAppointmentID , int testTypeID , int localDrivingID , DateTime appointmentDate 
            , decimal paidFees , int createdUser , bool isLocked , int ? retkeTest )
        {
            this.TestAppointmentID = testAppointmentID;
            this.TestTypeID = testTypeID;
            this.LocalDrivingAppID =localDrivingID;
            this.AppointmentDate = appointmentDate;
            this.PaidFees = paidFees;
            this.CreatedUser = createdUser;
            this.IsLocked = isLocked;
            this.RetakeTest = retkeTest;
            Mode = enMode.Update;
        }

        bool _AddNewTestAppo ()
        {
            TestAppointmentID = TestAppointmentsDataLayer.AddTestAppointments(this.TestAppointmentID , 
                this.TestTypeID , this.LocalDrivingAppID , this.AppointmentDate , this.PaidFees , 
                this.CreatedUser , this.IsLocked , this.RetakeTest );

            return TestAppointmentID != -1;  
        }

        bool _UpdateTestAppo ()
        {
            return TestAppointmentsDataLayer.UpDateAppointments(this.TestAppointmentID,
                this.TestTypeID, this.LocalDrivingAppID, this.AppointmentDate, this.PaidFees,
                this.CreatedUser, this.IsLocked, this.RetakeTest); 
        }

        public bool Save ()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                   if ( _AddNewTestAppo())
                   {
                        Mode = enMode.Update;
                        return true;
                   }
                   else return false;

                case enMode.Update:
                   return _UpdateTestAppo();
            }

            return false;   
        }

        public static clsTestAppointments FindTestAppo (int TestAppoID) 
        {
            int TestTypeID = -1, LocalDrivingAppID = -1, CreatedUserID = -1;  
            int?  RetakeTestID = null  ;

            decimal PaidFees = 0; 

            bool IsLocked = false;

            DateTime TestAppoDate = DateTime.Now;

            if (TestAppointmentsDataLayer.FindAppointments(TestAppoID , ref TestTypeID ,ref LocalDrivingAppID
                 , ref TestAppoDate , ref PaidFees , ref CreatedUserID , ref IsLocked,ref RetakeTestID  ))
            {
                return new clsTestAppointments (TestAppoID, TestTypeID , LocalDrivingAppID , TestAppoDate ,
                    PaidFees ,CreatedUserID , IsLocked ,RetakeTestID );
            }
            else return null;
        }

        public  DataTable ShowScreen()
        {
            return TestAppointmentsDataLayer.ScreenAppointments(this.LocalDrivingAppID ,this.TestTypeID ); 
        }
        
        public static bool ? HasOppenAppo ( int LocalAppID  , int TestTypeID)
        {
            return TestAppointmentsDataLayer.HasOpenAppointments(LocalAppID, TestTypeID);
        }

        public static int TrailCount(int LocalAppID, int TestTypeID)
        {
            return TestAppointmentsDataLayer.TrialCount(LocalAppID, TestTypeID);
        }
        public static bool? HasPassedtest ( int LocalAppID , int TestTypeID )
        {
            return TestAppointmentsDataLayer.HasPassedTest(LocalAppID, TestTypeID);
        }

   }
}

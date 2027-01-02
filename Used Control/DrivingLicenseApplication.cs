using DVLD.Bussines_Layer;
using DVLD.Bussines_Layer.LicencesClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Used_Control
{
    public partial class DrivingLicenseApplication : UserControl
    {
        public clsLocalDrivingLicenseApplication app;
      
        clsLicenseClass appClass; 
        public DrivingLicenseApplication()
        {
           
            InitializeComponent();
          
        }

        public void LoadAppInfo (int appID )
        {

            
            app = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationID(appID);
            if (app != null)
            {

                laDLappID.Text = app.LocalDrivingLicenseApplicationID.ToString();
                appClass = clsLicenseClass.FindLicense(app.LicenseClassID);
                if (appClass != null)
                {
                    laAppForLic.Text = appClass.ClassName;
                }
                //Edit this Part 
                laPassedTest.Text = "Not Yet";
            }
            

            
        }

        private void DrivingLicenseApplication_Load(object sender, EventArgs e)
        {

        }

        private void liShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           // Form frm  = new 
        }
    }
}

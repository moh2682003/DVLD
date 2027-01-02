using DVLD.Bussines_Layer.Application;
using DVLD.Bussines_Layer.ApplicationType;
using DVLD.Bussines_Layer.TestType;
using DVLD.Helpers;
using PersonBussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UsersBussinesLayer;

namespace DVLD.Used_Control
{
    public partial class ApplicationBasicInfo : UserControl
    {
        clsApplication application;

        clsPerson applicate; 
        public ApplicationBasicInfo()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfo (int appID)
        {
            application = clsApplication.FindApplication(appID);

            if (application != null)
            {
                laID.Text = appID.ToString();
                laStatus.Text = application.ApplicationStatus.ToString();
                laFees.Text = application.PaidFees.ToString();
                clsApplicationType Type = clsApplicationType.FindApplicationByID(application.ApplicationTypeID);
                if (Type != null)
                {
                    laType.Text = Type.Title; 
                }
                else { MessageBox.Show("Type Not Found");  }
                   applicate  = clsPerson.FindByID(application.ApplicantPersonID);

                if (applicate != null)
                {
                    laApplicate.Text = applicate.FirstName + " " + applicate.MidName + " " + applicate.LastName;
                }
                else { MessageBox.Show("applicate Not Found"); }

                laDate.Text = application.ApplicationDate.ToString();
                laStatusDate.Text = application.LastStatusDate.ToString();
                clsUser CreatedUser = clsUser.FindUserByID(application.CreatedUserID);
                if (CreatedUser != null)
                {
                    laCreatedUser.Text = CreatedUser.UserName;
                }
                else { MessageBox.Show("User Not Found"); }

            }
        }

        private void liViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new PersonDetailsForm(applicate.PersonID); 
            frm.ShowDialog();
        }
    }
}

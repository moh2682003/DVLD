using DVLD.Bussines_Layer;
using DVLD.Bussines_Layer.Application;
using DVLD.Bussines_Layer.ApplicationType;
using DVLD.Bussines_Layer.Country;
using DVLD.Bussines_Layer.LicencesClasses;
using DVLD.Helpers;
using DVLD.Used_Control;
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
using System.Xml.Linq;
using UsersBussinesLayer;

namespace DVLD.UI.LocalDriverLicense
{
    
    public partial class NewLocalDriverLicenses : Form
    {

        clsApplicationType NewApplicationType;

        int NewLocal = (int)enApplicationType.NewLocalDriving ;
   

        clsLocalDrivingLicenseApplication app = new clsLocalDrivingLicenseApplication();

        public NewLocalDriverLicenses(int UserID)
        {
            InitializeComponent();

            
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }



        private void NewLocalDriverLicenses_Load(object sender, EventArgs e)
        {
            btNext.Enabled = false; 
            personFinder1.PersonFound += personFinder1_PersonFound;
            NewApplicationType = clsApplicationType.FindApplicationByID(NewLocal);
            btSave.Enabled = false;
        }

        bool _allowTap = false;

        

        void _LoadLicensesClasses()
        {

            DataTable dt = clsLicenseClass.GetAllLicenses();

            foreach (DataRow Row in dt.Rows)
            {
                cbLicenseClass.Items.Add(Row["ClassName"].ToString());
            }

            cbLicenseClass.DataSource = dt;
            cbLicenseClass.DisplayMember = "ClassName";
            cbLicenseClass.ValueMember = "LicenseClassID";

        }

        void _LoadApplicationInfo()
        {
            
            laID.Text = "[?????]";
            laAppDate.Text = DateTime.Now.ToString("yyyy/MM/dd");
            laAppFees.Text = NewApplicationType.Fees.ToString();   
            _LoadLicensesClasses();
            laAppCreatedUser.Text = clsGlobalUser.GlobalUser.UserName;
           
        }

        private void personFinder1_PersonFound(int PersonID)
        {
            bool found = PersonID > 0;

            btNext.Enabled = found;
            _allowTap = found;


        }

         private bool CanProceedToNextStep()
        {
            if (personFinder1.PersonID <= 0 )
                return false;

            return true; 
        }



        private void btClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void personFinder1_Load(object sender, EventArgs e)
        {

        }

        private void btSave_Click(object sender, EventArgs e)
        {

            int personID = personFinder1.PersonID;
            int classID = (int)cbLicenseClass.SelectedValue;
            clsPerson person = clsPerson.FindByID(personID);

            clsLicenseClass l = clsLicenseClass.FindLicense(classID);

            if (person.Age < l.MinimumAllowedAge)
            {
                MessageBox.Show("This Age Cant be Have this Licenses");
                return; 
            }

            if (clsApplication.DoseApplicationActive(personID, classID))
            {
                MessageBox.Show("this Person Have Activted Request");
                return; 
            }

            app.ApplicantPersonID = personFinder1.PersonID; 
            app.ApplicationDate = DateTime.Now;
            app.CreatedUserID = clsGlobalUser.GlobalUser.UserID;
            app.LicenseClassID = (int)cbLicenseClass.SelectedValue;
            app.ApplicationTypeID = NewApplicationType.ID; 
            app.PaidFees = NewApplicationType.Fees;

            if (!app.Save())
            {
                MessageBox.Show("Somthing Wrong!!");
                return;
            }
            else
            {
                MessageBox.Show("Saved Suuc Request With Number [" + app.ApplicationID.ToString() +  "]" ); 
                btSave.Enabled = false;
                laID.Text = app.ApplicationID.ToString();
            }


        }

        private void btNext_Click(object sender, EventArgs e)
        {
           if (CanProceedToNextStep())
            {
                _allowTap = true;
                tabControl1.SelectedIndex = 1; 
                _allowTap = false;
                 _LoadApplicationInfo();
                btNext.Enabled = false;
                btSave.Enabled = true;
            }
            
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if ( !_allowTap)
            {
                e.Cancel = true;
            }
        }
    }
}

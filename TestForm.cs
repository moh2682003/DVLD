using DVLD.ApplicationType;
using DVLD.Bussines_Layer.ApplicationType;
using DVLD.Bussines_Layer.LicencesClasses;
using DVLD.Bussines_Layer.TestType;
using DVLD.Data_Access_Layer.ApplicationType;
using DVLD.Data_Access_Layer.LicensesClassesDataLayer;
using DVLD.Data_Access_Layer.TestType;
using DVLD.Data_Access_Layer.UserData;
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

namespace DVLD
{
    public partial class TestForm : Form
    {
        public TestForm()
        {
            InitializeComponent();
        }

         void TestDelegate (string Test)
        {
            textBox1.Text = Test;
        }

        private void TestForm_Load(object sender, EventArgs e)
        {
           
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RememberMeHelper.DeleteLoginInfo(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = clsLicenseClass.GetAllLicenses(); 

        }

        private void button3_Click(object sender, EventArgs e)
        {

            string ClassName = string.Empty, ClassDescription = string.Empty;

            byte Age = 0, Min = 0, defult = 0;
            decimal fees  = 0 ;

           clsLicenseClass l =  clsLicenseClass.FindLicense(99);

            MessageBox.Show(l.ClassName + " " + l.ClassDescription +   " " + l.MinimumAllowedAge.ToString() + " " + l.ClassFees.ToString() + " " + l.DefaultValidityLength
                .ToString()); 
        }
    }
}

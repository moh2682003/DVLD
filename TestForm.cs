using DVLD.ApplicationType;
using DVLD.Bussines_Layer.Application;
using DVLD.Bussines_Layer.ApplicationType;
using DVLD.Bussines_Layer.LicencesClasses;
using DVLD.Bussines_Layer.TestType;
using DVLD.Data_Access_Layer.Application;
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
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ApplicationDataLayer.UpDateApplication(2, 2, DateTime.Now, 25);

        }

        private void button3_Click(object sender, EventArgs e)
        {

            ApplicationDataLayer.AddNewApplication(6055, DateTime.Now, 1, 3, DateTime.Now, 30, 3);

            

           
        }
    }
}

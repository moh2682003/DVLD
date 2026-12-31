using DVLD.ApplicationType;
using DVLD.Bussines_Layer;
using DVLD.Bussines_Layer.Application;
using DVLD.Bussines_Layer.ApplicationType;
using DVLD.Bussines_Layer.LicencesClasses;
using DVLD.Bussines_Layer.TestType;
using DVLD.Data_Access_Layer;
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
            dataGridView1.DataSource = TestAppointmentsDataLayer.ScreenAppointments(1, 1);
        }

        private void button2_Click(object sender, EventArgs e)
        {

             
            if (TestAppointmentsDataLayer.HasOpenAppointments(1, 1) == true )
                MessageBox.Show("HasOpen ");
            else
                MessageBox.Show("Allow"); 
        }

        private void button3_Click(object sender, EventArgs e)
        {





        }

        private void button6_Click(object sender, EventArgs e)
        {

            if (TestAppointmentsDataLayer.HasPassedTest(1, 2) == true)
            {
                MessageBox.Show("Succ");
            }
            else
                MessageBox.Show("Fuck U "); 
        }
    }
}

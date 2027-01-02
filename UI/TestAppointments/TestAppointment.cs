using DVLD.Helpers;
using DVLD.UI.TestAppointments;
using DVLD.Used_Control;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;

namespace DVLD.UI
{
    public partial class TestAppointment : Form
    {
        enTestType TestType; 

        public TestAppointment()
        {
            InitializeComponent();
        }

        private void TestAppointment_Load(object sender, EventArgs e)
        {
            switch (TestType)
            {
                case enTestType.Vision:
                    laTestType.Text = "Vision Test Appointment "; 
                    break;
                case enTestType.Written:
                    laTestType.Text = "Written Test Appointment";
                    break;
                case enTestType.Street:
                    laTestType.Text = "Street Test Appointment";
                    break;
            }
            drivingLicenseApplication1.LoadAppInfo(1);
            applicationBasicInfo1.LoadApplicationInfo(6);
        }

        private void btClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btAdd_Click(object sender, EventArgs e)
        {
            Form frm = new ScheduleTest();
            frm.ShowDialog();
        }
    }
}

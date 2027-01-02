using DVLD.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.UI.TestAppointments
{
    public partial class ScheduleTest : Form
    {
        enTestType TestType;
        public ScheduleTest()
        {
            InitializeComponent();
        }

        private void ScheduleTest_Load(object sender, EventArgs e)
        {
            switch (TestType)
            {
                case enTestType.Vision:
                    pictureBox1.Image = DVLD.Properties.Resources.Vision_Test_32; 
                    break;
                case enTestType.Written:
                    pictureBox1.Image = DVLD.Properties.Resources.Written_Test_32;
                    break;
                case enTestType.Street:
                    pictureBox1.Image = DVLD.Properties.Resources.Street_Test_32;
                    break;
            }
        }
    }
}

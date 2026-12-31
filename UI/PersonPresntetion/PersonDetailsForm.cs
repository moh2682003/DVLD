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

namespace DVLD
{
    public partial class PersonDetailsForm : Form
    {
      
        public PersonDetailsForm(int personID)
        {
            InitializeComponent();

           userControl11.PersonID = personID;
        }

        private void userControl11_Load(object sender, EventArgs e)
        {

        }
    }
}

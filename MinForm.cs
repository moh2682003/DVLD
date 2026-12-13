using DVLD.ApplicationType;
using DVLD.Used_Control;
using DVLD.UserPresntion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD.TestType; 
using System.Windows.Forms;
using UsersBussinesLayer;



namespace DVLD
{
    public partial class MinForm : Form
    {
        clsUser User; 
        
        public MinForm(clsUser user)
        {
            InitializeComponent();

            this.User = user;
        }

       
        private void Form1_Load(object sender, EventArgs e)
        {
            //userControl11.PersonID = 1; 
        }

        private void userControl12_Load(object sender, EventArgs e)
        {

        }

        private void userControl12_Load_1(object sender, EventArgs e)
        {

        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManagePeople frm = new ManagePeople();
            frm .ShowDialog();
        }

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageUser frm = new ManageUser();
            frm .ShowDialog();
        }

        private void drToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void manageApplicationToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frm = new ManageApplicationType();
            frm .ShowDialog();
        }

        private void manageTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ManageTestType(); 
            frm .ShowDialog();
        }

       

        private void userDetilsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new UserDetails(User.UserID);
            frm .ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ChangePassword(User.UserID);
            frm .ShowDialog();
        }
    }
}

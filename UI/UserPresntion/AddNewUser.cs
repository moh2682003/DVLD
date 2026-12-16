using DVLD.Person_Presntetion;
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
using UsersBussinesLayer;

namespace DVLD.UserPresntion
{
    public partial class AddNewUser : Form
    {

        clsUser NewUser = new clsUser();
        bool _IsEdit = false;



        public AddNewUser(int UserID)
        {
            InitializeComponent();
            LoadUserInfo(UserID);
           SetMode();

        }

        void SetMode ()
        {
            if(NewUser.UserID != -1 )
            {
                _allowTab2 = true;
                tabControl1.TabPages.Remove(tabPage1);
                tabControl1.SelectedTab = tabPage2;
                
                txCPassWord.Visible = false; 
                txPassWord .Visible = false;
                
                txPassWord.Text = NewUser.PasswordHash;
                txCPassWord.Text = NewUser.PasswordHash;
            }
        }

        private void AddNewUser_Load(object sender, EventArgs e)
        {
        }

       
        private void btClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        bool _allowTab2 = false;
        private void btNext_Click(object sender, EventArgs e)
        {
            _allowTab2 = true ;
            tabControl1.SelectedTab = tabPage2; 
        }


        private void tabControl1_Selecting_1(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage == tabPage2 && !_allowTab2)
            {
                e.Cancel = true;
            }
        }

        
        private void txCPassWord_Validating(object sender, CancelEventArgs e)
        {
            if (txCPassWord.Text != txPassWord.Text)
            {
                e.Cancel=true;
                errorProvider1.SetError(txCPassWord, "Password not Match ");
                return;
            }
            else if (string.IsNullOrEmpty(txCPassWord.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txCPassWord, "this Filed is Required ");
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txCPassWord, "");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close(); 
        }

        

        private void button3_Click(object sender, EventArgs e)
        {
           
            LoadUserInfo(NewUser.UserID);
        }

        private void txUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txUserName, "UserName Required");
                return;
            }

            if (string.Equals(txUserName.Text, NewUser.UserName, StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = false;
                errorProvider1.SetError(txUserName, "");
                return;
            }

            if (NewUser.IsUserExist(txUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txUserName, "This UserName is Exist");
                return;
            }

            e.Cancel = false;
            errorProvider1.SetError(txUserName, "");
        }

        private void LoadUserInfo (int UserID)
        {
           clsUser User = clsUser.FindUserByID(UserID);
            if (User != null)
            {
                NewUser = User;
                personFinder1.LoadPerson(User.PersonID);
                laUserID.Text = UserID.ToString();
                label1.Text = "UpDate User Info";
                txUserName.Text = User.UserName;
                chIsActive.Checked = User.IsActive;
            }
        }

        private void personFinder1_PersonFound(int PersonID)
        {
            btNext.Enabled = false;
            _allowTab2 = false;

            if (PersonID == -1)
                return;

            if (clsUser.IsPersonHasUser(PersonID))
            {
                MessageBox.Show("This Person Is Already User");
                return;
            }

            btNext.Enabled = true;
            NewUser.PersonID = PersonID;
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                return; 
            NewUser.UserName = txUserName.Text;
            NewUser.PasswordHash = txPassWord.Text;
            NewUser.IsActive = chIsActive.Checked;


            if (NewUser.Save())
            {
                MessageBox.Show("User Save Suuc", "succ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUserInfo(NewUser.UserID);
                personFinder1.FilterEnabled = false;
                btNext.Enabled = false;

            }
            else
                MessageBox.Show("Somthing Wrong ");
           
        }

        private void txPassWord_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txPassWord.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txPassWord, "This Filed Is Required");
                return;
            }
            else
            {
                e.Cancel= false;
                errorProvider1.SetError(txPassWord, "");
            }
        }
    }
}

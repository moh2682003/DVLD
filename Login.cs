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
using UsersBussinesLayer;

namespace DVLD
{
    public partial class Login : Form
    {
        
        public Login()
        {
            InitializeComponent();
        }

        private void btLogin_Click(object sender, EventArgs e)
        {
           
            if (!ValidateChildren())
                return;

            
            if (clsUser.LoginUser(txUserName.Text , PasswordHelper.Hash(txPassword.Text)))
            {
                clsGlobalUser.GlobalUser = clsUser.dFindUserByUserName(txUserName.Text);

                if (clsGlobalUser.GlobalUser.IsActive)
                {
                    if (chRemmberMe.Checked)
                    {
                        RememberMeHelper.SaveLoginInfo(clsGlobalUser.GlobalUser.UserName);
                    }
                    else 
                    {
                        RememberMeHelper.DeleteLoginInfo();
                    }
                        Form frm = new MinForm(clsGlobalUser.GlobalUser);
                        frm.ShowDialog();   
                    txPassword.Text = string.Empty;
                }
                else
                {
                    MessageBox.Show("This User not Activated Pleace Call Admin");
                }

            }
            else
            {
                MessageBox.Show("User Name Or Password Wrong"); 
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            string RuserName = RememberMeHelper.GetLoginInfo();
            if (!string.IsNullOrEmpty(RuserName))
            {
                txUserName.Text = RuserName;
                chRemmberMe.Checked = true;
            }

        }

        private void txUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txUserName,"Enter UserName");
                return; 
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txUserName, "");
            }
        }

        private void txPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txPassword, "Enter Password");
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txPassword, "");

            }
        }
    }
}

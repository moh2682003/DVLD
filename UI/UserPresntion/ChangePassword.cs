using DVLD.Helpers;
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
using UsersBussinesLayer;

namespace DVLD.UserPresntion
{
    public partial class ChangePassword : Form
    {
        
        public ChangePassword(int UserID)
        {
           
          

            InitializeComponent();
            userCard1.LoadUserInfo(clsGlobalUser.GlobalUser.UserID);
            
        }

        bool NotEmptyFiled (object sender, CancelEventArgs e , TextBox textbox)
        {
            if (string.IsNullOrEmpty(textbox.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textbox, "this Filed Required");
                return false;
            }

            return true;
        }

        private void txCurrentPassword_Validating(object sender, CancelEventArgs e)
        {

           
            if (string.IsNullOrEmpty(txCurrentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txCurrentPassword, "Wrong Password !");
                return;
            }


           
             if (PasswordHelper.Hash( txCurrentPassword.Text) != clsGlobalUser.GlobalUser.PasswordHash)
            {
                e.Cancel = false;
                errorProvider1.SetError(txCurrentPassword, "Wrong Password !");
                return;
            }
            e.Cancel = false;
            errorProvider1.SetError(txCurrentPassword, ""); 
        }

        private void txNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txNewPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txNewPassword, "Wrong Password !");
                return;
            }

            e.Cancel = false;
            errorProvider1.SetError(txNewPassword, "");
        }

        private void txConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txConfirmPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txConfirmPassword, "Wrong Password !");
                return;
            }

            else if (txConfirmPassword.Text != txNewPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txConfirmPassword, "Password Not Match");
                return;
            }

            e.Cancel = false;
            errorProvider1.SetError(txConfirmPassword, "");
        }

        bool UserChangePassword (string oldPassword, string newPassword)
        {
            return clsGlobalUser.GlobalUser.ChangePassword(oldPassword, newPassword);
        }

        private void btClose_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Filed Is Required !"); 
                return;
            }    
            if (clsGlobalUser.GlobalUser.ChangePassword(txCurrentPassword.Text, txNewPassword.Text))
            {
                MessageBox.Show("Password Succ Change");
            }
            else
                MessageBox.Show("Somthing Wrong !"); 
        }

        private void userCard1_Load(object sender, EventArgs e)
        {

        }
    }
}

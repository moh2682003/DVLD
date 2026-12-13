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

namespace DVLD.Used_Control
{
    public partial class UserCard : UserControl
    {
        public int UserID { get; set; } 
        public UserCard()
        {
            InitializeComponent();
        }

        public void LoadUserInfo (int userID)
        {
            clsUser CurrentUser = clsUser.FindUserByID(userID);

            if (CurrentUser != null)
            {
               
                laUserName.Text = CurrentUser.UserName;
                if (CurrentUser.IsActive == true)
                    laIsActive.Text = "Yes";
                else laIsActive.Text = "No";
                laUserID.Text = CurrentUser.UserID.ToString();
                personCard1.LoadPersonInfo(CurrentUser.PersonID);
            }
        }

        private void UserCard_Load(object sender, EventArgs e)
        {
           LoadUserInfo(UserID);
        }

        
    }
}

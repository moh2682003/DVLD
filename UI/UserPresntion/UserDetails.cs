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

namespace DVLD.UserPresntion
{
    public partial class UserDetails : Form
    {

        public UserDetails(int UserID)
        {
            InitializeComponent();
            userCard1.LoadUserInfo(UserID);



        }

       
    }
}

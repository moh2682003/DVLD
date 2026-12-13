using DVLD.Data_Access_Layer.UserData;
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

namespace DVLD.UserPresntion
{
    public partial class ManageUser : Form
    {

        DataView dv;
        
        public ManageUser()
        {
            InitializeComponent();
        }

        private void _EnableEdit (DataGridView dv)
        {
            
            dv.Columns["UserName"].ReadOnly = true;
            dv.Columns["PersonID"].ReadOnly = true;
            dv.Columns["UserID"].ReadOnly = true;
            dv.Columns["IsActive"].ReadOnly = false;

        }
        
      private void _Refresh ()
      {
            cbFilterBy.SelectedIndex = 0;
            DataTable dt = clsUser.GetAllUsers();

            dv = new DataView(dt);

            dataGridView1.DataSource = dv;

            _EnableEdit(dataGridView1);

        }

        private void ManageUserForm_Load(object sender, EventArgs e)
        {
            _Refresh ();

        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex != dataGridView1.Columns["IsActive"].Index) return;

            bool isActive = Convert.ToBoolean(dataGridView1.Rows[e.RowIndex].Cells["IsActive"].Value);

            int userid = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["UserID"].Value);
        
            clsUser User = clsUser.FindUserByID(userid);


            if (User == null)
            {
                MessageBox.Show("User not found.");
                return;
            }

            bool OldIsActiveValue = User.IsActive; 
              User.IsActive = isActive;

            if (!User.Save())
            {
                MessageBox.Show("Somthing Wrong", "Save Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                isActive = OldIsActiveValue;
            }



        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txFilterValue.Text = "";
            if (cbFilterBy.SelectedIndex == 0)
            {
                txFilterValue.Visible = false;
                if (dv != null) dv.RowFilter = "";
                
            }
            else
            {
                txFilterValue.Visible = true;
                txFilterValue.Focus();
            }

            if (cbFilterBy.SelectedIndex == 5)
            {
                txFilterValue.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.SelectedIndex = 0; cbIsActive.Focus(); 
            }
            else
            {

                cbIsActive.Visible = false;
            }
        }

        private void txFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (dv == null)
                return;
            if (cbFilterBy.SelectedIndex == 0)
                return;

            FilterHelper.ApplyFilter(cbFilterBy.Text, txFilterValue.Text, dv);

        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool IsActive = false; 
            if (dv == null) return;


            if (cbIsActive.SelectedIndex == 0)
            {
                dv.RowFilter = "";
            }
            else if (cbIsActive.SelectedIndex == 1)
            {
                IsActive = true;
                dv.RowFilter = $"IsActive  = '{IsActive}'";
            }
            else if (cbIsActive.SelectedIndex == 2)
            {
                IsActive = false;
                dv.RowFilter = $"IsActive  = '{IsActive}'";
            }


            
        }

        private void userDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            Form frm = new UserDetails((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void addUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new AddNewUser(-1);
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form frm = new AddNewUser(-1);
            frm.ShowDialog();
            _Refresh();
        }

        private void editUserToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form frm = new AddNewUser((int)dataGridView1.CurrentRow.Cells[0].Value);
            
            frm.ShowDialog();
            _Refresh();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To delete This Person", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                clsUser User = clsUser.FindUserByID((int)dataGridView1.CurrentRow.Cells[0].Value); 
                clsUser.DeleteUser(User.UserID);
            }
            else
                MessageBox.Show("Could not delete this User");
            _Refresh();

        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsUser User = clsUser.FindUserByID((int)dataGridView1.CurrentRow.Cells[0].Value);
           if (User!= null)
            {
                Form frm = new ChangePassword(User.UserID);
                frm.ShowDialog();

            }
        }
    }
}

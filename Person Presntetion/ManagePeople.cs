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
using DVLD;
using DVLD.Used_Control;
using DVLD.Person_Presntetion;
using DVLD.Helpers;
namespace DVLD
{
    public partial class ManagePeople : Form
    {

        DataView dvPeople;

        public ManagePeople()
        {
            InitializeComponent();
        }
       private void _RefreshForm ()
        {
            DataTable dt = clsPerson.GetAllData();

            dvPeople = new DataView(dt);

            cbFilterBy.SelectedIndex = 0;
            dataGridView1.DataSource = dvPeople;
            TotalRecord.Text = dvPeople.Count.ToString();
        }

        private void ManagePeople_Load(object sender, EventArgs e)
        {
                _RefreshForm();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form frm = new AddAndEditPerson(-1);
            frm.ShowDialog();
            _RefreshForm();
        }

        private void cbFilterBy_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            txFilterBy.Text = "";
            if (cbFilterBy.SelectedIndex == 0)
            {
                txFilterBy.Visible = false;
                if (dvPeople != null) dvPeople.RowFilter = "";
            }
            else
            {
                txFilterBy.Visible = true;
                txFilterBy.Focus();
            }

            if (cbFilterBy.SelectedIndex == 7)
            {
                txFilterBy.Visible = false;
                cbGender.Visible = true;
            }
            else
            {
               
                cbGender.Visible = false;
            }
        }

       

        private void txFilterBy_TextChanged(object sender, EventArgs e)
        {
            if (dvPeople == null)
                return;
            if (cbFilterBy.SelectedIndex == 0)
                return; 
            
            FilterHelper.ApplyFilter(cbFilterBy.Text , txFilterBy.Text , dvPeople);


        }

        private void cbGender_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (dvPeople == null) return;

            
           string SelectGender = cbGender.Text.Trim();

            if (string.IsNullOrEmpty(SelectGender) )
            {
                dvPeople.RowFilter = "";
            }
            else
            {
                dvPeople.RowFilter = $"Gender  = '{SelectGender}'";
             
            }
        }

        private void msShowDetails_Click(object sender, EventArgs e)
        {
            Form frm = new PersonDetailsForm((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            Form frm = new AddAndEditPerson(-1);
            frm.ShowDialog();
            _RefreshForm();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
            if (MessageBox.Show("Are You Sure You Want To delete This Person", "Confirm Delete" , MessageBoxButtons.OKCancel , MessageBoxIcon.Warning) ==DialogResult.OK)
            {
                string ImageName = string.Empty;
                int PersonID = (int)dataGridView1.CurrentRow.Cells[0].Value;
                clsPerson person = clsPerson.FindByID(PersonID);
                if (person != null)
                    ImageName = person.ImagePath;

                if (clsPerson.DeletePerson(PersonID) )
                {
                    ImageHelper.DeleteImage(ImageName);
                    MessageBox.Show("Delete Successfully");
                    _RefreshForm();
                }
                else
                    MessageBox.Show("Could not delete this person");
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
       {
           
            int PersonID = (int)dataGridView1.CurrentRow.Cells[0].Value;

            Form frm = new AddAndEditPerson(PersonID);
            frm.ShowDialog();
            _RefreshForm();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dataGridView1.CurrentCell == null)
                e.Cancel = true;
        }
    }
}

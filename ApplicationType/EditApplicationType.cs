using DVLD.Bussines_Layer.ApplicationType;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.ApplicationType
{
    public partial class EditApplicationType : Form
    {
        clsApplicationType ApplicationType;
        public EditApplicationType(int ApplicationID)
        {
            InitializeComponent();

            ApplicationType = clsApplicationType.FindApplicationByID(ApplicationID);

            if (ApplicationType != null)
            {
                LoadInfo();
               
            }
            
        }

        void LoadInfo ()
        {
            laID.Text = ApplicationType.ID.ToString();
            txTitle.Text = ApplicationType.Title; 
            txFees.Text = ApplicationType.Fees.ToString();
         
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Somthing Wrong", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }
            
            ApplicationType.Title = txTitle.Text; 
           if (decimal.TryParse(txFees.Text, out decimal Fees))
                ApplicationType.Fees = Fees;

            if (ApplicationType.Update())
            {
                MessageBox.Show("success Update", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }
            else
            {
                MessageBox.Show("Somthing Wrong", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
           
                
        }

        private void btClose_Click(object sender, EventArgs e)
        {
            Close();    
        }

        private void txTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txTitle.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txTitle, "this Filed Cannot Empty");
                return;
            }

            e.Cancel= false;
            errorProvider1.SetError(txTitle, "");
        }

        private void txFees_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txFees, "this Filed Cannot Empty");
                return;
            }
            if (decimal.TryParse(txFees.Text , out decimal Fees))
            {
                if (Fees < 1 )
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txFees, "Check Fees Again !!!");
                    return;
                }
            }
            else
            {
                e.Cancel = true;
                errorProvider1.SetError(txFees, "Fees Is Number !!!");
                return; 
            }

                e.Cancel = false;
            errorProvider1.SetError(txFees, "");
        }

        private void EditApplicationType_Load(object sender, EventArgs e)
        {

        }
    }
}

using DVLD.Bussines_Layer.TestType;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.TestType
{
    public partial class EditTestType : Form
    {
        clsTestType Test; 

        public EditTestType(int Test)
        {
            InitializeComponent();

            LoadTestType(Test);
        }

        void LoadTestType (int TestID)
        {
            Test = clsTestType.FindTestTypeByID(TestID);

            if (Test != null)
            {
                laID.Text = Test.ID.ToString();
                txTitle.Text = Test.Title.ToString();
                txDescription.Text = Test.Description.ToString();
                txFees.Text = Test.Fees.ToString(); 
            }
        }

        private void EditTestType_Load(object sender, EventArgs e)
        {

        }

        private void btClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Somthing Wrong", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (Test != null)
            {
                Test.Title  = txTitle.Text;
                Test.Description = txDescription.Text;
                if (decimal.TryParse(txFees.Text , out decimal Fees))
                    Test.Fees = Fees;
                if (Test.Update())
                {
                    MessageBox.Show("success Update", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    MessageBox.Show("Somthing Wrong", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txTitle.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txTitle, "this Filed Cannot Empty");
                return;
            }

            e.Cancel = false;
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
            if (decimal.TryParse(txFees.Text, out decimal Fees))
            {
                if (Fees < 1)
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txFees, "Check Fees Again !!!");
                    return;
                } 

            }
            else
            {
                e.Cancel = true;
                errorProvider1.SetError(txFees, "Enter Number");
                return; 
            }

            e.Cancel = false;
            errorProvider1.SetError(txFees, "");
            return;
        }

        private void txDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txDescription.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txDescription, "this Filed Cannot Empty");
                return;
            }

            e.Cancel = false;
            errorProvider1.SetError(txDescription, "");
        }
    }
}

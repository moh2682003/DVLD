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
    public partial class ManageApplicationType : Form
    {

        DataTable dt; 
        public ManageApplicationType()
        {
            InitializeComponent();
        }

        void _Refrech ()
        {
            dt = clsApplicationType.GetAllApplcationType();
            dataGridView1.DataSource = dt;
            _ConfigureGrid();
        }

        private void ManageApplicationType_Load(object sender, EventArgs e)
        {
            _Refrech();
        }

         void _ConfigureGrid()
        {
            dataGridView1.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns["ID"].Width = 80;
            dataGridView1.Columns["Fees"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns["Fees"].Width = 120;
            dataGridView1.Columns["Title"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new EditApplicationType((int)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _Refrech ();
        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
            }
        }
    }
}

using DVLD.Data_Access_Layer.TestType;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.Bussines_Layer.TestType; 

namespace DVLD.TestType
{
    public partial class ManageTestType : Form
    {
        public ManageTestType()
        {
            InitializeComponent();
        }

        void _Refresh ()
        {
            dataGridView1.DataSource = clsTestType.GetAllTestType();
            _ConfigureGrid();
        }

        private void ManageTestType_Load(object sender, EventArgs e)
        {
            _Refresh();
        }



        void _ConfigureGrid()
        {
            dataGridView1.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns["ID"].Width = 80;
            dataGridView1.Columns["Fees"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns["Fees"].Width = 120;
            dataGridView1.Columns["Title"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns["Title"].Width = 200;
            dataGridView1.Columns["Description"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Form frm = new EditTestType((int)dataGridView1.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
                _Refresh();
            }

            else MessageBox.Show("Select Row First"); 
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

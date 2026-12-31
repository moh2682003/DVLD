using DVLD.Bussines_Layer;
using DVLD.Helpers;
using DVLD.UI.LocalDriverLicense;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.UI.DrivingApplication
{
    public partial class LocalDrivingApplication : Form
    {
        DataTable dt = new DataTable();
        DataView dv = new DataView();
        public LocalDrivingApplication()
        {
            InitializeComponent();
        }

        void _EnableFilter ()
        {
            if (cbFilterBy.SelectedIndex != 0)
            {
                txFilterBy.Visible = true;
            }
        }


        readonly Dictionary<string, string> _filterColumns = new Dictionary<string, string>
{
    { "App. ID", "ApplicationID" },
    { "Full Name", "FullName" },
    { "Status", "Status" },
    { "National No", "NationalityNumber" }
};

        void _Refresh()
        {
            txFilterBy.Visible = false; 
            _EnableFilter ();
            cbFilterBy.SelectedIndex = 0;
            dt = clsLocalDrivingLicenseApplication.GetAllApplications();
            dv = new DataView(dt);
            dataGridView1.DataSource = dv; 
            
        }

        private void LocalDrivingApplication_Load(object sender, EventArgs e)
        {
           _Refresh();
           _DataGridDesigen();
        }

        void _DataGridDesigen ()
        {
            if (dataGridView1.Rows.Count > 0)
            {

                // 1. إزالة حرف (ص) وعرض التاريخ فقط بشكل نضيف (يوم/شهر/سنة)
                dataGridView1.Columns[4].DefaultCellStyle.Format = "dd/MM/yyyy";

                // (اختياري) لو عايز الوقت يفضل ظاهر بس بالإنجليزي (AM/PM) بدل (ص/م) استخدم السطر ده بدل اللي فوق:
                // dgvApplications.Columns[4].DefaultCellStyle.Format = "dd/MM/yyyy hh:mm tt";
                // dgvApplications.Columns[4].DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.InvariantCulture;

                // 2. توسيع أول عمودين حاجة بسيطة عشان الهيدر ييجي على سطر واحد
                dataGridView1.Columns[0].FillWeight = 85;  // L.D. AppID
                dataGridView1.Columns[1].FillWeight = 75;  // App. ID


                dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // 1. تغيير أسماء الهيدر لعناوين واضحة بمسافات
                dataGridView1.Columns[0].HeaderText = "L.D.L. AppID";
                dataGridView1.Columns[1].HeaderText = "App. ID";
                dataGridView1.Columns[2].HeaderText = "Driving Class";
                dataGridView1.Columns[3].HeaderText = "Full Name";
                dataGridView1.Columns[4].HeaderText = "Application Date";
                dataGridView1.Columns[5].HeaderText = "Status";
                dataGridView1.Columns[6].HeaderText = "National No.";

                // 2. توزيع عرض الأعمدة عشان تملى المساحة الرمادية الفاضية بالكامل
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // 3. إعطاء مساحة أكبر للأعمدة الطويلة (اسم الرخصة والاسم الكامل)
                dataGridView1.Columns[0].FillWeight = 20;  // رقم الطلب المحلي
                dataGridView1.Columns[1].FillWeight = 20;  // رقم الطلب العام
                dataGridView1.Columns[2].FillWeight = 50; // نوع الرخصة (محتاج مساحة)
                dataGridView1.Columns[3].FillWeight = 50; // الاسم الكامل (محتاج مساحة)
                dataGridView1.Columns[4].FillWeight = 30; // التاريخ
                dataGridView1.Columns[5].FillWeight = 30;  // الحالة
                dataGridView1.Columns[6].FillWeight = 50;  // الرقم القومي
            }
        }

        private void btAddNewApp_Click(object sender, EventArgs e)
        {
            Form frm = new NewLocalDriverLicenses(clsGlobalUser.GlobalUser.UserID);
            frm.ShowDialog();
            _Refresh();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txFilterBy.Text = ""; 

            if (cbFilterBy.SelectedIndex == 0)
            {
                txFilterBy.Visible = false;
                if (dv != null) dv.RowFilter = "";
            }
            else
            {
                txFilterBy.Visible =true;
                txFilterBy.Focus(); 
            }
        }

        private void txFilterBy_TextChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 0)
                return;
            if (dv == null)
                return;

            string columnName;
            if (!_filterColumns.TryGetValue(cbFilterBy.Text.Trim(), out columnName))
                return;

            FilterHelper.ApplyFilter(columnName, txFilterBy.Text, dv);
        }
    }
}

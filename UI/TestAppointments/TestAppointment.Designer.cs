namespace DVLD.UI
{
    partial class TestAppointment
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.applicationBasicInfo1 = new DVLD.Used_Control.ApplicationBasicInfo();
            this.drivingLicenseApplication1 = new DVLD.Used_Control.DrivingLicenseApplication();
            this.laTestType = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btClose = new System.Windows.Forms.Button();
            this.btAdd = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // applicationBasicInfo1
            // 
            this.applicationBasicInfo1.Location = new System.Drawing.Point(12, 273);
            this.applicationBasicInfo1.Name = "applicationBasicInfo1";
            this.applicationBasicInfo1.Size = new System.Drawing.Size(825, 325);
            this.applicationBasicInfo1.TabIndex = 1;
            // 
            // drivingLicenseApplication1
            // 
            this.drivingLicenseApplication1.Location = new System.Drawing.Point(12, 71);
            this.drivingLicenseApplication1.Name = "drivingLicenseApplication1";
            this.drivingLicenseApplication1.Size = new System.Drawing.Size(847, 196);
            this.drivingLicenseApplication1.TabIndex = 0;
            // 
            // laTestType
            // 
            this.laTestType.AutoSize = true;
            this.laTestType.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laTestType.ForeColor = System.Drawing.Color.Red;
            this.laTestType.Location = new System.Drawing.Point(243, 29);
            this.laTestType.Name = "laTestType";
            this.laTestType.Size = new System.Drawing.Size(407, 39);
            this.laTestType.TabIndex = 2;
            this.laTestType.Text = "Type Test Appointments";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 606);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Appointments";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(31, 625);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(828, 117);
            this.dataGridView1.TabIndex = 4;
            // 
            // btClose
            // 
            this.btClose.Location = new System.Drawing.Point(747, 762);
            this.btClose.Name = "btClose";
            this.btClose.Size = new System.Drawing.Size(112, 44);
            this.btClose.TabIndex = 5;
            this.btClose.Text = "Close";
            this.btClose.UseVisualStyleBackColor = true;
            this.btClose.Click += new System.EventHandler(this.btClose_Click);
            // 
            // btAdd
            // 
            this.btAdd.Image = global::DVLD.Properties.Resources.AddAppointment_32;
            this.btAdd.Location = new System.Drawing.Point(773, 575);
            this.btAdd.Name = "btAdd";
            this.btAdd.Size = new System.Drawing.Size(86, 44);
            this.btAdd.TabIndex = 6;
            this.btAdd.UseVisualStyleBackColor = true;
            this.btAdd.Click += new System.EventHandler(this.btAdd_Click);
            // 
            // TestAppointment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(909, 818);
            this.Controls.Add(this.btAdd);
            this.Controls.Add(this.btClose);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.laTestType);
            this.Controls.Add(this.applicationBasicInfo1);
            this.Controls.Add(this.drivingLicenseApplication1);
            this.Name = "TestAppointment";
            this.Text = "Test Appointment";
            this.Load += new System.EventHandler(this.TestAppointment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Used_Control.DrivingLicenseApplication drivingLicenseApplication1;
        private Used_Control.ApplicationBasicInfo applicationBasicInfo1;
        private System.Windows.Forms.Label laTestType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btClose;
        private System.Windows.Forms.Button btAdd;
    }
}
namespace DVLD.Used_Control
{
    partial class DrivingLicenseApplication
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.liShowLicenseInfo = new System.Windows.Forms.LinkLabel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.laDLappID = new System.Windows.Forms.Label();
            this.laPassedTest = new System.Windows.Forms.Label();
            this.laAppForLic = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.liShowLicenseInfo);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.laDLappID);
            this.groupBox1.Controls.Add(this.laPassedTest);
            this.groupBox1.Controls.Add(this.laAppForLic);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(17, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(799, 193);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Driving License Application Info";
            // 
            // liShowLicenseInfo
            // 
            this.liShowLicenseInfo.AutoSize = true;
            this.liShowLicenseInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.liShowLicenseInfo.Location = new System.Drawing.Point(73, 111);
            this.liShowLicenseInfo.Name = "liShowLicenseInfo";
            this.liShowLicenseInfo.Size = new System.Drawing.Size(169, 20);
            this.liShowLicenseInfo.TabIndex = 2;
            this.liShowLicenseInfo.TabStop = true;
            this.liShowLicenseInfo.Text = "Show License Info:";
            this.liShowLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.liShowLicenseInfo_LinkClicked);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(261, 111);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "Passed Test:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(249, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(214, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Application For License:";
            // 
            // laDLappID
            // 
            this.laDLappID.AutoSize = true;
            this.laDLappID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laDLappID.Location = new System.Drawing.Point(136, 43);
            this.laDLappID.Name = "laDLappID";
            this.laDLappID.Size = new System.Drawing.Size(61, 20);
            this.laDLappID.TabIndex = 0;
            this.laDLappID.Text = "[????]";
            // 
            // laPassedTest
            // 
            this.laPassedTest.AutoSize = true;
            this.laPassedTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laPassedTest.Location = new System.Drawing.Point(430, 111);
            this.laPassedTest.Name = "laPassedTest";
            this.laPassedTest.Size = new System.Drawing.Size(61, 20);
            this.laPassedTest.TabIndex = 0;
            this.laPassedTest.Text = "[????]";
            // 
            // laAppForLic
            // 
            this.laAppForLic.AutoSize = true;
            this.laAppForLic.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.laAppForLic.Location = new System.Drawing.Point(511, 43);
            this.laAppForLic.Name = "laAppForLic";
            this.laAppForLic.Size = new System.Drawing.Size(61, 20);
            this.laAppForLic.TabIndex = 0;
            this.laAppForLic.Text = "[????]";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "D.L.App.ID:";
            // 
            // DrivingLicenseApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Name = "DrivingLicenseApplication";
            this.Size = new System.Drawing.Size(828, 259);
            this.Load += new System.EventHandler(this.DrivingLicenseApplication_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.LinkLabel liShowLicenseInfo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label laDLappID;
        private System.Windows.Forms.Label laPassedTest;
        private System.Windows.Forms.Label laAppForLic;
    }
}

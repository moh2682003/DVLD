namespace DVLD.UserPresntion
{
    partial class ChangePassword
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txCurrentPassword = new System.Windows.Forms.TextBox();
            this.txNewPassword = new System.Windows.Forms.TextBox();
            this.txConfirmPassword = new System.Windows.Forms.TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btSave = new System.Windows.Forms.Button();
            this.btClose = new System.Windows.Forms.Button();
            this.userCard1 = new DVLD.Used_Control.UserCard();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 561);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(166, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Current Password:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(27, 608);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "New Password:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(27, 663);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(163, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "Confirm Password";
            // 
            // txCurrentPassword
            // 
            this.txCurrentPassword.Location = new System.Drawing.Point(203, 561);
            this.txCurrentPassword.Name = "txCurrentPassword";
            this.txCurrentPassword.Size = new System.Drawing.Size(245, 22);
            this.txCurrentPassword.TabIndex = 1;
            this.txCurrentPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txCurrentPassword_Validating);
            // 
            // txNewPassword
            // 
            this.txNewPassword.Location = new System.Drawing.Point(203, 606);
            this.txNewPassword.Name = "txNewPassword";
            this.txNewPassword.Size = new System.Drawing.Size(245, 22);
            this.txNewPassword.TabIndex = 2;
            this.txNewPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txNewPassword_Validating);
            // 
            // txConfirmPassword
            // 
            this.txConfirmPassword.Location = new System.Drawing.Point(203, 663);
            this.txConfirmPassword.Name = "txConfirmPassword";
            this.txConfirmPassword.Size = new System.Drawing.Size(245, 22);
            this.txConfirmPassword.TabIndex = 3;
            this.txConfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txConfirmPassword_Validating);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btSave
            // 
            this.btSave.Location = new System.Drawing.Point(794, 700);
            this.btSave.Name = "btSave";
            this.btSave.Size = new System.Drawing.Size(125, 41);
            this.btSave.TabIndex = 4;
            this.btSave.Text = "Save";
            this.btSave.UseVisualStyleBackColor = true;
            this.btSave.Click += new System.EventHandler(this.btSave_Click);
            // 
            // btClose
            // 
            this.btClose.CausesValidation = false;
            this.btClose.Location = new System.Drawing.Point(631, 700);
            this.btClose.Name = "btClose";
            this.btClose.Size = new System.Drawing.Size(125, 41);
            this.btClose.TabIndex = 5;
            this.btClose.Text = "Close";
            this.btClose.UseVisualStyleBackColor = true;
            this.btClose.Click += new System.EventHandler(this.btClose_Click);
            // 
            // userCard1
            // 
            this.userCard1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.userCard1.CausesValidation = false;
            this.userCard1.Location = new System.Drawing.Point(3, 2);
            this.userCard1.Name = "userCard1";
            this.userCard1.Size = new System.Drawing.Size(950, 626);
            this.userCard1.TabIndex = 0;
            this.userCard1.UserID = 0;
            // 
            // ChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(942, 753);
            this.Controls.Add(this.btClose);
            this.Controls.Add(this.btSave);
            this.Controls.Add(this.txConfirmPassword);
            this.Controls.Add(this.txNewPassword);
            this.Controls.Add(this.txCurrentPassword);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.userCard1);
            this.Name = "ChangePassword";
            this.Text = "Change Password:";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Used_Control.UserCard userCard1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txCurrentPassword;
        private System.Windows.Forms.TextBox txNewPassword;
        private System.Windows.Forms.TextBox txConfirmPassword;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btClose;
        private System.Windows.Forms.Button btSave;
    }
}
using DVLD.Bussines_Layer.Country;
using DVLD.Helpers;
using PersonBussinessLayer;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace DVLD
{
    public partial class AddPersonOrUser : UserControl
    {
        public delegate void PersonSavedHandler(int ID);

        public PersonSavedHandler SendBack; 

        enum enMode { AddNew, UpDate };

        enMode _Mode;

        clsPerson _Person = new clsPerson();

        string _OriginalNationalNumber = "";

        string _SelectedImagePath = string.Empty; 

        string _OriginalImage = string.Empty;

        public AddPersonOrUser()
        {
            InitializeComponent();
        }

        private void SetDefultImage()
        {
            pictureBox2.ImageLocation = null;

            if (rdFemale.Checked)
                pictureBox2.Image = DVLD.Properties.Resources.Female_512;
            else
                pictureBox2.Image = DVLD.Properties.Resources.Male_512;
        }

        private void SwitchToAddMode()
        {
            _Person = new clsPerson();
            _Mode = enMode.AddNew;
            _OriginalNationalNumber = "";
            _OriginalImage = string.Empty;
            laHeader.Text = "Add New Person";
            laID.Text = "N/A";
            ImageSet.Text = "Edit Image"; 
            dateTimePicker1.Value = dateTimePicker1.MaxDate;
            rdMale.Checked = true;
            RemoveImage.Visible = false;
            SelectCountry("Egypt");
            SetDefultImage();
        }

        private void FillCountries()
        {
            DataTable dt = CountryBussinesLayer.GetAllCountry();

            cbCountry.Items.Clear();

            foreach(DataRow Row in dt.Rows)
            {
                cbCountry.Items.Add(Row["CountryName"].ToString());
            }
        }

        private void SelectCountry (string CountryName)
        {
            int Index = cbCountry.FindStringExact(CountryName);

            if (Index == -1)
                Index = cbCountry.FindStringExact("Egypt");
            
            cbCountry.SelectedIndex = Index;

        }

        public void loadPersonData(int PersonID)
        {
            FillCountries();
            dateTimePicker1.MaxDate = DateTime.Now.AddYears(-18);

            if (PersonID == -1)
            {
                SwitchToAddMode();
                return;
            }

            _Person = clsPerson.FindByID(PersonID);

            if (_Person == null)
            {
                MessageBox.Show("Somthing Wrong");
                SwitchToAddMode();
                return;
            }

            _Mode = enMode.UpDate;
            _OriginalNationalNumber = _Person.NationalityNumber;
            _OriginalImage = _Person.ImagePath; 
            laHeader.Text = "UpDate Person";
            laID.Text = PersonID.ToString();
            ImageSet.Text = "Edit Image";


            _Person.PersonID = PersonID;
            txFirstName.Text = _Person.FirstName;
            txLastName.Text = _Person.LastName;
            txMidName.Text = _Person.MidName;
            txAddress.Text = _Person.Address;
            SelectCountry(_Person.Country.Trim());
            txNtionalNumber.Text = _Person.NationalityNumber;
            txEmail.Text = _Person.Email;
            txPhone.Text = _Person.Phone;

            if (_Person.DateOfBirthDay > dateTimePicker1.MaxDate)
                dateTimePicker1.Value = dateTimePicker1.MaxDate;
            else
                dateTimePicker1.Value = _Person.DateOfBirthDay;

            if (_Person.Gender.ToLower() == "male")
                rdMale.Checked = true;
            else
                rdFemale.Checked = true;

            string ImageFullPath = ImageHelper.GetFullPath(_Person.ImagePath);

            if (ImageFullPath != string.Empty)
            {
                pictureBox2.ImageLocation = ImageFullPath;
                RemoveImage.Visible = true;
            }
            else
            {
                SetDefultImage();
                RemoveImage.Visible = false;
            }
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Please fix the highlighted fields");
                return;
            }


            string PreviousImage = _Person.ImagePath;

            string NewName =   string.Empty;

            if (!string.IsNullOrEmpty(_SelectedImagePath))
            {
                NewName  = ImageHelper.CopyImage(_SelectedImagePath);
               _Person.ImagePath = NewName;
            }

           

            _Person.FirstName = txFirstName.Text.Trim();
            _Person.LastName = txLastName.Text.Trim();
            _Person.MidName = txMidName.Text.Trim();
            _Person.Address = txAddress.Text.Trim();
            _Person.Country = cbCountry.Text;
            _Person.Email = txEmail.Text.Trim();
            _Person.Phone = txPhone.Text.Trim();
            _Person.DateOfBirthDay = dateTimePicker1.Value;
            _Person.NationalityNumber = txNtionalNumber.Text.Trim();


            if (rdMale.Checked)
                _Person.Gender = "Male";
            else
                _Person.Gender = "Female";

            
            if (_Person.Save())
            {
                MessageBox.Show("Person Save Suuc", "succ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _Mode = enMode.UpDate;
                _OriginalNationalNumber = _Person.NationalityNumber;
                laID.Text = _Person.PersonID.ToString();
                laHeader.Text = "UpDate Person";
                if (_OriginalImage != string.Empty && _Person.ImagePath != _OriginalImage)
                    ImageHelper.DeleteImage(_OriginalImage); 
                _OriginalImage = _Person.ImagePath;
                SendBack?.Invoke(_Person.PersonID);

            }
            else
            {
                if(NewName != string.Empty)
                    File.Delete(ImageHelper.GetFullPath(NewName));
                _Person.ImagePath = PreviousImage; 
                MessageBox.Show("Somthing Wrong", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

        private void ImageSet_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                ImageSet.Text = "Edit Image "; 
                pictureBox2.ImageLocation = dialog.FileName;
                _SelectedImagePath = dialog.FileName;
                RemoveImage.Visible = true; 
            }




        
        }

        private void RemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SetDefultImage();

            _Person.ImagePath = string.Empty;
            _SelectedImagePath = string.Empty;

            RemoveImage.Visible = false;

            ImageSet.Text = "Sit Image";



        }

       private bool isEmpty (TextBox textbox , CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textbox.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textbox, "this Filed is Required");
                return true; 
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textbox, ""); 
                return false; 
            }

        }

        private void txFirstName_Validating(object sender, CancelEventArgs e)
        {
            if (isEmpty(txFirstName, e))
                return;

        }

        private void txMidName_Validating(object sender, CancelEventArgs e)
        {
            if (isEmpty(txMidName, e))
                return;
        }

        private void txLastName_Validating(object sender, CancelEventArgs e)
        {
            if (isEmpty(txLastName, e))
                return;
        }

        private void txNtionalNumber_Validating(object sender, CancelEventArgs e)
        {
           if ( isEmpty(txNtionalNumber, e))
                return;

            string Number = txNtionalNumber.Text;

            if (!Regex.IsMatch(Number.Trim(), @"^[0-9]+$"))
            {
                e.Cancel = true;
                errorProvider1.SetError(txNtionalNumber, "Digits only");
                return;
            }

            if (Number.Length != 14 )
            {
                e.Cancel = true;
                errorProvider1.SetError(txNtionalNumber, "National number must be 14 digits");
                return;
            }

            if ((_Mode == enMode.AddNew && Number != _OriginalNationalNumber) && _Person.IsPersonExist(Number))
            {

                e.Cancel=true;
                errorProvider1.SetError(txNtionalNumber, "This National Number Is Used"); 
                return;
            }

            e.Cancel = false;
            errorProvider1.SetError(txNtionalNumber, "");
        }

        private void txPhone_Validating(object sender, CancelEventArgs e)
        {
            if (isEmpty(txPhone, e))
                return;

            string Phone = txPhone.Text.Trim();

            if (!Regex.IsMatch(Phone, @"^01[0125][0-9]{8}$"))
            {
                e.Cancel = true;
                errorProvider1.SetError(txPhone, "Phone Number 011 , 010 , 012 , 015 ");
                return;
            }

            if (Phone.Length != 11)
            {
                e.Cancel = true;
                errorProvider1.SetError(txPhone, "Number is Wrong"); 
                return;
            }

            e.Cancel = false;
            errorProvider1.SetError(txPhone, ""); 
        }

        private void txEmail_Validating(object sender, CancelEventArgs e)
        {


            string Email = txEmail.Text.Trim();

            if (Email == string.Empty)
            {
                e.Cancel = false;
                errorProvider1.SetError(txEmail, "");
                return;
            }

            if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                e.Cancel = true;
                errorProvider1.SetError(txEmail, "Invalid email");
                return;
            }

            e.Cancel = false;
            errorProvider1.SetError(txEmail, "");
        }

        private void txAddress_Validating(object sender, CancelEventArgs e)
        {
           if ( isEmpty(txAddress, e))
                return;
        }


        private void rdFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pictureBox2.ImageLocation == null) 
            SetDefultImage();
        }

        private void rdMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pictureBox2.ImageLocation == null)
                SetDefultImage();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }
    }
}

using DVLD.Helpers;
using DVLD.Person_Presntetion;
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

namespace DVLD.Used_Control
{
    public partial class PersonCard : UserControl
    {
        public int PersonID { get; set; }

        public PersonCard()
        {
            InitializeComponent();

           
        }


        public void LoadPersonInfo (int personID)
        {
            PersonID = personID;
            clsPerson NewPerson = clsPerson.FindByID(personID);
            if (NewPerson != null)
            {
                laID.Text = personID.ToString();
                laName.Text = NewPerson.FirstName + " " + NewPerson.MidName + " " + NewPerson.LastName;
                laPhone.Text = NewPerson.Phone;
                laEmail.Text = NewPerson.Email;
                laDataOfBirth.Text = NewPerson.DateOfBirthDay.ToString("dd/MM/yyyy");
                laNationility.Text = NewPerson.NationalityNumber.ToString();
                laAddress.Text = NewPerson.Address;
                laCountry.Text = NewPerson.Country;
                laGender.Text = NewPerson.Gender;
                if (laGender.Text == "Male")
                {
                    pictureBox1.Image = DVLD.Properties.Resources.Male_512;
                }
                else
                {
                    pictureBox1.Image = DVLD.Properties.Resources.Female_512;
                }
                pictureBox1.ImageLocation = ImageHelper.GetFullPath(NewPerson.ImagePath);
            }
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            LoadPersonInfo(PersonID);            
        }

        public void Clear()
        {
            PersonID = 0;
            laID.Text = "???";
            laName.Text = "???";
            laPhone.Text = "???";
            laEmail.Text = "???";
            laDataOfBirth.Text = "???"; 
            laNationility.Text = "???";
            laAddress.Text = "???";
            laCountry.Text = "???";
            laGender.Text = "???";
            pictureBox1.Image = DVLD.Properties.Resources.Male_512;
           
            
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new AddAndEditPerson(PersonID);
            frm.ShowDialog();
            LoadPersonInfo(PersonID);
        }
    }
}


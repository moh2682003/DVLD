using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Person_Presntetion
{
    public partial class AddAndEditPerson : Form
    {
       

        public delegate void DataBackEventHandler(int PersonID);
        public DataBackEventHandler DataBack;

        public AddAndEditPerson(int person)
        {
            InitializeComponent();
            userControl11.SendBack += SendPersonID; 
            userControl11.loadPersonData(person);

            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void SendPersonID(int PersonID)
        {
            DataBack?.Invoke(PersonID);
        }

        private void AddAndEditPerson_Load(object sender, EventArgs e)
        {

        }

        private void userControl11_Load(object sender, EventArgs e)
        {

        }
    }
}

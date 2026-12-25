using DVLD.Person_Presntetion;
using PersonBussinessLayer;
using System;
using System.Windows.Forms;

namespace DVLD.Used_Control
{
    public partial class PersonFinder : UserControl
    {
        public delegate void PersonFoundEventHandler(int PersonID);

        public event PersonFoundEventHandler PersonFound;

        public PersonFinder()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 1;
        }

        public int PersonID
        {
            get { return personCard1.PersonID; }
        }

        public bool FilterEnabled
        {
            get { return groupBox1.Enabled; }
            set { groupBox1.Enabled = value; }
        }

        public void LoadPerson(int personID)
        {
            personCard1.LoadPersonInfo(personID);
        }

        private void RaisePersonFound(int personID)
        {
            PersonFound?.Invoke(personID);
        }

        private void btSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                personCard1.Clear();
                RaisePersonFound(-1);
                return;
            }

            clsPerson person = null;

            if (comboBox1.SelectedIndex == 1)
            {
                int id;

                if (!int.TryParse(textBox1.Text, out id))
                {
                    MessageBox.Show("Enter Number");
                    RaisePersonFound(-1);
                    return;
                }

                person = clsPerson.FindByID(id);
            }
            else if (comboBox1.SelectedIndex == 0)
            {
                person = clsPerson.FindPersonByNationalNumber(textBox1.Text);
            }

            if (person == null)
            {
                MessageBox.Show("Not Found");
                personCard1.Clear();
                RaisePersonFound(-1);
                return;
            }

            personCard1.LoadPersonInfo(person.PersonID);
            RaisePersonFound(person.PersonID);
        }

        private void btAdd_Click(object sender, EventArgs e)
        {
            AddAndEditPerson frm = new AddAndEditPerson(-1);
            frm.DataBack += DataBackEvent;
            frm.ShowDialog();
        }

        private void DataBackEvent(int PersonID)
        {
            comboBox1.SelectedIndex = 1;
            textBox1.Text = PersonID.ToString();
            personCard1.LoadPersonInfo(PersonID);
            RaisePersonFound(PersonID);
        }

        private void personCard1_Load(object sender, EventArgs e)
        {

        }
    }
}

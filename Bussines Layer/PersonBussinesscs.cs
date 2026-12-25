using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD.Data_Access_Layer;
using PersonData;


namespace PersonBussinessLayer 
{
    public class clsPerson
    {
        enum enMode { AddNew = 1 , UpDate = 2 };

        enMode Mode = enMode.AddNew;
        public int PersonID { get; set; }
        public string FirstName { get; set; }

        public string MidName { get; set; }

        public string LastName { get; set; }

        public DateTime DateOfBirthDay { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Country { get; set; }

        public string NationalityNumber { get; set; }

        public string ImagePath { get; set; }

        public string Address { get; set; }

        public string Gender { get; set; }

        public int Age { get; set; }
        

        clsPerson(int personID , string firstname , string midname ,string lastname , DateTime dataOfbirth,
           string phone , string email , string country , string nationalitynumber,string imagePath , string Address ,string gender , int age)
        {
            this.PersonID = personID;
            this.FirstName = firstname;
            this.MidName = midname;
            this.LastName = lastname;
            this.DateOfBirthDay = dataOfbirth;
            this.Phone = phone;
            this.Email = email;
            this.Country = country;
            this.NationalityNumber = nationalitynumber;
            this.ImagePath = imagePath;
            this.Address = Address;
            this.Gender = gender;
            this.Mode = enMode.UpDate;
            this.Age = age; 
        }

        public clsPerson()

        {
            this.PersonID = -1;
            this.FirstName = string.Empty;
            this.MidName = string.Empty;
            this.LastName = string.Empty;
            this.DateOfBirthDay= DateTime.Now;
            this.Phone = string.Empty;
            this.Email = string.Empty;
            this.Country = string.Empty;
            this.NationalityNumber = string.Empty;
            this.ImagePath = string.Empty;
            this.Address = string.Empty;
            this.Gender = string.Empty;
            this.Mode = enMode.AddNew;
        }
        public static clsPerson FindByID (int PersonID)
        {
            
            string FirstName = string.Empty, LastName = string.Empty, MidName = string.Empty, Phone = string.Empty,
                Email = string.Empty, nationality = string.Empty, NationalNumber = string.Empty, Address = string.Empty, Gender = string.Empty
                , ImagePath = string.Empty;
            DateTime DateOfBirthDay = DateTime.Now;

            int Age = 0 ;

            if (PersonDataLayer.FindPeopleByID(PersonID,ref FirstName, ref MidName , ref LastName,ref DateOfBirthDay,
                ref Phone, ref Email, ref nationality, ref  NationalNumber, ref  ImagePath , ref Address,ref Gender , ref Age))

                    return new clsPerson(PersonID,FirstName,MidName,LastName, DateOfBirthDay,Phone, Email, nationality, NationalNumber, ImagePath,Address, Gender, Age);
           
            else return null;

          
        }

        private  bool _AddNewPerson ()
        {
            this.PersonID = PersonDataLayer.AddNewPerson(this.FirstName, this.MidName, this.LastName,
                this.DateOfBirthDay, this.Phone, this.Email, this.Country, this.NationalityNumber,
                this.ImagePath, this.Address, this.Gender);

            return this.PersonID != -1;
               
        }

        private  bool _UpDatePerson ()
        {
            return PersonDataLayer.UpDatePerson(this.PersonID, this.FirstName, this.MidName, this.LastName, this.DateOfBirthDay,
                this.Phone, this.Email, this.Country, this.NationalityNumber, this.ImagePath, this.Address
                , this.Gender);
        }

        public  static bool DeletePerson (int Person)
        {
            return PersonDataLayer.DeletePerson(Person);
        }

        public  bool Save ()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                       Mode = enMode.UpDate;
                       return true;
                    }
                    else return false;
                case enMode.UpDate:
                    return _UpDatePerson();
            }
            return false ;
        }

        public static DataTable GetAllData ()
        {
            return PersonDataLayer.GetAllPersons();
        }


        public static clsPerson FindPersonByNationalNumber (string NationalNumber)
        {
            int PersonID = -1;
            string FirstName = string.Empty, MidName = string.Empty, LastName = string.Empty, Phone = string.Empty, Email = string.Empty
                , Country = string.Empty, ImagePath = string.Empty, Address = string.Empty, Gender = string.Empty;

            DateTime BirthDay = DateTime.Now;

            int Age = 0 ; 

            if (PersonDataLayer.FindByNationalNumber(ref PersonID , ref FirstName , ref MidName , ref LastName , ref BirthDay ,
               ref Phone , ref Email , ref Country , NationalNumber , ref ImagePath , ref Address , ref Gender , ref Age ))
                return new clsPerson(PersonID ,  FirstName , MidName , LastName , BirthDay ,
                    Phone , Email ,  Country , NationalNumber , ImagePath,  Address ,   Gender , Age);


            return null;
        }


        public bool IsPersonExist (string NationalNumber)
        {
            return PersonDataLayer.IsPersonExist (NationalNumber);
        }

    }
        

   

}

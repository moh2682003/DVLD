using DVLD.Data_Access_Layer.UserData;
using DVLD.Helpers;
using PersonData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsersBussinesLayer
{
    public class clsUser
    {
        enum enMode { Addnew = 1, UpDate = 2 };

        enMode _Mode = enMode.Addnew;

        public int UserID { get; set; }
        public string UserName { get; set; }

        public string PasswordHash { get; set; }

        public bool IsActive { get; set; }

        public int PersonID { get; set; }

        clsUser(int UserID, string userName, string userPassword, bool isActive, int PersonID)
        {
            this.PersonID = PersonID;
            this.UserID = UserID;
            this._Mode = enMode.UpDate;
            this.UserName = userName;
            this.PasswordHash = userPassword;
            this.IsActive = isActive;
        }

        public clsUser()
        {
            PersonID = -1;
            UserID = -1;
            UserName = string.Empty;
            PasswordHash = string.Empty;
            IsActive = true;

        }

        public static clsUser FindUserByID(int UserID)
        {
            int PersonID = -1;
            bool IsActive = false;

            string UserName = string.Empty, UserPassword = string.Empty;

            if (UserDataLayer.FindUserByID(UserID, ref UserName, ref UserPassword, ref IsActive, ref PersonID))
                return new clsUser(UserID, UserName, UserPassword, IsActive, PersonID);
            else return null;
        }

        public static bool DeleteUser(int UserID)
        {
            return UserDataLayer.DeleteUser(UserID);
        }

        public static DataTable GetAllUsers()
        {
            return UserDataLayer.GetAllUsers();
        }

        bool _AddNewUser()
        {
            string PassWord = this.PasswordHash;
            this.UserID = UserDataLayer.AddNewUser(this.UserName, PasswordHelper.Hash( PassWord), this.IsActive, this.PersonID);
            this.PasswordHash = PasswordHelper.Hash( PassWord );
            return UserID != -1;
        }

        bool _UpDateUser()
        {
            return UserDataLayer.UpDateUser(this.UserID, this.UserName, this.IsActive);
        }

        public bool ChangePassword(string CurrentPassword, string NewPassword)
        {
            if (PasswordHelper.Hash(CurrentPassword) != this.PasswordHash)
                return false;

            string NewHashPassword = PasswordHelper.Hash(NewPassword);

            if (!UserDataLayer.UpDataPassWord(this.UserID, NewHashPassword))
                return false;

            this.PasswordHash = NewHashPassword;
            return true;
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.Addnew:
                    if (_AddNewUser())
                    {
                        _Mode = enMode.UpDate;
                        return true;
                    }
                    else return false;
                case enMode.UpDate:
                    return _UpDateUser();
            }
            return false;
        }

        public  bool IsUserExist(string UserName)
        {
            return UserDataLayer.isUserExistByUserName(UserName);
        }

        public static bool IsPersonHasUser (int PersonID)
        {
           return UserDataLayer.IsUserExistByPerson(PersonID);
        }

        public  static bool LoginUser (string UserName , string PasswordHash)
        {
             int UserID = -1 , PersonID = -1 ;
            bool IsActive = false ;
            return UserDataLayer.Login(UserName, PasswordHash, ref UserID, ref IsActive, ref PersonID);
        }

        public static clsUser dFindUserByUserName(string UserName)
        {
            int PersonID = -1 , UserID = -1 ;
            bool IsActive = false;
            

            string UserPassword = string.Empty;

            if (UserDataLayer.FindUserByUserName(ref UserID, UserName, ref UserPassword, ref IsActive, ref PersonID))
                return new clsUser(UserID, UserName, UserPassword, IsActive, PersonID);
            else return null;
        }
    }
}

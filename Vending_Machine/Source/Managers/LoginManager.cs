using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vending_Machine.Source.Models;

namespace Vending_Machine.Source.Managers
{
    internal class LoginManager
    {
        private readonly Password _password;
        public LoginManager()
        {
            _password = new Password();
        }
        public bool Login(string inputPassword)
        {
            return _password.IsEqual(inputPassword);
        }
        public PasswordChangeResult ChangePassword(string newPassword)
        {
            return _password.ChangePassword(newPassword);
        }

        public PasswordChangeResult ChangePassword(string currentPassword, string newPassword)
        {
            if (!_password.IsEqual(currentPassword))
                return PasswordChangeResult.WrongPassword;

            return _password.ChangePassword(newPassword);
        }
    }
}

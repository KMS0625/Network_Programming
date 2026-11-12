using System;
using System.Collections.Generic;
using System.Linq;
using System.Printing;
using System.Text;
using System.Threading.Tasks;

namespace Vending_Machine.Source.Models
{
    public class Password
    {
        private string _password;

        public Password()
        {
            _password = "ThisIs1!";
        }

        public bool IsEqual(string input)
        {
            return (_password.Equals((input)));
        }

        public PasswordChangeResult ChangePassword(string input)
        {
            if (input.Length < 8)
                return PasswordChangeResult.TooShort;

            if (!input.Any(char.IsDigit))
                return PasswordChangeResult.NoDigit;

            if (!input.Any(c => !char.IsLetterOrDigit(c)))
                return PasswordChangeResult.NoSpecialCharacter;

            _password = input;
            return PasswordChangeResult.Success;
        }
    }
}

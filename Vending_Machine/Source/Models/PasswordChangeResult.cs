using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vending_Machine.Source.Models
{
    public enum PasswordChangeResult
    {
        Success,
        TooShort,
        NoDigit,
        NoSpecialCharacter,
        WrongPassword
    }
}

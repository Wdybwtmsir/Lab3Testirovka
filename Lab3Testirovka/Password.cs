using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3Testirovka
{
public class Password
    {
        private string _password;

        public Password(string password)
        {
            _password = password;
        }

        public bool IsValid()
        {
            if (_password == null) return false;
            if (_password.Length < 6 || _password.Length > 10) return false;

            int digitCount = 0;
            foreach (char c in _password)
                if (char.IsDigit(c)) digitCount++;

            return digitCount >= 2;
        }

        public static string GenerateValidPassword()
        {
            return "a1b2cd";
        }
    }
}
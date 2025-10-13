using System;
using System.Text;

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
            var random = new Random();
            int length = random.Next(6, 11);

            StringBuilder password = new StringBuilder();
            int digitCount = 0;

            for (int i = 0; i < length; i++)
            {
                
                if (length - i == 2 - digitCount) 
                {
                    char digit = (char)random.Next('0', '9' + 1);
                    password.Append(digit);
                    digitCount++;
                }
                else
                {      
                    bool addDigit = random.Next(0, 2) == 0; 
                    if (addDigit)
                    {
                        char digit = (char)random.Next('0', '9' + 1);
                        password.Append(digit);
                        digitCount++;
                    }
                    else
                    { 
                        char letter = (char)random.Next('a', 'z' + 1);
                        password.Append(letter);
                    }
                }
            }   
            return password.ToString();
        }
    }
}
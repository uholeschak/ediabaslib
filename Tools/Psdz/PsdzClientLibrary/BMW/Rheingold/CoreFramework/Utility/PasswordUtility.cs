using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace BMW.Rheingold.CoreFramework.Utility
{
    public static class PasswordUtility
    {
        private const string charsLowerCase = "abcdefghijklmnopqrstuvwxyz";

        private const string charsUpperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private const string numbers = "01234567890123456789";

        private const string symbols = "@#$%&/!?";

        private const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ01234567890123456789@#$%&/!?";

        private static Random random = new Random();

        public static string GeneratePassword(int length)
        {
            string empty = string.Empty;
            do
            {
                empty = new string((from s in Enumerable.Repeat("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ01234567890123456789@#$%&/!?", length)
                    select s[random.Next(s.Length)]).ToArray());
            }
            while (Regex.Matches(empty, "[a-z]").Count < 1 || Regex.Matches(empty, "[0-9]").Count < 1 || Regex.Matches(empty, "[A-Z]").Count < 1 || Regex.Matches(empty, "[@#$%&/!?]").Count < 1);
            return empty;
        }
    }
}

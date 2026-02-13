using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal class PalindromeSentence
    {
        static bool IsPalindromeSentence(string s)
        {
            s = s.ToLower();

            string New = "";
            foreach (char c in s)
            {
                if (char.IsLetterOrDigit(c))
                {
                    New += c;
                }
            }

            int left = 0;
            int right = New.Length - 1;

            while (left < right)
            {
                if (New[left] != New[right])
                    return false;

                left++;
                right--;
            }

            return true;
        }
        static void Main()
        {
            Console.Write("Enter a sentence: ");
            string s = Console.ReadLine();

            bool isPalindrome = IsPalindromeSentence(s);

            if (isPalindrome)
                Console.WriteLine("True");
            else
                Console.WriteLine("False");
        }
    }
}

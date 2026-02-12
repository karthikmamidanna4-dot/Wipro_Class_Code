using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DayOnePractice
{
    internal class palindromecheck
    {
        static void Main()
        {
            Console.WriteLine("Enter a sentence:");
            string sentence = Console.ReadLine();

            string[] words = sentence.Split(' ');

            int count = 0;

            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i].ToLower();
                string reversed = "";

                // reverse the word manually
                for (int j = word.Length - 1; j >= 0; j--)
                {
                    reversed = reversed + word[j];
                }

                // check if palindrome
                if (word == reversed)
                {
                    count++;
                }
            }

            Console.WriteLine("Number of palindrome words: " + count);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DayOnePractice
{
    internal class Alternatereverse
    {
        static void Main()
        {
            Console.WriteLine("Enter a sentence:");
            string sentence = Console.ReadLine();

            string[] words = sentence.Split(' ');

            for (int i = 0; i < words.Length; i++)
            {
                if (i % 2 == 1)
                {
                    string original = words[i];
                    string reversed = "";
                    for (int j = original.Length - 1; j >= 0; j--)
                    {
                        reversed += original[j];
                    }

                    words[i] = reversed;
                }
            }

            Console.WriteLine(string.Join(" ", words));
        }
    }
}

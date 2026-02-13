using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task
{
    internal class Firstnonrep
    {
        static void Main()
        {
            Console.Write("Enter a string: ");
            string s = Console.ReadLine();

            char result = '$';

            for (int i = 0; i < s.Length; i++)
            {
                bool isRepeating = false;
                for (int j = 0; j < s.Length; j++)
                {
                    if (i != j && s[i] == s[j])
                    {
                        isRepeating = true;
                        break;
                    }
                }

                if (!isRepeating)
                {
                    result = s[i];
                    break; 
                }
            }

            Console.WriteLine("First non-repeating character: " + result);
        }
    }
}

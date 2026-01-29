using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VowelConsonant
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the Sentence");
            String sentence = Console.ReadLine();


            int vowelCount = 0;
            int consonantCount = 0;

            for (int i = 0; i < sentence.Length; i++)
            {
                char ch = sentence[i];

                if (ch >= 'A' && ch <= 'Z' || ch >= 'a' && ch <= 'z')
                {
                    if (ch == 'A' || ch == 'E' || ch == 'I' || ch == 'O' || ch == 'U' ||
                        ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
                    {
                        vowelCount++;
                    } else
                    {
                        consonantCount++;
                    }
                }
            }

            Console.WriteLine("Number of Vowels: " + vowelCount);
            Console.WriteLine("Number of Consonents: " + consonantCount);

        }
    }
}

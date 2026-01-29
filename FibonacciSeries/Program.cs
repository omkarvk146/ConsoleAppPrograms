using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FibonacciSeries
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter how many numbers to be returned");
            int num = int.Parse(Console.ReadLine());

            int first = 0;
            int second = 1;

            Console.Write(first + " " + second + " ");
            for (int i = 0; i < num; i++)
            {
                int next = first + second;
                first = second;
                second = next;
                Console.Write(next + " ");
            }
        }
    }
}

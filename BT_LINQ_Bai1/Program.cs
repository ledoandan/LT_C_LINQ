using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305 - 225LTC#02");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            var evenNumbers = from n in numbers
                              where n % 2 == 0
                              select n;

            Console.WriteLine("Cac so chan la:");
            foreach (var n in evenNumbers)
            {
                Console.WriteLine(n);
            }
        }
    }
}

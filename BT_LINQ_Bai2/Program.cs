using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305 - 225LTC#02");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            var s = numbers.Where(p => p >5);
            foreach (int i in s)
            {
                Console.WriteLine("Danh sach so lon hon 5: "+i);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305 - 225LTC#02");

            List<int> list = new List<int>() { 1, 4, 2, 7, 9, 6, 3, 11 };
            Console.WriteLine("Danh sach SX giam dan");
            var sapXep = list.OrderByDescending(p => p).ToList();
            foreach (var i in sapXep)
            {
                Console.WriteLine(i);
            }
        }
    }
}

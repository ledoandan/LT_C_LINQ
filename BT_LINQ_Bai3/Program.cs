using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305");
            List<int> list = new List<int>() { 1, 2, 9, 4, 2, 6, 4, 8 };
            var sapXep = list.OrderBy(n => n);
            Console.WriteLine("Danh sach SX tang dan : ");
            foreach (var item in sapXep) 
            {
                Console.WriteLine(item);
            }
        }
    }
}

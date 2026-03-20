using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai19
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305 - 225ltc#02");
            List<int> list = new List<int>() { 1, 2, 2, 3, 4, 2, 5,5 };

            Console.WriteLine("Danh sach nhap vao: ");
            foreach (var i in list)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("-----------------------");
            
            var s = list.GroupBy(p => p).OrderByDescending(x =>x.Count()).First();
            Console.WriteLine("So xuat hien nhieu nhat : "+ s.Key);
            Console.WriteLine("So lan xuat hien: " + s.Count());
        }
    }
}

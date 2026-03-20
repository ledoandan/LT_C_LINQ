using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai15
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305 - 225ltc#02");
            List<int> list = new List<int>() { 1,2,2,3,4,4,5};
 
            Console.WriteLine("Danh sach nhap vao: ");
            foreach (var i in list)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("-----------------------");
            Console.WriteLine("Danh sach khong trung: ");
            var st = list.Distinct();
            foreach(var i in st)
                Console.WriteLine(i);
        }
    }
}

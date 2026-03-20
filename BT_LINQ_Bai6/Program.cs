using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305 - 225LTC#02");
            List<int> list=new List<int>() { 2,4,1,6,7,24,8,11,3};
            Console.WriteLine("Danh sach ban dau: ");
            foreach (int i in list)
            {
                Console.WriteLine(i);
            }
            var n  = list.Where(p => p % 2 == 0).ToList();
            Console.WriteLine("Danh sach chua ptu chan: ");
            foreach (int i in n)
            {
                Console.WriteLine(i);
            }
        }
    }
}

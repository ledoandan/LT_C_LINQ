using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305 - 225LTC#");
            List<int> list = new List<int>() { 2,5,2,7,4,8,9,11};
            Console.WriteLine("Danh sach ban dau: ");
            foreach (int i in list)
            {
                Console.WriteLine(i);
            }
            
            var n = list.Select(x=> x*x).ToList();

            Console.WriteLine("Danh sach sau khi binh phuong: ");
            foreach(int x in n) 
                Console.WriteLine(x);
        }
    }
}

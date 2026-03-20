using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai8
{
    class Student 
    { 
        public int Id { get; set; } 
        public string Name { get; set; } 
        public double Score { get; set; } 
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305 - 225ltc#02");
            List<Student> students = new List<Student>() { 
                new Student { Id = 1, Name = "An", Score = 8 }, 
                new Student { Id = 2, Name = "Binh", Score = 6 }, 
                new Student { Id = 3, Name = "Chi", Score = 9 }, 
                new Student { Id = 4, Name = "Dung", Score = 7 } 
            };
            var st1 = students.Where( s => s.Score >=8 ).ToList();
            if (st1.Any())
            {
                Console.WriteLine("Danh sach sinh vien gioi: ");
                foreach (var s in st1)
                {
                    Console.WriteLine(s.Name);
                }
            }
            else
                Console.WriteLine("Danh sach khong co sinh vien gioi");

        }
    }
}

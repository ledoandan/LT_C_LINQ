using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai12
{
    internal class Program
    {
        class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public double Score { get; set; }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Le Doan Dan - 2415053122305 - 225ltc#02");
            List<Student> students = new List<Student>() {
                new Student { Id = 1, Name = "An", Score = 8 },
                new Student { Id = 2, Name = "Binh", Score = 6 },
                new Student { Id = 3, Name = "Chi", Score = 9 },
                new Student { Id = 4, Name = "Dung", Score = 7 }
            };
            Console.WriteLine("Danh sach sinh vien: ");
            foreach (var i in students)
            {
                Console.WriteLine(i.Id + " - " + i.Name + " - " + i.Score);
            }
            Console.Write("\n-------------\nSo sinh vien co diem >= 7: ");
            var dem = students.Count(p => p.Score >= 7);
            Console.WriteLine(dem);

            Console.WriteLine("Danh sach sinh vien co diem >= 7: ");
            var st = students.Where(p => p.Score >= 7);
            foreach (var i in st)
            {
                Console.WriteLine(i.Id + " - " + i.Name + " - " + i.Score);
            }
        }
    }
}

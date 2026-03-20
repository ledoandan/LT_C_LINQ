using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai13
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
            Console.WriteLine("Danh sach sinh vien: ");
            foreach (var i in students)
            {
                Console.WriteLine(i.Id + " - " + i.Name + " - " + i.Score);
            }
            var st = students.FirstOrDefault(p => p.Score > 7);
            Console.WriteLine("Sinh vien dau tien co diem > 7");
            Console.WriteLine(st.Id + " - " + st.Name + " - " + st.Score);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ_Bai14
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
            Console.WriteLine("-----------------------");
            var st = students.Where(p => p.Score < 5);
            if (st.Any())
            {
                Console.WriteLine("So sv rot(Score < 5): ");
                foreach (var i in st)
                    Console.WriteLine(i.Id + " - " + i.Name + " - " + i.Score);
            }
            else
                Console.WriteLine("Danh sach sinh vien khong co sinh vien rot (Score < 5)!");
        }
    }
}

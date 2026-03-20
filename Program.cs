using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai10
{
    internal class Program
    {
        public class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public double Score { get; set; }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ho va ten: Doan Ngoc Tuong");
            Console.WriteLine("MSSV: 2415053122348");
            Console.WriteLine("LHP: 225LTC#02");
            Console.WriteLine();

            List<Student> students = new List<Student>()
            {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };

            var dssv = students.OrderByDescending(d => d.Score);
            Console.WriteLine("Danh sach sinh vien sau khi sap xep theo diem giam dan:");
            foreach (var d in dssv)
            {
                Console.WriteLine($"Id: {d.Id}, Name: {d.Name}, Score: {d.Score}");
            }
        }
    }
}

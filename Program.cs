using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai18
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
                new Student{Id=4, Name="Dung", Score=7},
                new Student{Id=4, Name="Thanh", Score=5}
            };

            var nhom = students.GroupBy(s =>
                s.Score >= 8 ? "Gioi" :
                s.Score >= 6 ? "Kha" : "Trung binh"
            );

            foreach (var group in nhom)
            {
                Console.WriteLine("Xep loai: " + group.Key);
                foreach (var s in group)
                {
                    Console.WriteLine($"  Id: {s.Id}, Name: {s.Name}, Score: {s.Score}");
                }
            }
        }
    }
}
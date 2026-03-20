using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho va ten: Doan Ngoc Tuong");
            Console.WriteLine("MSSV: 2415053122348");
            Console.WriteLine("LHP: 225LTC#02");
            Console.WriteLine();

            List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
            Console.Write("Danh sach so nguyen: ");
            foreach (var num in numbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            var loaitrung = numbers.Distinct();
            Console.Write("Danh sach sau khi loai bo cac so trung: ");
            foreach (var num in loaitrung)
            {
                Console.Write(num + " ");
            }
        }
    }
}

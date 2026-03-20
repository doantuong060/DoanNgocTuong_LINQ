using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho va ten: Doan Ngoc Tuong");
            Console.WriteLine("MSSV: 2415053122348");
            Console.WriteLine("LHP: 225LTC#02");
            Console.WriteLine();

            List<int> numbers = new List<int> { 1, 5, 2, 4 };
            Console.Write("Danh sach so nguyen: ");
            foreach (var num in numbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            var dsbinhphuong = numbers.Select(n => n * n);
            Console.Write("Danh sach sau cac so sau khi binh phuong: ");
            foreach (var num in dsbinhphuong)
            {
                Console.Write(num + " ");
            }
        }
    }
}

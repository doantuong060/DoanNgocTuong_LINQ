using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho va ten: Doan Ngoc Tuong");
            Console.WriteLine("MSSV: 2415053122348");
            Console.WriteLine("LHP: 225LTC#02");
            Console.WriteLine();

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            Console.Write("Danh sach so nguyen: ");
            foreach (var num in numbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            if (numbers.Any(n => n > 10))
            {
                Console.WriteLine("Co so lon hon 10 trong danh sach.");
            }
            else
            {
                Console.WriteLine("Khong co so nao lon hon 10 trong danh sach.");
            }
        }
    }
}

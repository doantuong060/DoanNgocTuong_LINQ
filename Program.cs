using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ho va ten: Doan Ngoc Tuong");
            Console.WriteLine("MSSV: 2415053122348");
            Console.WriteLine("LHP: 225LTC#02");
            Console.WriteLine();

            List<int> numbers = new List<int> { 1, 5, 2, 4, 7, 0, 9, 3 };
            Console.Write("Danh sach so nguyen: ");
            foreach (var num in numbers)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            var dstang = numbers.OrderByDescending(x => x).ToList();
            Console.Write("Danh sach sau khi sap xep giam dan: ");
            foreach (var num in dstang)
            {
                Console.Write(num + " ");
            }
        }
    }
}

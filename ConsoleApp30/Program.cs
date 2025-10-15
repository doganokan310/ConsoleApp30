using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp30
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 3;
            if (a > 0)
            {
                Console.WriteLine("a pozitif bir sayıdır");
            }
            else if (a < 0)
            {
                Console.WriteLine("a negatif bir sayıdır");
            }
            else
            {
                Console.WriteLine("a sıfırdır");
            }
            Console.ReadKey();
            char karakter = '+';
            switch (karakter)
            {
                case '+':Console.WriteLine("pozitif değer");break;
                case '-':Console.WriteLine("negatif değer");break;
                case '*':Console.WriteLine("yıldızdır değer");break;
                default:Console.WriteLine("+,-,* değerleri değildir farklı bir değerdir");break;
            }
        }
    }
}

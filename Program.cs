using pitpmpract1;
using System;
using pitpmpract1;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
                Console.WriteLine("Тестирование функции PovTanA");
                Console.WriteLine();

                int[] angles = { 20, 1, 0, 8 };

                foreach (int angle in angles)
                {
                    double result = Class1.PovTanA(angle);
                    Console.WriteLine($"PovTanA({angle}°) = {result}");
                }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практична1_Зд4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Гамай");

            Console.Write("Введіть кількість комп'ютерів у класі №1 (C1): ");
            int C1 = int.Parse(Console.ReadLine());

            Console.Write("Введіть кількість комп'ютерів у класі №2 (C2): ");
            int C2 = int.Parse(Console.ReadLine());

            Console.WriteLine($"\nВересень: Клас №1 = {C1}, Клас №2 = {C2}");

            int temp = C1;
            C1 = C2;
            C2 = temp;

            Console.WriteLine($"Жовтень:  Клас №1 = {C1}, Клас №2 = {C2}");

            C1 = C1 + 4;
            C2 = C2 - 1;

            Console.WriteLine($"Грудень:  Клас №1 = {C1}, Клас №2 = {C2}");


        }
    }
}

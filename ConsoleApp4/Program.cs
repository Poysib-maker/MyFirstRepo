using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("* Simple Calculator *");

            Console.Write("Введите первое число: ");
            float num1 = float.Parse(Console.ReadLine()!);

            Console.Write("Введите второе число: ");
            float num2 = float.Parse(Console.ReadLine()!);

            Calculator calculator = new Calculator(num1, num2);

            Console.WriteLine($"Сумма: {calculator.Sum()}");
            Console.WriteLine($"Разность: {calculator.Difference()}");
            Console.WriteLine($"Произведение: {calculator.Product()}");
            Console.WriteLine($"Частное: {calculator.Quotient()}");
        }
    }
}

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace TryCatch
{
    public class Program
    {
        static void Main(string[] args)
        {
            float num1, num2, sum, multiply, sub, divide = 0;

            num1 = readnum("Введите первое число: ", 1);
            num2 = readnum("Введите второе число: ", 2);

            sum = num1 + num2;  
            multiply = num1 * num2;
            sub = num1 - num2;

            if (num2 != 0)
                divide = num1 / num2;
            else
                Console.WriteLine("Нельзя делить на ноль!");

            Console.WriteLine(
                "\n" + num1 + " + " + num2 + " = " + sum +
                "\n" + num1 + " * " + num2 + " = " + multiply +
                "\n" + num1 + " - " + num2 + " = " + sub +
                "\n" + num1 + " / " + num2 + " = " + divide +
                "\nДля выхода из программы нажмите [Enter]"
                );
            Console.ReadKey();

        }
        static float readnum(string message, float defaultval)
        {
            try
            {
                Console.WriteLine(message);
                return float.Parse(Console.ReadLine());
            }
            catch 
            {
                Console.WriteLine("Неправльный формат числа!\n" +
                    "В качестве значения будет использовано " + defaultval);
                return defaultval; 
            }
        }
    }
}

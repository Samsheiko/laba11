using System;

namespace Компилятор
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            InputOutputTests.RunAllTests();

            Console.WriteLine("\nРабота завершена. Нажмите клавишу...");
            Console.ReadKey();
        }
    }
}

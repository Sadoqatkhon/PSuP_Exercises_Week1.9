using System;

namespace PSuP_Exercise_Week1._9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("First number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Second number: ");
            int num2 = int.Parse(Console.ReadLine());

            Console.Write("Operation: ");
            string operation = Console.ReadLine();

            double result;
            switch(operation)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    result = num1 / num2;
                    break;
                case "%":
                    result = num1 % num2;
                    break;
                case "**":
                    result = Math.Pow(num1,num2);
                    break;
                default:
                    Console.WriteLine("Invalid operation!");
                    return;

            }

            string formatted = $"{num1} {operation} {num2} = {result}";
            Console.WriteLine(formatted);


        }
    }
}

using System;

namespace PSuP_Exercise_Week1._9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Expression to evaluate: ");
            string[] expressions = Console.ReadLine().Split();

            int num1 = int.Parse(expressions[0]);
            int num2 = int.Parse(expressions[2]);
            string operation = expressions[1];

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

            
            Console.WriteLine("Result" + result);


        }
    }
}

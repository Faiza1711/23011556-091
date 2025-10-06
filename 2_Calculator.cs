using System;

namespace Assignment_1
{
    class Calculator
    {
        public void RunCal()
        {
            Console.Write("Enter 1st nmbr: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter 2nd nmbr: ");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter operation(+,-,*,/) You want to perform: ");
            char c = Convert.ToChar(Console.ReadLine());

            switch (c)
            {
                case '+':
                    Console.WriteLine(a + " + " + b + " = " + (a + b));
                    break;

                case '-':
                    Console.WriteLine(a + " - " + b + " = " + (a - b));
                    break;

                case '*':
                    Console.WriteLine(a + " * " + b + " = " + (a * b));
                    break;

                case '/':
                    Console.WriteLine(a + " / " + b + " = " + (a / b));
                    break;

                default:
                    Console.WriteLine("Invalid Operator!");
                    break;

            }




        }
    }
}

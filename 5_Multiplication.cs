using System;

namespace Assignment_1
{
     class Multiplication
    {
        public void RunMultiplication()
        {
            Console.Write("Enter a number of which you wanna print table: ");
            int n = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                int a = n * i;
                Console.WriteLine(n + " * " + i + " = " + a);
            }
        }
    }
}

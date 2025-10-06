using System;

namespace Assignment_1
{
     class Factorial
    {
        public void RunFact()
        {
            Console.Write("Enter a number to find factorial: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int i = 1;
            int f = 1;
            while (i <= n)
            {
                 f = f * i;
                i++;
            }
            Console.WriteLine("Factorial of " + n + " is: " + f);
        }
    }
}

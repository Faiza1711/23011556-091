using System;

namespace Assignment_1
{
    class Sum
    {
       public void RunSum()
        {
            Console.Write("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int sum = 0;
            for (int i = 1; i <= n; i++)
            {

                sum = sum + i;
                
            }

            Console.WriteLine("Sum of 1st " + n + " natural nmbrs is " + sum);
        }
    }
}
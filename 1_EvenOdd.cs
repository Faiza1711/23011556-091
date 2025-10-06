using System;

namespace Assignment_1
{
    class EvenOdd
    {
        public void RunEvenOdd()
        {
            Console.Write("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());

            if (n % 2 == 0)
            {
                Console.WriteLine(n + " is even number");
            }
            else
            {
                Console.WriteLine(n + " is odd number");
            }
        }
    }
}

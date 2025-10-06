using System;

namespace Assignment_1
{
    internal class CountEvenOdd
    {
        public void RunEvenOdd()
        {
            int[] numbers = new int[10];
            int evenCount = 0, oddCount = 0;

            Console.WriteLine("Enter 10 numbers:");

            for (int i = 0; i < 10; i++)
            {
                Console.Write("Number " + (i + 1) + ": ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            for (int i = 0; i < 10; i++)
            {
                if (numbers[i] % 2 == 0)
                    evenCount++;
                else
                    oddCount++;
            }

            Console.WriteLine("\nTotal even numbers: " + evenCount);
            Console.WriteLine("Total odd numbers: " + oddCount);
        }
    }
}

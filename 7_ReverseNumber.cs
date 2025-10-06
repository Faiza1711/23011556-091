using System;

namespace Assignment_1
{
    internal class ReverseNumber
    {
        public void RunReverse()
        {
            int num, reverse = 0, remainder;

            Console.Write("Enter a 3 digit number: ");
            num = Convert.ToInt32(Console.ReadLine());

            while (num != 0)
            {
                remainder = num % 10;              
                reverse = (reverse * 10) + remainder;  
                num = num / 10;                    
            }

            Console.WriteLine("Reversed number is: " + reverse);
        }
    }
}

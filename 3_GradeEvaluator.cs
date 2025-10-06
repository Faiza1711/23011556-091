using System;


namespace Assignment_1
{
    class GradeEvaluator
    {
        public void RunGrade()
        {
            Console.Write("Enter your marks between 0 to 100: ");
            int m = Convert.ToInt32(Console.ReadLine());

            if (m >= 85)
            {
                Console.WriteLine("A grade.");
            }
            else if(m>=70 && m <= 84)
            {
                Console.WriteLine("B grade.");
            }

            else if (m >= 55 && m <= 69)
            {
                Console.WriteLine("C grade.");
            }

            else if (m >= 40 && m <= 54)
            {
                Console.WriteLine("D grade.");
            }

            else 
            {
                Console.WriteLine("Congartulation! You are Fail.");
            }
        }
    }
}

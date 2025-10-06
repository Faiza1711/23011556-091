using System;

namespace Assignment_1
{
     class main
    {
        static void Main(string[] args)
        {
            EvenOdd E1 = new EvenOdd();
            E1.RunEvenOdd();
            Calculator C1 = new Calculator();
            C1.RunCal();
            GradeEvaluator G1 = new GradeEvaluator();
            G1.RunGrade();
            Sum S1 = new Sum();
            S1.RunSum();
            Multiplication M1 = new Multiplication();
            M1.RunMultiplication();
            Factorial F1 = new Factorial();
            F1.RunFact();
            ReverseNumber R1 = new ReverseNumber();
            R1.RunReverse();
            MaxMin m1 = new MaxMin();
            m1.RunMinMax();
            CountEvenOdd c1 = new CountEvenOdd();
            c1.RunEvenOdd();
            searching s1 = new searching();
            s1.RunSearch();

        }
    }
}

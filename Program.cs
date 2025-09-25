using System.Globalization;

namespace Assignment5._4._1
{
    internal class Program
    {
        static void IsolateNumbers(int n)
        {
            if (n == 0) return;

            int isolatedNum = n % 10;
                        
            IsolateNumbers(n / 10);
            Console.Write($"{isolatedNum} ");
        }
        static void Main(string[] args)
        {
            int n = 1234;
            IsolateNumbers(n);
        }
    }
}

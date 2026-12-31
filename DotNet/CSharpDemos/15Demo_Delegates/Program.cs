using System;
delegate int Calculate(int a, int b);

namespace _15Demo_Delegates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculate d =new Calculate(Add);
            

            Console.WriteLine(d(1, 20));

            d = Multiply;

            Console.WriteLine(d(1, 20));
        }
        static int Add(int a, int b)
        {
            return a + b;
        }

        static int Multiply(int a, int b)
        {
            return a * b;
        }
    }

}

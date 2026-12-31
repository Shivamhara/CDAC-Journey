using _10Demo_CMathLib;

namespace _11Demo_MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath cmath = new CMath();
            cmath.Add(2, 5);

            AdvMath admath = new AdvMath();
            admath.WrapperMathod();
        }
    }
    public class AdvMath : CMath
    {
        public void WrapperMathod()
        {
            base.Add(2, 2);
            base.Mult(3, 3);
            base.Square(7);
        }
        public void WrapperSquare(int x)
        {
            base.Square(x);
        }
    }
}

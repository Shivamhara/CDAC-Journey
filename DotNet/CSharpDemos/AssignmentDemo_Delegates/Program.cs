namespace AssignmentDemo_Delegates
{
    public delegate void SwapHandler<T>(ref T x, ref T y);

    public delegate T AddHandler<T>(T x, T y);

    public delegate void CalculateHandler(
        in double radius,
        out double area,
        out double circumference
    );

    public delegate (string fnm, string lnm)
        NameHandler(string fullname);

    public delegate void GreetHandler(
        int x, params string[] player_names
    );
    internal class Program
    {

        public static void Main(string[] args)
        {
            Cmath cmath = new Cmath();
            int p = 10, q = 20;
            SwapHandler<int> swapDel = new SwapHandler<int>(cmath.Swap<int>);

            Console.WriteLine($"Before : p ={p},Q ={q}");

            swapDel.Invoke(ref p, ref q);

            Console.WriteLine($" After : p={p} , Q={q}");

            int sum = cmath.Add<int>(20, 10);
            //int a = 20, b = 10;
            //int sum = cmath.Add<int>(ref a, ref b);


            double r = 5;
            double area;
            double circumference;

            CalculateHandler calcDel = new CalculateHandler(cmath.calculate);

            calcDel.Invoke(in r, out area, out circumference);

            Console.WriteLine($"Area = {area}");

            Console.WriteLine($"Circumference = {circumference}");
            //double r = 5;
            //double area, circumference;
            //cmath.calculate(in r, out area, out circumference);

            //Console.WriteLine($"Area = {area}");
            //Console.WriteLine($"Circumference = {circumference}");


            string s1 = "Hello", s2 = "Bye";

            SwapHandler<string> swapStrDel = new SwapHandler<string>(cmath.Swap<string>);

            swapStrDel.Invoke(ref s1, ref s2);

            Console.WriteLine($"S1 = {s1}, S2 = {s2}");
            //string name = "Hugh/Jackman";

            //var (fnm, lnm) = cmath.GetName(name);

            //Console.WriteLine($"Hello, {fnm} {lnm}!");

            cmath.GreetPlayers(10, "Tom");

            cmath.GreetPlayers(20, "Tom", "Jack");

            cmath.GreetPlayers(30, "Tom", "Jack", "David");
        }
    }

    public class Cmath
    {
        public void Swap<T>(ref T x, ref T y)
        {
            T temp;
            temp = x;
            x = y;
            y = temp;
        }

        public T Add<T>(int x, int y)
        {
            dynamic x1 = x;
            dynamic y1 = y;

            return x1 + y1;
        }

        public void calculate(in double r, out double area, out double circumference)
        {
            area = 3.14 * r * r;
            circumference = 2 * 3.14 * r * r;
        }

        public (string fnm, string lnm) GetName(string fullname)
        {
            string[] names = fullname.Split("/");

            string firstName = names[0];
            string lastName = names[1];

            return (firstName, lastName);
        }

        public void GreetPlayers(int x, params string[] player_names)
        {
            Console.WriteLine($"X = {x}");

            for (int i = 0; i < player_names.Length; i++)
            {
                Console.WriteLine($"Hello, {player_names[i]} !");
            }
        }
    }

}

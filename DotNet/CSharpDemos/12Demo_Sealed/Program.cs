namespace _12Demo_Sealed
{
    internal class Program
    {
        static void Main(string[] args)
        {
            person p = new person("Hugh","Jackman");
            p.Display();

            Emp e = new Emp("Shivam ","haran","Manager");
            e.Display();

            person p1 = new Emp("Hugh", "Jackman","Sales");
            p1.Display();

            //Test test = new Test(); 
            //test.Show();

            ExtendedDemo demo = new ExtendedDemo();
            demo.Show();

            Demo d = new ExtendedDemo();
            d.Show();


        }
    }

    public class person 
    {
        public string fnm;
        public string lnm;

        public person()
        {

        }

        public person(string f , string l)
        {
            fnm = f ;
            lnm = l ;
        }

        public  virtual void Display()
        {
            Console.WriteLine($"{fnm} {lnm}");
        }
    }

    public class Emp: person
    {
        public string Dept;

        public Emp( string fn , string ln , string dp) : base(fn ,ln)  // base = parant class ka constructor call karata hai 
        {
            Dept = dp;
        }

        public override void Display()
        {
            Console.WriteLine($"{fnm}{lnm} belongs to {Dept}");
        }
    }

    public class Demo
    {
        public virtual void Show()
        {
            Console.WriteLine("Demo class show method ");
        }
    }

    public class ExtendedDemo : Demo
    {
        public sealed override void Show()
        {
            Console.WriteLine("ExtendedDemo Class show Method ");
        }
    }


    //public class Test : ExtendedDemo
    //{
    //    public override void Show()
    //    {
    //        Console.WriteLine(" test class show method ");
    //    }
    //}
}

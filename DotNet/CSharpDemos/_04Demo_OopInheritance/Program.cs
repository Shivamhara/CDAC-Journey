namespace _04Demo_OopInheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ParentClass p = new ParentClass();
            //p.Show();
            //p.Greet("Radha");

            ParentClass c = new ChildClass();
            c.Show();
            c.Greet("Ram");
            //ChildClass c1 = new ChildClass();
            //c1.Show();
            //c1.Greet("Ganu");

        }
    }
    public class ParentClass
    {
        // Dry principle : Do Not Reapeat Yourself principle
        public virtual void Show()
        {
            Console.WriteLine("ParentClassShow");
        }
        public virtual void Greet(string name)
        {
            Console.WriteLine($"ParentClass Good Afternoon {name} !");
        }
    }

    public class ChildClass : ParentClass
    {
        // Dry principle : Do Not Reapeat Yourself principle
        public override void Show()
        {
            Console.WriteLine("ChildClassShow");
        }
        public override void Greet(string name)
        {
            Console.WriteLine($"ChildClass Good Afternoon {name}!");
        }
    }
}

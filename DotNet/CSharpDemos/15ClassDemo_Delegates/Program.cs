

namespace _15ClassDemo_Delegates
{
    // Delegate - type safe function / method pointer 

    public delegate void Mydelegate();
    public delegate void Mydelegate2(string name);

    public delegate void Mydelegate3(int id);
    internal class Program
    {
        static void Main(string[] args)
        {
           //Mydelegate del1 = new Mydelegate(display); 


            Mydelegate del1 = new Mydelegate(show);
            del1.Invoke();
            Mydelegate del2 = new Mydelegate(Hi);
            del2.Invoke();

            Mydelegate2 del3 = new Mydelegate2(Greet);
            del3.Invoke("shivam");
            del3("sham");

            Myclass myclass =new Myclass();
            
            Mydelegate del4 = new Mydelegate(myclass.display);
            del4 += myclass.Welcome;
            del4();

            Mydelegate3 del5 = new Mydelegate3(myclass.Foo);
            del5(12);


        }
        static void show()
        {
            Console.WriteLine("Show method");
        }

        static void Hi()
        {
            Console.WriteLine("Hi");
        }

        static void Greet(String name)
        {
            Console.WriteLine($"Hello ,{name}");
        }

    }

    public class Myclass
    {
        public void display()
        {
            Console.WriteLine("display method ");
        }

        public void Foo(int id)
        {
            Console.WriteLine($"Foo:id : {id}");
        }

        public  void Welcome()
        {
            Console.WriteLine("Welcome Method");
        }
    }
}

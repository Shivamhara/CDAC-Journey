namespace _16Demo_MultiCastDelegates
{
    public delegate void MyEventHandler();
    internal class Program
    {
        static void Main(string[] args)
        {
            AnnualFuns obj = new AnnualFuns();

            Console.WriteLine("Is special Guest here: ");
            bool ishere = Convert.ToBoolean(Console.ReadLine());

            MyEventHandler del = new MyEventHandler(obj.Welcome);

            del += new MyEventHandler(obj.Host);
            del += obj.Guset;
            if (ishere)
            {
                del += obj.SpecialGuset;
            }else
            {
                del -= obj.SpecialGuset;
            }
            
            del += obj.Dances;
            del += obj.Dinerparty;
            del += obj.Goodbye;
            del += obj.Packup;
            del();

        }
    }
    public class AnnualFuns
    {
        public void Welcome()
        {
            Console.WriteLine("Welcome everyone");
        }

        public void Host()
        {
            Console.WriteLine("This is event detail..so lets starts");
        }

        public void Guset()
        {
            Console.WriteLine(" Guest: Blah blaah.. ");
        }

        public void SpecialGuset()
        {
            Console.WriteLine("SpecialGuest: Blah blaah..");
        }

        public void Dances()
        {
            Console.WriteLine("Chal chanya chaya");
        }
        public void Dinerparty()
        {
            Console.WriteLine(" yummy 😋");
        }
        public void Goodbye()
        {
            Console.WriteLine("Hogay..Chalo ghar jao...");
        }
        public void Packup()
        {
            Console.WriteLine("Finally!!!  Finally hoping hoping so");
        }

    }
}

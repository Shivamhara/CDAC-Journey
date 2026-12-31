namespace _07Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter no ");
            int no = Convert.ToInt32(Console.ReadLine());
            
            //CST - Dataty
            Type notype = no.GetType();
            Console.WriteLine(notype.ToString());


            Console.WriteLine("Enter double no / salary ");
            double salary = Convert.ToDouble(Console.ReadLine());
            Type salType = salary.GetType();
            Console.WriteLine(salType.ToString());


            Console.WriteLine("Is Active : true / false ");
            bool isactive = Convert.ToBoolean(Console.ReadLine());
            Type Typeact = isactive.GetType();
            Console.WriteLine(Typeact.ToString());

            String str = String.Format(" No :{0},salary {1},isactive:{2}", no, salary, isactive);
            Console.WriteLine(str);

            // String Interploation Syntax :

            Console.WriteLine($"No : {no} ,Salary : {salary},isActive :{isactive}");
        }
    }
}

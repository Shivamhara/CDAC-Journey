using _03Demo_StandardDotNetTemplate.Logic;

namespace _03Demo_StandardDotNetTemplate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            MyClass m = new MyClass();
            m.DisplayEmp();

            Emp emp = new Emp();
            emp.DisplayEmp();
        }
    }
}

using System.Collections;
using System.Formats.Tar;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;

namespace _36Demo_CSharpFeatures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Anonymous Types
            //Emp emp = new Emp() { Id=1,Name="Shivam haran",Address="Pune"};
            //Console.WriteLine(emp.GetType().ToString());

            //var v1 = new Emp() {Id=1,Name ="Pranav" , Address="Akola"};
            //Console.WriteLine(v1.GetType().ToString());

            // Auto-properties , object Initailizer and Anonymous type , Implicit Type

            //var v2 = new { Id = 1, Name = "Pranav", Address = "Akola" };
            //Console.WriteLine(v2.GetType().ToString());

            //var v3 = new { Name = "Pranav", Id = 1, Address = "Pune" };
            //Console.WriteLine(v3.GetType().ToString());

            //var v4 = new { Name = "Pranav", Id = 1, Address = 33.45 };
            //Console.WriteLine(v4.GetType().ToString());
            //Console.WriteLine($"{v4.Name}");

            //var v4 = new { isActive = true };
            //Console.WriteLine(v4.GetType().ToString());
            //Console.WriteLine($"{v4.isActive}");


            #endregion
            #region CustomCollecction
            //MyCustomCollection obj = new MyCustomCollection();
            ////obj.add("Thu");
            //foreach (var item in obj)
            //{
            //    Console.WriteLine(item);
            //}

            ////Indexer: this[object val]; 
            #endregion

            #region MyClassCollection
            //MyClass<int> myclass = new MyClass<int>();
            //myclass.Add(10);
            //myclass.Add(20);
            //myclass.Add(30);

            //foreach (var item in myclass)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            int[] arr = new int[] {1,2,3,4,5,6 };
            //Console.WriteLine($"Max : {arr.Max()}");
            //Console.WriteLine($"Sum : {arr.Sum()}");

            //Demo demo = new Demo();
            //lst.ConvertToList();
            //List<int> lst = Demo.ConvertToList(arr);
            //Console.WriteLine($"Max : {lst.Max()}");// Max(lst)
            //Console.WriteLine($"Sum : {lst.Sum()}");// Sum(lst)

            //Demo.ConvertToList(arr);

            List <int> lst = arr.ConvertToList();
            foreach (var item in lst)
            {
                Console.WriteLine(item);
            }

            string str = "a@b.com";
            //bool result = str.CheckForValidEmail();

            //bool result = Demo.CheckForValidEmail(str);
            Console.WriteLine(str);
        }
    }
    public class Emp
    {
        public int Id { get; set; }
        public string  Name  { get; set; }
        public string Address { get; set; }

        public void EmpDetails()
        {
            Console.WriteLine($"Id:{Id} ,Name:{Name},Address :{Address}");
        }
    }

    public class MyCustomCollection : IEnumerable
    {
        private List<string> days = new List<string> { "Mon", "Tue","Web" }; 
        public int MyCount { get { return days.Count; } } 
        public List <string> Days { get { return days; } }

        public void add(string str)
        {
            days.Add(str);
        }

        public IEnumerator GetEnumerator()
        {
            for (int u=0; u<days.Count; u++)// 0,1,2
            {
                yield return days[u];
            }
        }
    }

    public class MyClass<T> : IEnumerable<T>
    {
        List<T> lst = new List<T>();

        public void Add(T val)
        {
            lst.Add(val);
        }
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            for (int i = 0; i < lst.Count; i++)
            {
                yield return lst[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return lst.GetEnumerator();
        }
    }

    public static class Demo
    {
        public static bool CheckForValidEmail(this string email , int x)
        {
            Console.WriteLine(x);
            return email.Contains("@");
        }

        public static List <int> ConvertToList(this int[] arr)
        {
            List <int> lst = new List <int>(); 

            for (int i=0; i<arr.Length; i++)
            {
                lst.Add(arr[i]);
            }
            return lst;
        }
    }
}

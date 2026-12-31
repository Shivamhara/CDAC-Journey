
using System;
using System.Collections.Generic;
using System.Text;
namespace _35Demo_CSharpFeatures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Partial Classes
            // When you want to have same enentity declared in two or more seperate "physical files", we use Partial keyword. So that it will get complied as single class in MSIL 
            Cmath cmath = new Cmath();
            cmath.Add(2, 3);               
            cmath.Sub(30, 5);
            #endregion

            #region Object Initializer : Helps developers to generate overloaded ctors , compiler will generate it as per the declartion syntax
            #region old way 
            //Person person1 = new Person(10);
            //Person person2 = new Person(10,123456);
            //Person person3 = new Person(10,"Pune", 123456678); 
            #endregion

            //Person person1 = new Person() { City = "Mumbai", PId = 11 };
            //Console.WriteLine(person1.PId);

            //Person person2 = new Person() { City = "Pune", PhNo = 98765443 };
            //Console.WriteLine($"{person2.PId} {person2.City} {person2.PhNo}");

            //Person person3 = new Person() { PId = 34, City = "Pune", PhNo = 98765443 };
            //Console.WriteLine($"{person3.PId} {person3.City} {person3.PhNo}");

            #region with user inputs
            //Console.WriteLine("Enter ID: ");
            //int id = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter City: ");
            //string city = Console.ReadLine();
            //Console.WriteLine("Enter Ph no: ");
            //long ph = Convert.ToInt64(Console.ReadLine());

            //Person p = new Person() { PId = id, City = city, PhNo =ph};

            //Console.WriteLine($"{p.PId} {p.City} {p.PhNo}"); 
            #endregion


            #endregion

            #region Collection Initializer
            #region int[]
            ////int[] arr = new int[3];
            ////arr[0] = 11;
            ////arr[1] = 12;
            ////arr[2] = 13;
            //int[] arr = new int[] { 11,12,13,14};

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //} 
            #endregion

            //List<Person> persons = new List<Person>() {
            //new Person(){ PId = 11, City = "Pune", PhNo = 1234},
            //new Person(){ PId = 12, City = "Patana", PhNo =  34567},
            // new Person(){ PId = 13, City = "Mumbai", PhNo = 341234},
            //new Person(){ PId = 14, City = "Kerala", PhNo =  347853567},
            //};

            //foreach (Person p in persons)
            //{
            //    Console.WriteLine($"{p.PId} {p.City} {p.PhNo}");
            //}
            //Person p1 = new Person() {PId = 11, City = "Pune", PhNo=12345 };
            //persons.Add(p1);
            //Person p2 = new Person() { PId = 12, City = "Patana", PhNo = 12345789 };
            //persons.Add(p2);
            //----------------------------------------------------
            //List<string> lst = null;
            //while (true)
            //{
            //    Console.WriteLine("Enter value");
            //    string val = Console.ReadLine();
            //    //lst = new List<string>() {val };
            //    lst.Add(val);
            //}

            #endregion

            #region Nullable Types
            // //int x = 10;
            // //int? x = null;
            // Nullable<int> x = null;

            // //Console.WriteLine(x.GetType().ToString());

            // //Nullable<double> salary = null;
            // double? salary = null;
            // Console.WriteLine(salary);

            //int? y =Convert.ToInt32( Console.ReadLine());
            // string? str = Console.ReadLine();
            #endregion

            #region Auto -Properties
            //Emp emp = new Emp() { Id = 1, Name = "Hugh Jackman", Address="NYC", Salary = null};
            //Console.WriteLine(emp.GetEmpDetails());
            #endregion

            #region Implicit Types
            // var keyword
            // var - local scoped variables
            // var - gets defination at compile time
            // var - can not be used as return type of a method
            // var - can not be used as a parameter type
            // var has to be initialized while declaring it.

            //var x; // not allowed
            var x = true;
            var data = new { DOB = DateTime.Now };
            var y = 11.234;

            Emp emp = new Emp() { Id = 1, Name = "Hugh Jackman", Address = "NYC" };
            Console.WriteLine(emp.GetType().ToString());

            var v1 = new Emp() { Id = 1, Name = "Hugh Jackman", Address = "NYC" };
            Console.WriteLine(v1.GetType().ToString());

            // Implicit Types / var gets defination at compile time
            int ch = 1;
            var result = GetSomething(ch);
            Console.WriteLine(result);

            var result2 = GetData();
            Console.WriteLine(result2);

            var (n, str) = GetData();
            Console.WriteLine($"{n} , {str}");

            foreach (var ch in str)
            {
                Console.WriteLine(ch);
            }
            #endregion
        }
        static object GetSomething(int ch)
        {
            if (ch == 1)
            {
                return 10;
            }
            else
            {
                return "Blah blah blah";
            }
        }

        static (int n, string str) GetData()
        {
            return (45, "Tom");
        }
    }

    public class Person
    {
        private int _PId;
        private string _City;
        private long _PhNo;
        public int PId
        {
            set { _PId = value; }
            get { return _PId; }
        }
        public string City
        {
            set { _City = value; }
            get { return _City; }
        }
        public long PhNo
        {
            set { _PhNo = value; }
            get { return _PhNo; }
        }

        #region old way to implement overloaded ctors
        //public Person(int id)
        //{
        //    _PId = id;
        //}
        //public Person(string city, long no)
        //{
        //    _City = city;
        //    _PhNo = no;
        //}

        //public Person(int id,long no)
        //{
        //    _PId = id;
        //    _PhNo = no;
        //}
        //public Person(int id, string city, long no)
        //{
        //    _PId = id;
        //    _City = city;
        //    _PhNo = no;
        //} 
        #endregion
    }

    public class Emp
    {
        // Auto - Property
        public int Id { set; get; }
        public string Name { get; set; }
        public string Address { get; set; }
        public double? Salary { get; set; }
        public string GetEmpDetails()
        {
            return $"Id: {Id}, Name: {Name}, Address: {Address}, Salary: {Salary}";
        }
    }
}
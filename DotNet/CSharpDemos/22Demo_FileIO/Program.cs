using static System.Reflection.Metadata.BlobBuilder;

namespace _22Demo_FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"E:\Cdac -git\DotNet\CSharpDemos\22Demo_FileIO\Data\data1.txt";

            FileStream fs = null;

            
            #region Emp and Book Obj
            Emp emp = new Emp();
            emp.Id = 12;
            emp.Name = "Shivam";
            emp.Address = "Maharashtra";

            Emp emp1 = new Emp();
            emp1.Id = 12;
            emp1.Name = "Sahil";
            emp1.Address = "Bopal";

            Emp emp2 = new Emp();
            emp2.Id = 12;
            emp2.Name = "Swarup";
            emp2.Address = "Nagpur";
            //Console.WriteLine(emp.GetDeatails);

            Books books = new Books();
            books.BookTitle = "Amish";
            books.BookAuthor = "Immortals of Meluha";

            Books book2 = new Books();
            book2.BookAuthor = "Yashwant Kanetkar";
            book2.BookTitle = "Let Us C++";
            #endregion

            #region Writer
            fs = new FileStream(path, FileMode.Append, FileAccess.Write);

            StreamWriter writer = new StreamWriter(fs);

            writer.WriteLine("This is my file io demo");
            writer.WriteLine(emp.GetDeatails(), books.GetDetails());


            writer.Flush();
            writer.Close();
            fs.Close();

            Console.WriteLine("Done");
            #endregion

            #region FileRead
            if (File.Exists(path))
            {
                fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            }
            else
            {
                Console.WriteLine("File does not exist");
            }

            StreamReader reader = new StreamReader(fs);

            string data = reader.ReadToEnd();
            reader.Close();
            fs.Close();

            Console.WriteLine(data);
            #endregion

            #region ListDemo
            //List<Emp> list = new List<Emp>();
            //list.Add(emp1); 
            //list.Add(emp);
            //list.Add(emp2);

            //for (int i = 0; i < list.Count; i++)
            //{
            //    String emps =list[i].GetDeatails();
            //    Console.WriteLine(emps);
            //} 
            #endregion
        }
    }
    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

        public int Id
        {
            set { _Id = value; }
            get { return _Id; }
        }


        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        public string Address
        {
            set { _Address = value; }
            get { return _Address; }
        }

        public string GetDeatails()
        {
            //Console.WriteLine($"Id : {Id} , Name:{_Name} , Address :{Address}");
            return $"Id : {Id} , Name:{_Name} , Address :{Address}";
        }
    }

    public class Books
    {
        private string _BookTitle;
        private string _BookAuthor;


        public string BookTitle
        {
            set { _BookTitle = value; }
            get { return _BookTitle; }
        }
        public string BookAuthor
        {
            set { _BookAuthor = value; }
            get { return _BookAuthor; }
        }

        public string GetDetails()
        {
            //Console.WriteLine($"Book Title: {BookTitle} ,Author:{BookAuthor}");
            return $"Book Title: {BookTitle} ,Author:{BookAuthor}";
        }
    }
}

namespace _21Demo_Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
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

            Books books = new Books();
            books.BookTitle = "Amish";
            books.BookAuthor = "Immortals of Meluha";

            Books book2 = new Books();
            book2.BookAuthor = "Yashwant Kanetkar";
            book2.BookTitle = "Let Us C++";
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

            Dictionary<int ,Books> B = new Dictionary<int, Books>();
            B.Add(1, books);
            B.Add(2, book2);

            foreach (var key in B.Keys)
            {
                Console.WriteLine($"{key}");
                Books b = B[key];
                Console.WriteLine($"Value :{b.GetDetails()}");
            }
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
            set {  _BookTitle = value; }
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

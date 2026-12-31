namespace _09Demo_Property
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp e = new Emp();
            e.id = 1; //setter 
            Console.WriteLine("Enter the name ");
            e.Name = Console.ReadLine();  //getter    //"Shivam haran";

            Console.WriteLine($" id= {e.id}, Name:{e.Name}" );


            if (e.isActive)
            {
                for (int i =0; i< e.numbers.Length; i++)
                {
                    Console.WriteLine(e.numbers[i]);
                }
            }
        }
    }

    public class Emp
    {
        private int _id;
        private String _Name;
        private bool _isActive = true;
        private int[] _Numbers = new int[] { 1, 2, 3, 4, 5, 6, 7 };



        public int id
        {
            set { _id = value; }
            get { return _id; }
        }
        public int[] numbers
        {
            get { return _Numbers; }
        }

        public bool isActive
        {
            get { return _isActive; }
        }

        public String Name
        {
            set
            {
                if (value == "Shivam Haran")
                {
                    _Name = value;
                }
                else
                {
                    Console.WriteLine("Not acceptable");
                }
            }
            get { return _Name; }
        }
        #region getter and setter mannaually
        ////Wehave to write getter and setter  methods mannually

        //public void set_id(int id) {
        //    _id = id;
        //    }

        //public int get_id()
        //{
        //    return _id;
        //}
        #endregion
    }
}

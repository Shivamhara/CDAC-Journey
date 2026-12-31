namespace _05Demo_Oop
{
    internal class Program
    {
        //  UI : single resiponbility principle
        static void Main(string[] args)
        {
            while (true)
            {


                Console.WriteLine("1.MySQl 2.Oracle 3.PlSql");
                
                
                int Dbchoice = Convert.ToInt32(Console.ReadLine());

                
                
                DataBasefactory factory = new DataBasefactory();
                IDataBase AnyDbObj = factory.getSomeDatabases(Dbchoice);

                Console.WriteLine("Enter choice of dboperation : 1.Insert 2.Update 3.Delete");
                int opChoice = Convert.ToInt32(Console.ReadLine());


                switch (opChoice)
                {
                    case 1:
                        AnyDbObj.insert();
                        break;
                    case 2:
                        AnyDbObj.Update();
                        break;
                    case 3:
                        AnyDbObj.Delete();
                        break;
                    default:
                        Console.WriteLine("Invalid db opeation choice ");
                        break;

                }

                Console.WriteLine("Do you want to continue ? y/n");
                string ynchoice = Console.ReadLine().ToLower();//y/n
                if(ynchoice == "n")
                {
                    break;
                }
            }
        }

    }


    

   
    public interface IDataBase
    {
        void insert();
        void Update();
        void Delete();
    }


    // Factory design pattern: object produing factories
    public class DataBasefactory
    {
        public IDataBase getSomeDatabases(int op)
        {
            IDataBase dbf = null;
            switch (op)
            {
                case 1:
                    dbf = new MySQlServer();
                    break;
                case 2:
                    dbf = new MyOracleServer();
                    break;
                case 3:
                    dbf = new MyPLSqlServer();
                    break;
                default:
                    Console.WriteLine("Invalid db Choice !");
                    break;
            }
            return dbf;
        }
    }

    public class MySQlServer : IDataBase
    {
        public void Delete()
        {
            Console.WriteLine("Deleted successfully !");
        }

        public void insert()
        {
            Console.WriteLine(" insert SuccessFully !");
        }

        public void Update()
        {
            Console.WriteLine(" Updated SuccesFully !");
        }
    }

    public class MyOracleServer : IDataBase
    {
        public void Delete()
        {
            Console.WriteLine("Deleted successfully !");
        }

        public void insert()
        {
            Console.WriteLine(" insert SuccessFully !");
        }

        public void Update()
        {
            Console.WriteLine(" Updated SuccesFully !");
        }
    }

    public class MyPLSqlServer :IDataBase 
    {
        public void Delete()
        {
            Console.WriteLine("Deleted successfully !");
        }

        public void insert()
        {
            Console.WriteLine(" insert SuccessFully !");
        }

        public void Update()
        {
            Console.WriteLine(" Updated SuccesFully !");
        }

    }

}


    
   
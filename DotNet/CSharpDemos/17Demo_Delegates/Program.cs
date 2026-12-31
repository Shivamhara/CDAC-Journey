using System.Security.Cryptography.X509Certificates;

namespace _17Demo_Delegates
{
    public delegate void ResultHandler(int marks);
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student();

            s._Pass += new ResultHandler(s.Pass_Stu);
            s._Fail += new ResultHandler(s.Fail_Stu);

            //Second coupling 
            s._Pass += s.Emailresult;
            s._Fail -= s.SmsResult;

            Console.WriteLine("Enter your marks:");
            s.Marks = Convert.ToInt32(Console.ReadLine());

            s.NotifyResult(s.Marks);

        }
    }
    public class Student 
    {

        public event ResultHandler _Pass;
        public event ResultHandler _Fail;

        private int _Marks;
        
        public int Marks
        {
           set { _Marks = value; } 
            get { return _Marks; }
        }

        public void Pass_Stu(int marks)
        {
            Console.WriteLine( $"Congratulation !  you have passed with {marks}");
        }

        public void Fail_Stu(int marks)
        {
            Console.WriteLine($"Better luck next time !  you have passed with {marks}");
        }

        public void NotifyResult(int marks)
        {
            if (marks > 40)
            {
                _Pass?.Invoke(marks);
            }
            else
            {
                _Fail?.Invoke(marks);
            }
        }


        public void Emailresult(int marks)
        {
            Console.WriteLine($" Email sent : {marks}"); 
        }

        public void SmsResult (int marks)
        {
            Console.WriteLine($" Sms sent : {marks}");
        }
    }
}

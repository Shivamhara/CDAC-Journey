namespace _06Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enetr your report choice: 1. PDF, 2. DOCX, 3. Excel, 4. JSON, 5. CSV");
                int rCh = Convert.ToInt32(Console.ReadLine());

                ReportFactory factory = new ReportFactory();
                Report someReport = factory.GetSomeReportObj(rCh);
                someReport.GenerateReport();

                Console.WriteLine("Do you wan tot continue? y/n :");
                string ynChoice = Console.ReadLine().ToLower();
                if (ynChoice == "n")
                {
                    break;
                }
            }
        }
    }

    public abstract class Report 
    {
        protected abstract void Parse();
        protected abstract void validate ();
         protected abstract void Save();

        public virtual void GenerateReport()
        {
            Parse();
            validate();
            Save();
        }
    }

    public abstract class SpecialReport : Report
    {
        protected abstract void Revalidate();
        public sealed override void GenerateReport()
        {
            Parse();
            validate();
            Revalidate();
            Save();
        }
    }
    public class ReportFactory
    {
        public Report GetSomeReportObj(int ch)
        {
            Report someReport = null;
            switch (ch)
            {
                case 1:
                    someReport = new PDF();
                    break;
                case 2:
                    someReport = new DocX();
                    break;
                case 3:
                    someReport = new Excel();
                    break;
                case 4:
                    someReport = new JSON();
                    break; 
                default:
                    Console.WriteLine("Invalid report selection!");
                    break;
            }
            return someReport;
        }
    }


    public class PDF : Report
    {
        protected override void Parse()
        {
            Console.WriteLine("PDF parsed !");
        }

        protected override void Save()
        {
            Console.WriteLine("PDF Save !");
        }

        protected override void validate()
        {
            Console.WriteLine("PDF Validate  !");
        }
    }

    public class DocX : Report
    {
        protected override void Parse()
        {
            Console.WriteLine("Docx parsed !");
        }

        protected override void Save()
        {
            Console.WriteLine("Docx Save !");
        }

        protected override void validate()
        {
            Console.WriteLine("Docx Validate  !");
        }
    }

    public class Excel : Report
    {
        protected override void Parse()
        {
            Console.WriteLine("Excel parsed !");
        }

        protected override void Save()
        {
            Console.WriteLine("Excel Save !");
        }

        protected override void validate()
        {
            Console.WriteLine(" Excel Validate  !");
        }
    }

    public class JSON : SpecialReport
    {
        protected override void Parse()
        {
            Console.WriteLine("JSON parsed!");
        }

        protected override void Revalidate()
        {
            Console.WriteLine("JSON re -validated!");
        }

        protected override void Save()
        {
            Console.WriteLine("JSON saved!");
        }

        protected override void validate()
        {
            Console.WriteLine("JSON validated!");
        }
    }

}

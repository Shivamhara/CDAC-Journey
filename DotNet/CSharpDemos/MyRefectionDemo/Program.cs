namespace MyRefectionDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int id =0;
            double rs = 495.45;
            string name = "vdgv";

            Type idtype = id.GetType();
            Type rstype = rs.GetType();
            Type namety = name.GetType();
            Console.WriteLine($"Id :{idtype}, Rs:{rstype},name :{namety}");
        }
    }
}

using _29Demo_CompanyAttrLib;
using System.Reflection;

namespace _31Demo_CustomAttributes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"E:\Cdac -git\DotNet\CSharpDemos\30Demo_Emplib\bin\Debug\net9.0\30Demo_Emplib.dll";

            Assembly asmref = Assembly.LoadFrom(path);
            Type[] types = asmref.GetTypes();
            for (int i = 0; i < types.Length; i++)
            {
                Type type = types[i]; // Emp

                Attribute[] allAttributes = type.GetCustomAttributes().ToArray();

                for (int j = 0; j < allAttributes.Length; j++)
                {
                    Attribute attr = allAttributes[j];
                    if (attr is SerializableAttribute)
                    {
                        Console.WriteLine($"Type {type.FullName} is Serializable");
                    }
                    if (attr is CompanyAttribute)
                    {
                        CompanyAttribute c = attr as CompanyAttribute;
                        Console.WriteLine($"This type : {type.FullName} is developed and belongs to {c.CompanyName}");
                    }
                }

                //PropertyInfo[] allProperties = type.GetProperties();

                //for (int j = 0; j < allProperties.Length; j++)
                //{
                //    PropertyInfo prop = allProperties[j];

                //    Attribute[] allAttributes2 = prop.GetCustomAttributes().ToArray();
                //    for (int k = 0; k < allAttributes2.Length; k++)
                //    {
                //        Attribute attr = allAttributes2[k];
                //        if (attr is DeveloperAttribute)
                //        {
                //            DeveloperAttribute d = attr as DeveloperAttribute;
                //            Console.WriteLine($"Developer Name = {d.DeveloperName}");
                //        }
                //    }
                //}
            }
        }
    }
}

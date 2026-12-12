using _30Demo_MyLib;
using System.Reflection;

namespace _31Demo_MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string appPath = @"C:\Users\Ajinkya\OneDrive\Attachments\Desktop\CDAC\DotNet\MyProject\32Demo_EmpClass\bin\Debug\net10.0/32Demo_EmpClass.dll";

            Assembly ass = Assembly.LoadFrom(appPath);

            Type[] allTypes=ass.GetTypes();
            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];
                string companyname = "";
                string developername = "";
                bool isObselete = false;

                Attribute[] allAttributes = type.GetCustomAttributes().ToArray();

                for (int j = 0; j < allAttributes.Length; j++)
                {
                    Attribute attr = allAttributes[j];
                    if(attr is ObsoleteAttribute)
                    {
                        isObselete = true;
                    }
                    if(attr is CompanyAttribute)
                    {
                        CompanyAttribute comp = attr as CompanyAttribute;
                        companyname= comp.CompanyName;
                    }

                }
                PropertyInfo[] allProperty= type.GetProperties();

                for (int j = 0; j < allProperty.Length; j++)
                {
                    PropertyInfo currentProperty = allProperty[j];

                    Attribute[] propAttr= currentProperty.GetCustomAttributes().ToArray();

                    for (int k = 0; k < propAttr.Length; k++)
                    {
                        Attribute attr = propAttr[k];
                        if(attr is DeveloperAttribute)
                        {
                            DeveloperAttribute developer = attr as DeveloperAttribute;
                            developername = developer.DeveloperName;
                        }
                    }
                    
                }
                Console.WriteLine($"Class= {type.FullName} is Obsolete = {isObselete} belongs to {companyname} Company and developed by {developername} developer");
            }

        }
    }
}

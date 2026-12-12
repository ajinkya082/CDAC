using _33My_ORMAttributes;
using System.Reflection;

namespace _35Demo_MyORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string appPath = @"C:\Users\Ajinkya\OneDrive\Attachments\Desktop\CDAC\DotNet\MyProject\34Demo_POCO\bin\Debug\net10.0\34Demo_POCO.dll";

            string filePath = @"C:\Users\Ajinkya\OneDrive\Attachments\Desktop\CDAC\DotNet\MyProject\35Demo_MyORM\SqlQueries\SqlQueries.sql";

            Assembly asm = Assembly.LoadFrom(appPath);
            Type[] allType= asm.GetTypes();
            for (int i = 0; i < allType.Length; i++)
            {
                Type type = allType[i];
                Attribute[] allAttributes= type.GetCustomAttributes().ToArray();
                string query = "CREATE TABLE";

                for (int j = 0; j < allAttributes.Length; j++)
                {
                    Attribute attr = allAttributes[j];
                    if(attr is TableAttribute)
                    {
                        TableAttribute table = attr as TableAttribute;
                        query = query + " " + table.TableName + "(";
                    }
                }

                PropertyInfo[] allProperties= type.GetProperties();
                for (int j = 0; j < allProperties.Length; j++)
                {
                    PropertyInfo prop = allProperties[j];
                    Attribute[] attr= prop.GetCustomAttributes().ToArray();
                    for (int k = 0; k < attr.Length; k++)
                    {
                        Attribute propAttr = attr[k];
                        if(propAttr is ColumnAttribute)
                        {
                            ColumnAttribute col = propAttr as ColumnAttribute;

                            query = query + col.ColumnName + " " + col.ColumnType + ",";
                        }
                    }
                }
                query = query.TrimEnd(',');
                query = query + ")";
                Console.WriteLine(query);

                File.WriteAllText(filePath, query);
                Console.WriteLine("Done");
            }
        }
    }
}

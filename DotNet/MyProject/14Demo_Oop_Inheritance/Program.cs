
namespace _14Demo_Oop_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"C:\Users\Ajinkya\OneDrive\Attachments\Desktop\CDAC\DotNet\MyProject\14Demo_Oop_Inheritance\Data\Log.txt";
            while (true)
            {

                Console.WriteLine("Choose your Database : 1. Mysql, 2. Oracle, 3. Server");
                int choice = Convert.ToInt32(Console.ReadLine());

                DatabaseFactory df = new DatabaseFactory();
                Database obj = df.getSomeDatabase(choice);

                if (obj != null)
                {
                    Console.WriteLine("Which db operation you want to perform: 1.Insert, 2.Update , 3.Delete");
                    int opCh = Convert.ToInt32(Console.ReadLine());
                    switch (opCh)
                    {
                        case 1:
                            obj.Insert();
                            break;
                        case 2:
                            obj.Update();
                            break;
                        case 3:
                            obj.Delete();
                            break;
                        default:
                            Console.WriteLine("Invalid Operation!");
                            break;
                    }
                }



                Console.WriteLine("Do you want to continue y/n:");
                string ynCh = Console.ReadLine().ToLower();
                if (ynCh == "n")
                {
                    FileStream fs = null;
                    if (File.Exists(filePath))
                    {
                        fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                    }
                    else
                    {
                        Console.WriteLine("File doesn't exist!");
                    }
                    StreamReader reader= new StreamReader(fs);
                    string data=reader.ReadToEnd();
                    reader.Close();
                    fs.Close();
                    Console.WriteLine(data);
                    break;
                }
            }
        }
    }
    public abstract class Database
    {
        protected Logger _logger = null;
        protected Database()
        {
            _logger = Logger.GetLogger();
        }
        protected abstract void DoInsert();
        protected abstract void DoUpdate();
        protected abstract void DoDelete();
        protected abstract string GetDatabaseName();
        public void Insert()
        {
            DoInsert();
            _logger.Log($"{GetDatabaseName()}: Insert op done");
        }
        public void Update()
        {
            DoUpdate();
            _logger.Log($"{GetDatabaseName()}: Update op done");
        }
        public void Delete()
        {
            DoDelete();
            _logger.Log($"{GetDatabaseName()}: Delete op done");
        }
    }
    public class DatabaseFactory
    {
        public Database getSomeDatabase(int ch)
        {
            Database obj = null;
            switch (ch)
            {
                case 1:
                    obj = new MySqlDb();
                    break;
                case 2:
                    obj = new OracleDb();
                    break;
                case 3:
                    obj = new ServerDb();
                    break;
                default:
                    obj = null;
                    break;

            }
            return obj;
        }
    }

    public class MySqlDb : Database
    {
        protected override void DoDelete()
        {
            Console.WriteLine("Delete from MysqlDb");
        }

        protected override void DoInsert()
        {
            Console.WriteLine("Delete from MysqlDb");
        }

        protected override void DoUpdate()
        {
            Console.WriteLine("Update  from MysqlDb");
        }

        protected override string GetDatabaseName()
        {
            return "MySql";
        }
    }
    public class OracleDb : Database
    {
        protected override void DoDelete()
        {
            Console.WriteLine("Delete from Oracle");
        }

        protected override void DoInsert()
        {
            Console.WriteLine("Delete from Oracle");
        }

        protected override void DoUpdate()
        {
            Console.WriteLine("Update  from Oracle");
        }

        protected override string GetDatabaseName()
        {
            return "Oracle";
        }
    }

    public class ServerDb : Database
    {
        protected override void DoDelete()
        {
            Console.WriteLine("Delete from SqlServer");
        }

        protected override void DoInsert()
        {
            Console.WriteLine("Delete from SqlServer");
        }

        protected override void DoUpdate()
        {
            Console.WriteLine("Update  from SqlServer");
        }

        protected override string GetDatabaseName()
        {
            return "SqlServer";
        }
    }

    public class Logger
    {
        string filePath = @"C:\Users\Ajinkya\OneDrive\Attachments\Desktop\CDAC\DotNet\MyProject\14Demo_Oop_Inheritance\Data\Log.txt";
        private static Logger _logger = new Logger();
        private Logger()
        {
            Console.WriteLine("Logger Objects gets created!");
        }

        public static Logger GetLogger()
        {
            return _logger;
        }
        public void Log(string message)
        {
            FileStream fs = null;
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            }
            StreamWriter sw = new StreamWriter(fs);
            sw.WriteLine($"Logged -- {message} at {DateTime.Now.ToString()}");

            sw.Flush();
            sw.Close();
            fs.Close();
            Console.WriteLine("Done");
        }

        
        
    }
}

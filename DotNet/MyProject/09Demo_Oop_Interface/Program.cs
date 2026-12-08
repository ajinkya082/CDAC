namespace _09Demo_Oop_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {

                Console.WriteLine("Choose your Database : 1. Mysql, 2. Oracle, 3. Server");
                int choice = Convert.ToInt32(Console.ReadLine());

                DatabaseFactory df = new DatabaseFactory();
                IDatabase obj = df.getSomeDatabase(choice);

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
                    break;
                }
            }
        }
    }
    public interface IDatabase
    {
        void Insert();
        void Update();
        void Delete();
    }
    public class DatabaseFactory 
    {
        public IDatabase getSomeDatabase(int ch)
        {
            IDatabase obj = null;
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

    public class MySqlDb : IDatabase
    {
        public void Delete()
        {
            Console.WriteLine("Delete from MysqlDb");
        }

        public void Insert()
        {
            Console.WriteLine("Insert from MysqlDb");
        }

        public void Update()
        {
            Console.WriteLine("Update from MysqlDb");
        }
    }
    public class OracleDb : IDatabase
    {
        public void Delete()
        {
            Console.WriteLine("Delete from OracleDb");
        }

        public void Insert()
        {
            Console.WriteLine("Insert from OracleDb");
        }

        public void Update()
        {
            Console.WriteLine("Update from OracleDb");
        }
    }

    public class ServerDb : IDatabase
    {
        public void Delete()
        {
            Console.WriteLine("Delete from ServerDb");
        }

        public void Insert()
        {
            Console.WriteLine("Insert from ServerDb");
        }

        public void Update()
        {
            Console.WriteLine("Update from ServerDb");
        }
    }
}

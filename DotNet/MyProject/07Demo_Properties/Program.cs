namespace _07Demo_Properties
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp();
            Console.WriteLine("Enter Id:");
            emp.Id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(emp.Id);

            Console.WriteLine("Enter Your Name:");
            emp.Name = Console.ReadLine();

            if (emp.Name != null)
            {
                Console.WriteLine(emp.Name);
            }
            else
            {
                Console.WriteLine("Name Should Be Hugh Jackman Only");
            }

            Console.WriteLine("Enter Your Address:");
            emp.Address = Console.ReadLine();
            Console.WriteLine(emp.Address);

            Console.WriteLine("Is Emp Active ? T/F");
            emp.IsActive = Convert.ToBoolean(Console.ReadLine());
           

        }
    }
    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;
        private bool _IsActive;
        private string[] _Projects=new string[3];
        #region Getter , Setter
        public int Id
        {
            set
            {
                _Id=value;
            }
            get
            {
                return _Id;
            }
        }

        public string Name
        {
            set
            {
                if(value=="Hugh Jackman")
                {
                    _Name = value;
                }
                else
                {
                    _Name = null;
                }
                
            }
            get
            {
                return _Name;
            }
        }

        public string Address
        {
            set
            {
                _Address = value;
            }
            get
            {
                return _Address;
            }
        }

        public bool IsActive
        {
            set
            {
                _IsActive = value;

                if (_IsActive == true)
                {
                    Projects[0] = Console.ReadLine();
                    Projects[1] = Console.ReadLine();
                    Projects[2] = Console.ReadLine();

                    Console.WriteLine(Projects[0]);
                    Console.WriteLine(Projects[1]);
                    Console.WriteLine(Projects[2]);
                }
            }
            
        }

        public string[] Projects
        {
            get
            {
                return _Projects;
            }
        }
        #endregion
    }
}

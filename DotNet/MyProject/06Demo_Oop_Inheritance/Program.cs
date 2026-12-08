namespace _06Demo_Oop_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SpecialEmp sp = new SpecialEmp("IT",120,"Ramanna","Tamil Nadu");
            sp.WrapperToDisplay();
        }
    }
    public class Emp
    {
        public int _Id;
        public string _Name;
        public string _Address;

        public Emp()
        {
            _Id = 1;
            _Name = "Ajinkya";
            _Address = "Ahilyanagar";
        }
        public Emp(int id,string name,string address)
        {
            _Id=id;
            _Name = name;
            _Address = address;
        }
        public Emp(int id, string name)
        {
            _Id = id;
            _Name = name;
        }
        public Emp(string name, string address)
        { 
            _Name = name;
            _Address = address;
        }
        public void display()
        {
            Console.WriteLine("Display the details: ");

        }
    }
    public class SpecialEmp:Emp
    {
        private string _Dept;
        public SpecialEmp(string dept,int id,string nm,string a):base(id,nm,a)
        {
            _Dept = dept;
        }

        public void WrapperToDisplay()
        {
            display();
        }
    }
}

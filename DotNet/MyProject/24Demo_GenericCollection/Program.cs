namespace _24Demo_GenericCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region List<int>
            //List<int> list = new List<int>();
            //list.Add(20);
            //list.Add(10);
            //list.Add(5);
            //for (int i = 0; i < list.Count; i++)
            //{
            //    Console.WriteLine(list[i]);
            //}
            #endregion

            Emp emp = new Emp();
            emp.Id = 1;
            emp.Name = "Ajinkya";
            emp.Address = "Ahilyanagar";

            Emp emp1 = new Emp();
            emp1.Id = 2;
            emp1.Name = "Randy Orton";
            emp1.Address = "Miami ,Florida";

            #region List<Emp>
            //List<Emp> lst = new List<Emp>();
            //lst.Add(emp);
            //lst.Add(emp1);

            //for (int i = 0; i < lst.Count; i++)
            //{
            //    Console.WriteLine(lst[i].GetEmpDetails());
            //}
            #endregion

            Dictionary<int, Emp> dict = new Dictionary<int, Emp>();
            dict.Add(1, emp);
            dict.Add(2, emp1);
            foreach (int key in dict.Keys)
            {
                Console.WriteLine(dict[key].GetEmpDetails());
            }
        }
    }
    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }


        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }


        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }
        public string GetEmpDetails()
        {
            return $"Id: {Id}, Name: {Name}, Address: {Address}";
        }
    }
}

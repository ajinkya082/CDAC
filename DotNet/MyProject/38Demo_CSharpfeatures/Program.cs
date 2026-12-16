using System.Collections;
using System.Runtime.CompilerServices;

namespace _38Demo_CSharpfeatures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Custom Collection , ForeEach Implementation, IEnumerable

            //MyCustomClassCollection obj = new MyCustomClassCollection();
            //obj.AddElement(10);
            //obj.AddElement(20);
            //obj.AddElement(30);

            //ArrayList arr = obj.GetElements;
            //for (int i = 0; i <arr.Count ; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}
            //for (int i = 0; i < obj.GetElements.Count; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}
            //foreach (var item in obj.GetElements)
            //{
            //    Console.WriteLine(item);
            //}

            //MyClass myClass = new MyClass();
            //foreach (var item in myClass)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Predicate
            //Predicate<int> Even = no => no % 2 == 0;
            //Predicate<int> odd = no => no % 2 != 0;
            //int no = 22;
            //Console.WriteLine($"{no} is Even = {Even(no)} and is Odd = {odd(no)}");

            //Predicate<string> name = nm => nm == "Aj";
            //string nam = "Aj";
            //Console.WriteLine($"Name :{nam} is equal = {name(nam)}");


            #endregion

            #region Action Delegate
            //Action actionDel = delegate ()
            //{
            //    Console.WriteLine("HI HELLO THERE !");
            //};
            //actionDel();

            //Action actDel = () =>
            //{
            //    Display();
            //};
            //actDel();

            //Action act = new Action(Display);
            //act();
            #endregion

            #region Func<> Delegate
            Func<int, int, bool> sum = (n1, n2) => (n1 + n2) > 20;
            //Console.WriteLine(SumOf(10,20));
            Console.WriteLine(sum(10, 20));

            Func<int, int, int> func1 = new Func<int, int, int>(SumOf);
            Console.WriteLine(func1(10,20));


            #endregion
        }

        static void Display()
        {
            Console.WriteLine("Hi hello I am Working!");
        }
        static int SumOf(int n1,int n2)
        {
            return n1 + n2;
        }
    }

    public class MyClass : IEnumerable
    {
        private string[] days = new string[] { "Mon", "Tue", "Wed", "Thu" };
        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < days.Length; i++)
            {
                string day = days[i];
                yield return day;
            }
        }
    }
    public class MyCustomClassCollection()
    {
        private ArrayList arr=new ArrayList();
        
        public ArrayList GetElements
        {
            get { return arr; }
        }
        public void AddElement(object value)
        {
            arr.Add(value);
        }
    }
}

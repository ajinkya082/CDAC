using System.Numerics;

namespace _37Demo_CSharpFeatures
{
    internal class Program
    {
        public delegate bool MyDelegate(int no);
        static void Main(string[] args)
        {
            #region Normal calling to Check method
            //int[] arr = { 1, 2, 3, 4, 5, 6 };
            //int a = 12;
            //bool result = Check(a);
            //if (result)
            //{
            //    Console.WriteLine($"{a} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{a} is Less than 10");
            //} 
            #endregion

            #region Using Delegate
            //MyDelegate del = new MyDelegate(Even);
            //int n = 2;
            //bool result = del(n);
            //if (result)
            //{
            //    Console.WriteLine("Is Even!");
            //}
            //else
            //{
            //    Console.WriteLine("Is Odd!");
            //}
            #endregion

            #region Anonymous type methods
            //MyDelegate del = delegate (int num) { return num % 2 == 0; };
            //int no = 20;
            //if (del(no))
            //{
            //    Console.WriteLine("Is Even!");
            //}
            //else
            //{
            //    Console.WriteLine("Is Odd!");
            //}

            #endregion

            #region Predicate
            //Predicate<int> del = delegate (int num) { return num > 10; };
            //int no = 50;
            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is Less than 10");
            //}
            #endregion

            #region Delegate with Lambda Expression
            //MyDelegate del = num => num > 10;
            //int no = 4;
            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is Less than 10");
            //}
            #endregion

            #region ConvertToList
            //string[] days = { "Mon", "Tue", "Wed", "Thu" };
            //List<string> lst = days.ConvertToList();
            //foreach (var day in lst)
            //{
            //    Console.WriteLine(day);
            //}

            //int[] arr = { 1, 2, 3, 4, 5, 6, 7 };
            //List<int> lst = arr.ConvertToList();
            //foreach (var item in lst)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region MySelect/MyWhere Methods
            //Emp[] allEmps = new Emp[] {
            //new Emp(){ Id=1,Name="Ganesh",Address="Pune" },
            // new Emp(){ Id=2,Name="Suresh",Address="Panji" },
            //  new Emp(){ Id=3,Name="Ramesh",Address="Patna" },
            //  new Emp(){ Id=4,Name="Jignesh",Address="Mumbai" },
            //  new Emp(){ Id=5,Name="Prathmesh",Address="Goa" },
            //};

            //var FilteredEmpData = allEmps.MySelect().MyWhere();
            //foreach (var emp in FilteredEmpData)
            //{
            //    emp.GetEmpDetails();
            //}
            #endregion

            #region MySum
            int[] arr = { 1, 2, 3, 4, 5, 6 };
            double[] arr1 = { 1.3, 2.6, 3.8, 4.4, 5.1, 6.2 };
            Console.WriteLine(arr.MySum());
            Console.WriteLine(arr1.MySum());
            #endregion


        }
        static bool Check(int num)
        {
            return num > 10;
        }
        static bool Even(int num)
        {
            return num % 2 == 0;
        }
    }

    public class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public void GetEmpDetails()
        {
            Console.WriteLine($"Id:{Id}, Name: {Name}, Address: {Address}");
        }
    }
    public static class MyExtensionsClass
    {
        public static List<T> ConvertToList<T>(this IEnumerable<T> arr)
        {
            List<T> lst = new List<T>();
            foreach (var item in arr)
            {
                lst.Add(item);
            }
            return lst;
        }

        public static List<T> MySelect<T>(this IEnumerable<T> arr)
        {
            List<T> lst = new List<T>();
            foreach (var item in arr)
            {
                lst.Add(item);
            }
            return lst;
        }

        public static List<Emp> MyWhere(this List<Emp> arr)
        {
            List<Emp> lst = new List<Emp>();
            Console.WriteLine("Enter your City: ");
            string city = Console.ReadLine();
            foreach (var emp in arr)
            {
                if (emp.Address.ToLower().StartsWith(city.ToLower()))
                {
                    lst.Add(emp);
                }
            }
            return lst;
        }

        public static T MySum<T>(this IEnumerable<T> arr) //where T : INumber<T>  We can use for T Sum=T.Zero for this technique
        {
            //T sum = T.Zero;
            dynamic sum=0;
            foreach (var item in arr)
            {
                sum += item;
            }
            return sum;
        }
    }
}

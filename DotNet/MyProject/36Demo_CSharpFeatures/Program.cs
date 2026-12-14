using System.Text.Json;

namespace _36Demo_CSharpFeatures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"C:\Users\Ajinkya\OneDrive\Attachments\Desktop\CDAC\DotNet\MyProject\36Demo_CSharpFeatures\Data\HolderData1.txt";
            #region Partial Class
            //CMath cmath = new CMath();
            //cmath.Add(2, 5);
            //cmath.Sub(95, 50);
            #endregion

            #region Nullable Types
            //// value types can not be assigned with null, we get exception at compile time
            //// y is of Nullable type (? is sort hand syntax)

            //int? a = null;
            //Console.WriteLine(a.GetType().ToString());

            #endregion

            #region Collection Initializer
            //int[] arr = new int[30];
            //int[0]= 1;
            //int[1]= 11;
            //int[2]= 111;
            //int[3]= 1111;
            //int[4]= 11111;

            //int[] arr = new int[] { 1, 2, 3, 4, 5, 6 };
            //int[] numbers = { 1,11,111,1111,11111,111111 };
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}
            #endregion

            #region Auto- Properties
            //Emp emp = new Emp();
            //emp.Id = 111;
            //emp.Name = "Ron";
            //emp.Dept = "IT";
            //emp.Salary = 250252;
            //Console.WriteLine($"{emp.Salary} - {emp.Name}");
            #endregion

            #region Object Initializer
            //Emp emp = new Emp() { Id=111,Name="Ajinkya"};
            //Console.WriteLine($"Id: {emp.Id} Name: {emp.Name}");
            #endregion

            #region Implicit  Types+ Anonymous Types(Classes without name)
            //var emp1 = new Emp() { Id = 222, Name = "Nandini", Dept = "BDA" };
            //Console.WriteLine(emp1.GetType().ToString());

            //var emp1 = new Emp() { Id = 222, Name = "Nandini" };
            //Console.WriteLine(emp1.GetType().ToString());

            //var v1 = new { Name = "Ron", Sal = 223 };
            //Console.WriteLine(v1.GetType().ToString());

            //var v2 = new { Address = "Ron", Sal = 223 };
            //Console.WriteLine(v2.GetType().ToString());

            //var v3 = new { age =123, isPresent=true };
            //Console.WriteLine(v3.GetType().ToString());

            //List<string> days = new List<string>() { "Mon", "Tue", "Wed" };
            //for (int i = 0; i < days.Count; i++)
            //{
            //    Console.WriteLine(days[i]);
            //}
            #endregion

            #region Extension Method
            //int[] arr = { 1, 5, 8, 9, 7 };
            //int max = arr.Max();
            //Console.WriteLine(max);

            //int sum = arr.Sum();
            //Console.WriteLine(sum);

            //string[] words = { "one", "blue", "sum" };
            //string sMax = words.Max();
            //Console.WriteLine(sMax);

            //int[] numbers = { 4, 6, 8, 7, 3 };
            //List<int> lst = numbers.MyList();
            //foreach (var item in lst)
            //{
            //    Console.WriteLine(item);
            //}


            //int[] numbers = { 4, 6, 8, 7, 3 };
            //IEnumerable<int> lst = numbers.MyMethod<int>();
            //foreach (var item in lst)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine("Enter your Email Id: ");
            //string? emailid = Console.ReadLine();
            //if (emailid.checkForValidEmail())
            //{
            //    Console.WriteLine("Email Id is Valid");
            //}
            //else
            //{
            //    Console.WriteLine("Email Id is Not Valid");
            //}

            #endregion

            #region Anonymous Tyoes

            #region User Input with Object Initializer
            //Console.WriteLine("Enter your id : ");
            //int id = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine("Enter your name: ");
            //string nm = Console.ReadLine();
            //Console.WriteLine("Enter your Dept: ");
            //string dept = Console.ReadLine();
            //Console.WriteLine("Enter your salary: ");
            //double sal = Convert.ToDouble(Console.ReadLine());

            //Emp emp = new Emp() { Id = id, Name = nm, Dept = dept, Salary = sal };

            //emp.GetEmpDetails();
            #endregion

            #region Temporary Holder Class
            //Holder holder = new Holder();

            ////Fetching the records from db
            //Console.WriteLine("Enter your name: ");
            //holder.Name = Console.ReadLine();
            //Console.WriteLine("Enter Dept: ");
            //holder.Dept = Console.ReadLine();

            //holder.UIInputs();

            //Holder1 holder1 = new Holder1();

            //Console.WriteLine("Enter your name: ");
            //holder1.Name = Console.ReadLine();
            //Console.WriteLine("Enter your Salary: ");
            //holder1.Salary = Convert.ToDouble(Console.ReadLine());

            //holder1.UIInputs();

            #region Write Data in file of Holder class
            //FileStream fs = null;
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            //}
            //// StreamWriter write = new StreamWriter(fs);
            //JsonSerializer.Serialize(fs, holder);
            //JsonSerializer.Serialize(fs, holder1);
            //fs.Close();
            //Console.WriteLine("Done");
            #endregion

            #region Read the data
            //using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            //{
            //    JsonElement[] data = JsonSerializer.Deserialize<JsonElement[]>(fs);

            //    Holder holder = data[0].Deserialize<Holder>();
            //    Holder1 holder1 = data[1].Deserialize<Holder1>();

            //    holder.UIInputs();
            //    holder1.UIInputs();

            //}

            //fs.Close();

            #endregion

            #endregion

            #region Anonymous Types
            Console.WriteLine("Enter Name: ");
            string nm = Console.ReadLine();
            Console.WriteLine("Enter Dept: ");
            string dept = Console.ReadLine();

            var holder = new { Name = nm, Dept = dept };
            Console.WriteLine($"Name:{holder.Name} , Dept: {holder.Dept}");
            #endregion
            #endregion
        }
    }
    public static class Demo
    {
        public static List<int> MyList(this int[] arr)
        {
            List<int> lst = new List<int>();
            for (int i = 0; i < arr.Length; i++)
            {
                lst.Add(arr[i]);
            }
            return lst;
        }
        public static bool checkForValidEmail(this string emailid)
        {
            return emailid.Contains("@");
        }
        public static IEnumerable<T> MyMethod<T>(this T[] arr)
        {
            List<T> lst = new List<T>();
            for (int i = 0; i < arr.Length; i++)
            {
                lst.Add(arr[i]);
            }
            return lst;
        }
    }
    public class Emp
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Dept { get; set; }
        public double? Salary { get; set; }

        public void GetEmpDetails()
        {
            Console.WriteLine($"Id: {Id} , Name: {Name} , Dept: {Dept} , Salary: {Salary}");
        }
    }

    public class Holder
    {
        public string Name { get; set; }
        public string Dept { get; set; }

        public void UIInputs()
        {
            Console.WriteLine($"Name: {Name}, Dept: {Dept}");
        }
    }

    public class Holder1
    {
        public string Name { get; set; }
        public double Salary { get; set; }

        public void UIInputs()
        {
            Console.WriteLine($"Name: {Name}, Salary: {Salary}");
        }
    }
}

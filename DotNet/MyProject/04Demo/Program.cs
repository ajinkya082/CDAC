namespace _04Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Input,Output,and Type Conversion
            //Console.WriteLine("Enter 1st number:");
            //int n1 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Enter 2nd number:");
            //int n2 = Convert.ToInt32(Console.ReadLine());

            //int sum = n1 + n2;
            //string op = string.Format("sum ={0} ", sum);
            //Console.WriteLine(op);
            //Console.WriteLine($"sum = {sum}");

            #endregion

            #region Data Types Demo
            //int x = 10;
            //double d = 20.23;
            //bool isTrue = true;
            //char ch = 'A';
            //string str = "something";
            //Console.WriteLine($"X = {x} , d = {d}");

            //string op2 = string.Format($"x = {x} , d = {d} , isTrue = {isTrue} , str = {str} , ch = {ch}");
            //Console.WriteLine(op2);
            #endregion

            #region Datatypes input from users

            //Console.WriteLine("Enter double number : ");
            //double d = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter your name :");
            //string name = Console.ReadLine();
            //Console.WriteLine("Enter True or False :");
            //bool isTrue = Convert.ToBoolean(Console.ReadLine());

            //string op = string.Format($"{d} , {name} , {isTrue}");
            //Console.WriteLine(op);

            #endregion

            #region Boxing and Unboxing
            ////Type Casting : Converting from one value to another value
            //double d = 23.3;
            //int num = Convert.ToInt32(d);

            //Console.WriteLine( num);

            ////Boxing
            //Object obj = num;
            //Console.WriteLine(obj);
            //Console.WriteLine(obj.GetType().ToString());

            ////UnBoxing
            //int num2 = Convert.ToInt32(obj);
            //Console.WriteLine(num2);

            ////Type Casting : Reference to Reference 
            //String str = "abcd";
            //Object obj2 = str;
            //Person p = new Person();
            //Object obj4 = p;

            //Person p1 = (Person)obj4;
            //Person p1 = obj4 as Person;


            //Console.WriteLine(obj2);
            #endregion

            #region Inheritance
            //Person person = new Emp();
            //person.show();

            //Emp emp = new Emp();
            //emp.show();
            ////emp.M1();
            //emp.M1("Pratik");
            #endregion

            #region Read,ReadKey,ReadLine
            Console.WriteLine("Enter a Character ");
            int asciivalue = Console.Read();
            Console.WriteLine(asciivalue);

            Console.Write("Press any key to exit...");
            ConsoleKeyInfo keyInfo = Console.ReadKey();
            Console.WriteLine($"\nYou pressed: {keyInfo.Key} (Char: '{keyInfo.KeyChar}')");
            #endregion
        }
    }
}

public class Person
{
    public void M1()
    {
        Console.WriteLine("M1() : Person");
    }
    public void show()
    {
        Console.WriteLine("Person : Show()");
    }
}

public class Emp : Person
{
    public void M1(string name)
    {
        Console.WriteLine($"M1() : Emp {name}");
    }
    public new  void show()
    {
        Console.WriteLine("Emp : Show()");
    }
}

namespace _18Demo_Delegate
{
    public delegate void MyDelegate();
    public delegate void MyDelegate2();
    public delegate string MyDelegate3(string name);
    public delegate void MyDelegate4(int[] arr);
    public delegate void MyDelegate5(int num);
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDelegate delObj = new MyDelegate(M1);
            //Normal 
            delObj();
            delObj.Invoke();

            //Second 
            MyDelegate2 del2 = new MyDelegate2(M2);
            del2();

            Demo demo = new Demo();
            MyDelegate3 del3 = new MyDelegate3(demo.GetName);
            Console.WriteLine(del3("Lakhan"));

            MyDelegate2 delDemo = new MyDelegate2(Demo.Display);
            delDemo();

            MyDelegate4 delArr = new MyDelegate4(demo.ArrayData);
            delArr(new int[] { 1, 2, 3, 4, 5 });

            MyDelegate delUserInput = new MyDelegate(demo.UserInput);
            delUserInput();

        }
        static void M1()
        {
            Console.WriteLine("Hello");
        }
        static void M2()
        {
            Console.WriteLine("Bye");
        }
    }
    public class Demo
    {
        public string GetName(string name)
        {
            return $"Nam hai {name}";
        }
        public static void Display()
        {
            Console.WriteLine("Display from Demo Class");
        }

        public void ArrayData(int[] arr)
        {
            
            for(int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
        }
        public void UserInput()
        {

            Console.WriteLine("Enter your number:");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Number is {num}");
        }
    }
}

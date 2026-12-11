namespace _23Demo_Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath cmath = new CMath();

            #region Old Way 
            //int p = 200;
            //int q = 300;
            //Console.WriteLine($"Before Swapping P={p} , Q={q}");
            //cmath.Swap<int>(ref p, ref q);
            //Console.WriteLine($"After Swapping P={p} , Q={q}");

            //cmath.Add<int>(p, q);
            //string str1 = "Alice";
            //string str2 = "Tina";

            //cmath.Swap<string>(ref str1, ref str2);
            //Console.WriteLine($"After Swapping str1={str1} , str2={str2}"); 
            #endregion

            #region Demo 2
            //cmath.Add<int>(2, 3);

            //cmath.Greet(100, "david", "John", "Sam");
            //cmath.Display("Hugh Jackman", "NYC");
            #endregion

            Demo demo = new Demo();
            //MyDel<string> del = new MyDel<string> (demo.Greet);
            //del("Hugh Jackman");

            //bool b1 =demo.Display<int, string, bool, double>(10, "abcd", true, 24.44);
            //Console.WriteLine(b1);

            double a, c;
            demo.Calculate(5, out a, out c);
            Console.WriteLine($"Area = {a}, Circumference = {c}");

        }
    }
    public class CMath
    {
        public void Swap<T>(ref T x,ref T y)
        {
            T temp;
            temp = x;
            x = y;
            y = temp;
        }
        public void Add<T>(T x,T y)
        {
            dynamic d1 = x;
            dynamic d2 = y;
            Console.WriteLine($"Addition {d1 + d2}");
        }
        public void Greet(int x,params string[] players)
        {
            Console.WriteLine(x);
            for (int i = 0; i < players.Length; i++)
            {
                Console.WriteLine($"Hello, {players[i]}!"); ;
            }
        }
        public void Display(string name,string city = "Mumbai")
        {
            Console.WriteLine($"{name} from {city}");
        }

    }
    public class Demo
    {
        public void Greet<T>(T name)
        {
            Console.WriteLine($"Hi, {name}");
        }

        public R Display<P, Q, R, S>(P n1, Q n2, R n3, S n4)
        {
            return n3;
        }
        public void Details<T1, T2, T3, T4>(in T1 n1, in T2 n2, in T3 n3, T4 result)
        {
            Console.WriteLine(n2);
        }

        public void Calculate(double radius, out double area, out double circumference)
        {
            area = 3.14 * radius * radius;
            circumference = 2 * 3.14 * radius;
        }
    }
}


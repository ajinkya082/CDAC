namespace _05Demo_Oop_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Simple Inheritance
            //DerivedClass dObj = new DerivedClass();
            //BaseClass bObj = new DerivedClass();
            //dObj.M1();
            //bObj.M1();
            #endregion
            #region Math Class
            AdvMath simpleMath = new AdvMath();
            simpleMath.add(2, 5);
            simpleMath.sub(50, 5);
            simpleMath.mult(2, 36);
            #endregion


        }
    }
    public class BaseClass
    {
        public  virtual void M1()
        {
            Console.WriteLine("M1() Method from Derived Class!");
        }
    }
    public class DerivedClass:BaseClass
    {
        public override void M1()
        {
            Console.WriteLine("M1() from Derived Class!!");
        }
    }

    public class SMath
    {
        public virtual void add(int x,int y)
        {
            int sum = x + y;
            Console.WriteLine("Addition ={0}",sum);
            Console.WriteLine($"Sum = {sum}");
        }

        public void sub(int x,int y)
        {
            Console.WriteLine($"Sub = {x-y}");
        }
    }
    public class AdvMath:SMath
    {
        public override void add(int x,int y)
        {
            Console.WriteLine($"{x + y + 100}");
        }

        public void mult(int x,int y)
        {
            Console.WriteLine($"Mult = {x*y}");
        }
    }
}

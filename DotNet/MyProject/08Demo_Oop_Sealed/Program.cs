namespace _08Demo_Oop_Sealed
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cmath s = new SMath();
            s.Add(2, 4);
        }
    }
    public class Cmath
    {
        public virtual void Add(int x,int y)
        {
            Console.WriteLine($"Addition={x + y}");
        }
    }

    public class SMath:Cmath
    {
        public sealed override void Add(int x, int y)
        {
            Console.WriteLine($"Addition={x + y + 1000}");
        }
    }
    //public class DMath:SMath
    //{
    //    override 
    //}
}

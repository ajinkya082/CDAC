using _16Demo_Library;
namespace _17Demo_Oop_Lib_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath obj = new CMath();
            obj.Add(2, 3);
        }
    }
    public class Demo : CMath
    {
        public void Wrapper()
        {
            base.Square(5);
            base.Mult(5, 6);
            base.Add(8, 6);
        }
    }
}

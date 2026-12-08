namespace _12Demo_Oop_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDemo d = new Demo();
            d.show();
            d.Log("You are dumb");
        }
    }
    public interface IDemo
    {
        void show();
        public void Log(string message)
        {
            Console.WriteLine(message);
        }
    }
    public class Demo : IDemo
    {
        public void show()
        {
            Console.WriteLine("Show() of Demo class");
        }
        public void Log(string message)
        {
            Console.WriteLine($"Message ={message}");
        }
    }
}

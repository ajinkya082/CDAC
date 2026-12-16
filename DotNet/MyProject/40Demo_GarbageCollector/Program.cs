namespace _40Demo_GarbageCollector
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Demo demo = new Demo();
            //demo.Greet("NAMAN");
            //demo.Dispose();

            using(Demo demo=new Demo())
            {
                Console.WriteLine(GC.GetGeneration(demo));//returns current gc columns
                demo.Greet("Jack");
            }
            Console.WriteLine(GC.MaxGeneration.ToString());
            GC.Collect(2);
        }
    }
    public class Demo:IDisposable
    {
       

        public void Greet(string name)
        {
            Console.WriteLine($"Hi {name}");
        }
        public void Dispose()
        {
            Console.WriteLine("Dispose() Method gets called");
            GC.SuppressFinalize(this);
        }
    }
}

namespace _39Demo_ExceptionHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int x = 10;
                int y = 2;
                if (y == 0)
                {
                    throw new MyCustomException("Divide by Zero is Illegal!");
                }
                int result = x / y;
                Console.WriteLine(result);
            }
            catch (MyCustomException my)
            {
                Console.WriteLine(my.Message);
            }
            catch(DivideByZeroException d)
            {
                Console.WriteLine(d.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
    public class MyCustomException:Exception
    {
        public MyCustomException(string message):base(message)
        {
            
        }
    }
}

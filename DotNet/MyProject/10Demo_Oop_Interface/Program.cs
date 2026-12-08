namespace _10Demo_Oop_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Choose your Drinks: 1.ColdDrink, 2.HotDrink");
            int choice = Convert.ToInt32(Console.ReadLine());
            DrinkFactor factory = new DrinkFactor();
            IDrink obj = factory.getSomeDrink(choice);
            obj.GetDrink();
        }
    }
    public interface IDrink
    {
        void GetDrink();
    }
    public class DrinkFactor
    {
        IDrink obj = null;
        public IDrink getSomeDrink(int ch)
        {
            
            switch (ch)
            {
                case 1:
                    obj = new ColdDrink();
                    break;
                case 2:
                    obj = new HotDrink();
                    break;
                default:
                    obj = null;
                    break;
            }
            return obj;
        }
    }
    public class ColdDrink : IDrink
    {
        public void GetDrink()
        {
            Console.WriteLine("I will have Cold Coffee!");
        }
    }
    public class HotDrink : IDrink
    {
        public void GetDrink()
        {
            Console.WriteLine("I will have hot tea!");
        }
    }
}

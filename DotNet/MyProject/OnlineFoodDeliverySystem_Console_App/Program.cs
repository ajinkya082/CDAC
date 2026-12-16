
using OnlineFoodDeliverySystemAssignment;

namespace OnlineFoodDeliverySystem_Console_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=============== Veg ===============");
            VegMenu veg = new VegMenu();
            veg.ShowMenu();

            Console.WriteLine("=============== Non-Veg ===============");
            NonVegMenu nv = new NonVegMenu();
            nv.ShowMenu();

            //Console.WriteLine("Choose your Menu : 1.Veg, 2.Non-Veg ");
            //int choice = Convert.ToInt32(Console.ReadLine());


            FoodMenuFactory factory = new FoodMenuFactory();
            IMenu menu = factory.GetSomeFood(choice);

            Console.WriteLine("Enter Your Choice For Dinner ? Veg OR Non-Veg? ");
            string menu = Console.ReadLine().ToLower();

            menu.ShowMenu();
        }
    }
}

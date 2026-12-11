namespace OnlineFoodDeliverySystemAssignment
{
    public class VegMenu:IMenu
    {
        private string[] _veg = new string[] { "Palak Paneer","Paneer Masala","Dosa","Mutter Paneer"};
        public string[] Veg
        {
            get
            {
                return _veg;
            }
        }
        public void ShowMenu()
        {
           for(int i = 0; i < Veg.Length; i++)
            {
                Console.WriteLine(Veg[i]);
            }
        }

    }
    public class NonVegMenu : IMenu
    {
        private string[] _nonveg = new string[] { "Chicken Masala","Chicken Curry","Chicken Handi","Chicken Shawrma"};

        public string[] Nonveg
        {
            get
            {
                return _nonveg;
            }
        }
        public void ShowMenu()
        {
            for(int i = 0; i < Nonveg.Length; i++)
            {
                Console.WriteLine(Nonveg[i]);
            }
        }
    }
    public interface IMenu
    {
        void ShowMenu();
    }
    public class FoodMenuFactory
    {
        public IMenu GetSomeFood(int choice)
        {
            IMenu menu = null;
            if (choice == 1)
            {
                menu = new VegMenu();
            }
            else
            {
                menu = new NonVegMenu();
            }
            return menu;
        }
    }
}

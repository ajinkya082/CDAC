namespace _19Demo_MultiCastDelegate
{
    public delegate void EventHandler();
    internal class Program
    {
        static void Main(string[] args)
        {
            AnnualFunction obj = new AnnualFunction();
            EventHandler del = new EventHandler(obj.WelcomeDrink);
            del += obj.Welcome;
            del += obj.GuestSpeech;
            Console.WriteLine("Is Georgia Meloni Here?");
            bool IsHere = Convert.ToBoolean(Console.ReadLine());
            if (IsHere)
            {
                del += obj.SpecialGuestSpeech;
            }
            else
            {
                del -= obj.SpecialGuestSpeech;
            }
            del += obj.Performance;
            del += obj.DinnerParty;
            del += obj.GoodBye;
            del += obj.PackUp;
            del();
        }
    }
    public class AnnualFunction
    {
        public void WelcomeDrink()
        {
            Console.WriteLine("Ye Ghe .... Piun Tak..");
        }  
        public void Welcome()
        {
            Console.WriteLine("Welcome you all to the Grand Annual Function!!");
        }
        public void GuestSpeech()
        {
            Console.WriteLine("Guest : DOne for the day and enjoy the function!!");
        }
        public void SpecialGuestSpeech()
        {
            Console.WriteLine("Twinkle Twinkle Little Star, How I Wonder What You Are, Up Above the Hill So High," +
                " Like A Diamond In The Sky!! Wah Wah");

        }
        public void Performance()
        {
            Console.WriteLine("Dance Priti Dance: Winner-Priti Yadav");
        }
        public void DinnerParty()
        {
            Console.WriteLine("Kha le Bhai... Bhuka Rah Jayega!!");
        }
        public void GoodBye()
        {
            Console.WriteLine("Good Night All of You .!");
        }
        public void PackUp()
        {
            Console.WriteLine("Pack-Up..!");
        }
    }
}

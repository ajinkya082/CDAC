namespace _20Demo_Events_Program
{
    public delegate void ResultHandler();
    internal class Program
    {
        static void Main(string[] args)
        {
            Student std = new Student();
            Console.WriteLine("Do you want result in EMail?");
            bool email = Convert.ToBoolean(Console.ReadLine());
            if (email)
            {
                std._Pass = new ResultHandler(std.EmailResult);
                std._Fail = new ResultHandler(std.SMSResult);
            }
        }
    }
    public class Student
    {
        public event ResultHandler _Pass;
        public event ResultHandler _Fail;
        private int _Marks;
        public int Marks
        {
            set
            {
                _Marks = value;
                if (_Marks > 40)
                {
                    _Pass(_Marks);
                }
                else
                {
                    _Fail(_Marks);
                }
            }
        }
        public void EmailResult(int marks)
        {
            Console.WriteLine($"Email sent for marks : {marks}");
        }
        public void SMSResult(int marks)
        {
            Console.WriteLine($"SMS sent for marks : {marks}");
        }
        public void Pass_Student(int marks)
        {
            Console.WriteLine($"Congratulation, you have passed with {marks} marks !!!");
        }
        public void Fail_Student(int marks)
        {
            Console.WriteLine($"Congratulation, you have failed with {marks} marks !!!");
        }
    }
}

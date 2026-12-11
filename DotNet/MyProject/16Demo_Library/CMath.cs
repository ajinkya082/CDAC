namespace _16Demo_Library
{
    public class CMath
    {
        //Acess Modifier
        public void Add(int x,int y)
        {
            Console.WriteLine($"CMath Add {x+y}");
        }
        private void Sub(int x,int y)
        {
            Console.WriteLine($"CMath Sub {x-y}");
        }
        protected void Mult(int x,int y)
        {
            Console.WriteLine($"CMath Mult {x*y}");
        }
        internal void Div(int x,int y)
        {
            Console.WriteLine($"CMath Div {x/y}");
        }
        protected internal void Square(int x)
        {
            Console.WriteLine($"CMath Square {x*x}");
        }
    }
    public class Test
    {
        CMath obj = new CMath();
        public void WrapperTest()
        {
            obj.Square(5);
            obj.Div(4, 2);
            obj.Add(6, 6);
        }
    }
}

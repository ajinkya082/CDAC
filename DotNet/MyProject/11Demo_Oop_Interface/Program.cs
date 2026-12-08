using System.Xml.Linq;
using static _11Demo_Oop_Interface.Demo;

namespace _11Demo_Oop_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Implicit way of Implicit Interface
            //CMath cmath = new CMath();
            //cmath.Add(2, 3);
            //cmath.Sub(14, 5);
            //cmath.Mult(6, 7);
            //Demo demo = new Demo();
            //demo.display("Hugh Jackman");
            #endregion


            IX xobj = new CMath();
            xobj.Add(2, 3);
            xobj.Sub(14, 3);

            IY yobj = new CMath();
            yobj.Add(2, 3);
            yobj.Mult(14, 3);
        }
    }
    public interface ITest
    {
        void display(string name);
        void Log(string msg);
    }
    public class Demo : ITest
    {
        public void display(string name)
        {
            Console.WriteLine($"Name={name}");
        }

        public void Log(string msg)
        {
            Console.WriteLine($"Message = {msg}");
        }
        public interface IX
        {
            void Add(int x, int y);
            void Sub(int x, int y);
        }
        public interface IY
        {
            void Add(int x, int y);
            void Mult(int x, int y);
        }

        #region Implicit way of Interface 
        //  public class CMath : IX, IY
        //    {
        //        public void Add(int x, int y)
        //        {
        //            Console.WriteLine($"Add = {x + y}");
        //        }
        //        public void Sub(int x, int y)
        //        {
        //            Console.WriteLine($"Sub = {x - y}");

        //        }
        //        public void Mult(int x, int y)
        //        {
        //            Console.WriteLine($"Mult = {x * y}");
        //        }
        //    }
        //} 
        #endregion

        public class CMath : IX, IY
        {
            void IX.Add(int x, int y)
            {
                Console.WriteLine($"Add = {x + y}");
            }
            void IX.Sub(int x, int y)
            {
                Console.WriteLine($"Sub = {x - y}");
            }
            void IY.Add(int x, int y)
            {
                Console.WriteLine($"Add = {x + y + 100}");
            }

            void IY.Mult(int x, int y)
            {
                Console.WriteLine($"Mult = {x * y}");
            }
        }

    }
}
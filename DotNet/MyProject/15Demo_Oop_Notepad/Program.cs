namespace _15Demo_Oop_Notepad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region language based implementation

            EnglishSpellChecker enp = new EnglishSpellChecker();
            Notepad np = new Notepad(enp);
            np.Copy();
            np.DoSpellCheck();
            #endregion
        }
    }
    public class Notepad
    {
        SpellCheckerFactory factory = new SpellCheckerFactory();
        ISpellChecker _checker = null;
        public Notepad(ISpellChecker somechecker)
        {
            if (somechecker == null)
            {
                _checker = factory.GetSomeSpellChecker(null);
            }
            else
            {
                _checker = somechecker;
            }
        }
        //public Notepad(string lang)
        //{
        //    if (lang == null)
        //    {
        //        _checker = new EnglishSpellChecker();
        //    }
        //    else
        //    {
        //        _checker = factory.GetSomeSpellChecker(lang); 
        //    }
        //}
        public void Cut()
        {
            Console.WriteLine("Cut done");
        }
        public void Copy()
        {
            Console.WriteLine("Copy done");
        }
        public void Paste()
        {
            Console.WriteLine("Paste done");
        }
        public void DoSpellCheck()
        {
            _checker.SpellCheck();
        }

    }
    public interface ISpellChecker
    {
        void SpellCheck();
    }
    public class SpellCheckerFactory //Factory Class creates all objects only
    {
        public ISpellChecker GetSomeSpellChecker(string lang)
        {
            ISpellChecker checker = null;
            switch (lang)
            {
                case "en":
                    checker = new EnglishSpellChecker();
                    break;
                case "sp":
                    checker = new SpanishSpellChecker();
                    break;
                case "gr":
                    checker = new GermanSpellChecker();
                    break;
                default:
                    checker = new EnglishSpellChecker();
                    break;
            }
            return checker;
        }
    }

    public class EnglishSpellChecker:ISpellChecker
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spell done in English Language");
        }
    }
    public class GermanSpellChecker:ISpellChecker
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spell done in German Language");
        }
    }
    public class SpanishSpellChecker:ISpellChecker
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spell done in Spanish Language");
        }
    }
    public class HindiSpellChecker:ISpellChecker
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spell done in Hindi Language");
        }
    }
    public class KlingonSpellChecker:ISpellChecker
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spell done in Klingon Language");
        }
    }

}

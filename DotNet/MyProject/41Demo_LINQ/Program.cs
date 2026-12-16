namespace _41Demo_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            var EvenResult = arr.MySelect().MyWhere(x => x % 2 == 0);

            var OddResult = arr.MySelect().MyWhere(x => x % 2 != 0);
            foreach (var n in EvenResult)
            {
                Console.WriteLine(n);
            }
            foreach (var n in OddResult)
            {
                Console.WriteLine(n);
            }
        }
    }
    public static class MyClass
    {
        public static List<T> MySelect<T>(this IEnumerable<T> source)
        {
            var list = new List<T>();
            foreach (var item in source)
            {
                list.Add(item);
            }
            return list;
        }

        public static IEnumerable<int> MyWhere(this IEnumerable<int> source, Func<int,bool> predicate)
        {
            List<int> result = new List<int>();
            foreach (var no in source)
            {
                if (predicate(no))
                {
                    result.Add(no);
                }
            }
            return result;
        }
    }
}

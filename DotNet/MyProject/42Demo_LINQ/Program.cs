namespace _42Demo_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Emp> allEmps =new List<Emp> {
              new Emp(){ Id = 11, Name="Ganesh", Address="Pune"},
                new Emp(){ Id = 12, Name="Prathamesh", Address="Mumbai"},
                new Emp(){ Id = 13, Name="Suresh", Address="Patna"},
                new Emp(){ Id = 14, Name="Jignesh", Address="Malad"},
                new Emp(){ Id = 15, Name="Sarvesh", Address="Pandharpur"},
                new Emp(){ Id = 16, Name="Mahesh", Address="Pune"},
                new Emp(){ Id = 17, Name="Dinesh", Address="Mulund"},
                new Emp(){ Id = 18, Name="Vighnesh", Address="Panji"},
                new Emp(){ Id = 19, Name="Nagesh", Address="MP"},
                new Emp(){ Id = 20, Name="Rupesh", Address="UP"},
            };
            #region Code with functionalities
            //Console.WriteLine("Enter your city : ");
            //string city = Console.ReadLine().ToLower();

            //Func<Emp, bool> del = emp => emp.Address.ToLower().StartsWith(city);
            //var filterData = new List<Emp>();
            //foreach (var emp in allEmps)
            //{
            //    if (del(emp))
            //    {
            //        filterData.Add(emp);
            //    }
            //}
            //foreach (var emp in filterData)
            //{
            //    emp.GetEmpDetails();
            //}


            #endregion

            #region LINQ with Built-in Extension
            //Console.WriteLine("Enter your city : ");
            //string city = Console.ReadLine().ToLower();
            //var filterData = (from emp in allEmps
            //                  where emp.Address.ToLower().StartsWith(city)
            //                  select emp);
            //foreach (var emp in filterData)
            //{
            //    emp.GetEmpDetails();
            //}
            #endregion

            #region LINQ:Language Integrated Query
            //Console.WriteLine("Enter your city : ");
            //string city = Console.ReadLine().ToLower();
            //var filterData = (from emp in allEmps
            //                  select emp);
            //foreach (var emp in filterData)
            //{
            //    emp.GetEmpDetails();
            //}
            //var filterData = (from emp in allEmps
            //                  where emp.Address.ToLower().StartsWith(city)
            //                  select emp);
            //allEmps.Add(new Emp(){Id:22,Name:"Ramesh", Address:"Akkalkot"}); is valid for this method only 
            //foreach (var emp in filterData)
            //{
            //    emp.GetEmpDetails();
            //}

            //var filterData = (from emp in allEmps
            //                  where emp.Address.ToLower().StartsWith(city)
            //                  select emp).ToList();
            //foreach (var emp in filterData)
            //{
            //    emp.GetEmpDetails();
            //}
            #endregion

            #region LINQ with Holder Class
            //Console.WriteLine("Enter your city : ");
            //string city = Console.ReadLine().ToLower();

            //var filterData = (from emp in allEmps
            //                  where emp.Address.ToLower().StartsWith(city)
            //                  select new Holder() { HName = emp.Name, HAddress = emp.Address }).ToList();
            //foreach (var emp in filterData)
            //{
            //    emp.GetEmpDetails();
            //}

            #endregion

            #region LINQ: with Tuples
            // Anonymous Types
            //Console.WriteLine("Enter your city : ");
            //string city = Console.ReadLine().ToLower();

            //var filterData = (from emp in allEmps
            //                  where emp.Address.ToLower().StartsWith(city)
            //                  select new { A_Name = emp.Name, A_Address = emp.Address }).ToList();
            //foreach (var t in filterData)
            //{
            //    Console.WriteLine($"Name: {t.A_Name} , Address: {t.A_Address}");
            //}
            //---------------Tuples-------------------------
            //var filterData = (from emp in allEmps
            //                  where emp.Address.ToLower().StartsWith(city)
            //                  select  (emp.Name, emp.Address)).ToList();
            //foreach (var t in filterData)
            //{
            //    Console.WriteLine($"Name: {t.Name} , Address: {t.Address}");
            //}
            #endregion

            #region LINQ with orderby
            //int[]arr= { 1, 5, 2, 8, 3, 6, 4, 10, 9 };
            //var numbers = (from no in arr
            //               where (no % 2 == 0) orderby no descending
            //               select no);
            //foreach (var no in numbers)
            //{
            //    Console.WriteLine(no);
            //}
            #endregion
        }
    }
    
    public class Holder
    {
        public string HName { get; set; }
        public string HAddress { get; set; }

        public void GetEmpDetails()
        {
            Console.WriteLine($"Name: {HName} , Address: {HAddress}");
        }
    }
    public class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public void GetEmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address:{Address}");
        }
    }
}

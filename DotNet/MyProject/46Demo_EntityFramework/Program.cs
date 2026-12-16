using _46Demo_EntityFramework.DAL;
using _46Demo_EntityFramework.Models;
using Microsoft.EntityFrameworkCore;

namespace _46Demo_EntityFramework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CdacDbContext _dbcontext = new CdacDbContext();
            while (true)
            {
                Console.WriteLine("Select db operation: 1.Select \n2.Insert \n3.Update \n4.Delete " +
                    "\n5.select using Stored Process \n6.GetEmpById using Stored Procedure");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        var allEmps = _dbcontext.emps.ToList();
                        foreach (var emp in allEmps)
                        {
                            Console.WriteLine($"Id: {emp.Id}, Name: {emp.Name}, Address: {emp.Address}");
                        }
                        break;
                    case 2:
                        Emp empToBeInserted = new Emp();
                        Console.WriteLine("Enter Name:");
                        empToBeInserted.Name = Console.ReadLine();
                        Console.WriteLine("Enter Address:");
                        empToBeInserted.Address = Console.ReadLine();

                        _dbcontext.emps.Add(empToBeInserted);
                        _dbcontext.SaveChanges();
                        break;
                    case 3:
                        Console.WriteLine("Enter Id to be updated:");
                        int id = Convert.ToInt32(Console.ReadLine());

                        var empToBeEdited=_dbcontext.emps.Find(id);

                        Console.WriteLine("Enter Name:");
                        empToBeEdited.Name = Console.ReadLine();
                        Console.WriteLine("Enter Address:");
                        empToBeEdited.Address = Console.ReadLine();

                        _dbcontext.SaveChanges();
                        break;
                    case 4:
                        Console.WriteLine("Enter Id to be updated:");
                        int idToBeDeleted = Convert.ToInt32(Console.ReadLine());

                        var empToBeDeleted= _dbcontext.emps.Find(idToBeDeleted);

                        _dbcontext.emps.Remove(empToBeDeleted);
                        _dbcontext.SaveChanges();

                        break;
                    case 5:
                        var allEmpsData=_dbcontext.emps.FromSqlRaw("EXEC GetEmp").ToList();
                        foreach (var emp in allEmpsData)
                        {
                            Console.WriteLine($"Id: {emp.Id}, Name: {emp.Name}, Address: {emp.Address}");
                        }
                        break;
                    case 6:
                        Console.WriteLine("Enter id to be searched: ");
                        int idToBeSearched = Convert.ToInt32(Console.ReadLine());
                        var empByIdStoredProcedure= _dbcontext.emps.FromSqlRaw("EXEC GetEmpById @Id={0}", idToBeSearched).ToList();
                        foreach (var emp in empByIdStoredProcedure)
                        {
                            Console.WriteLine($"Id: {emp.Id}, Name: {emp.Name}, Address: {emp.Address}");
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid Operations!");
                        break;
                }



                Console.WriteLine("Do you want to continue: y/n");
                string ynChoice = Console.ReadLine().ToLower();
                if (ynChoice=="n")
                {
                    break;
                }
            }
        }
    }
}

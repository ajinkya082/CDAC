using _44Demo_Connected.DataAccessLayer;
using _44Demo_Connected.Models;

namespace _44Demo_Connected
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CdacDB _dbContext = new CdacDB();
            int noOfRowsAffected = 0;
            while (true)
            {

                Console.WriteLine("Enter your database Operation Choice: ");
                Console.WriteLine("1.Select \n2.Select By Id \n3.Insert \n4.Update \n5.Delete");
                Console.WriteLine("Enter Choice For Stored Procedures 6.Insert Dept 7.Insert Emp 8.GetEmp By Dept");

                int opChoice = Convert.ToInt32(Console.ReadLine());
                switch (opChoice)
                {
                    case 1:
                        var emps= _dbContext.GetAllEmps();
                        foreach (var e in emps)
                        {
                            Console.WriteLine($"Id:{e.Id}, Name: {e.Name}, Address= {e.Address}");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Enter id to be searched : ");
                        int selectById = Convert.ToInt32(Console.ReadLine());
                        //var e=_dbContext.GetAllEmps().Where(e=>e.Id==selectById);
                        Emp emp = _dbContext.GetEmpById(selectById);
                        Console.WriteLine($"Id:{emp.Id}, Name: {emp.Name}, Address= {emp.Address}");
                        break;
                    case 3:
                        Emp empToBeInserted = new Emp();
                        Console.WriteLine("Enter new Id: ");
                        empToBeInserted.Id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter new Name : ");
                        empToBeInserted.Name = Console.ReadLine();
                        Console.WriteLine("Enter new Address : ");
                        empToBeInserted.Address = Console.ReadLine();
                        noOfRowsAffected = _dbContext.AddEmp(empToBeInserted);
                        if (noOfRowsAffected > 0)
                        {
                            Console.WriteLine("Record Inserted Successfully!");
                        }
                        break;
                    case 4:
                        Emp empToBeUpdated = new Emp();
                        Console.WriteLine("Enter new Id to be updated: ");
                        empToBeUpdated.Id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter new Name to be updated: ");
                        empToBeUpdated.Name = Console.ReadLine();
                        Console.WriteLine("Enter new Address to be updated: ");
                        empToBeUpdated.Address = Console.ReadLine();
                        noOfRowsAffected = _dbContext.EditEmp(empToBeUpdated,empToBeUpdated.Id);
                        if (noOfRowsAffected > 0)
                        {
                            Console.WriteLine("Record Updated Successfully!");
                        }
                        break;
                    case 5:
                        
                        Console.WriteLine("Enter new Id to be Deleted: ");
                        int id = Convert.ToInt32(Console.ReadLine());
                        
                        noOfRowsAffected = _dbContext.DeleteEmp(id);
                        if (noOfRowsAffected > 0)
                        {
                            Console.WriteLine("Record Updated Successfully!");
                        }
                        break;
                    case 6:
                        Console.WriteLine("Enter Department Name to Insert: ");
                        string deptName = Console.ReadLine();
                        _dbContext.InsertDepartment(deptName);
                        //_dbContext.InsertDepartment("Sales");
                        break;
                    case 7:
                        _dbContext.InsertEmployee("Hanuman",1);
                        _dbContext.InsertEmployee("Ram",1);
                        _dbContext.InsertEmployee("Ravan",2);
                        _dbContext.InsertEmployee("Bheem",1);
                        _dbContext.InsertEmployee("Bali",2);
                        _dbContext.InsertEmployee("Sugreev",1);
                        break;
                    case 8:
                        Console.WriteLine("Enter dept id:");
                        int dId = Convert.ToInt32(Console.ReadLine());
                        _dbContext.GetEmployeeByDepartment(dId);
                        break;
                    default:
                        Console.WriteLine("Invalid Choice!!!");
                        break;
                }

                Console.WriteLine("Do you want to continue?");
                string ynCh = Console.ReadLine();
                if (ynCh == "n")
                {
                    break;

                }
            }
        }
    }
}

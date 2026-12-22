using _07Demo_ViewModel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace _07Demo_ViewModel.Controllers
{
    public class HomeController : Controller
    {
        List<Emp> emps = new List<Emp>()
        {
            new Emp(){Id=11,Name="Tina",Address="Delhi"},
            new Emp(){Id=12,Name="Mina",Address="Mumbai"},
            new Emp(){Id=13,Name="Seema",Address="Solapur"},
            new Emp(){Id=14,Name="Karren",Address="NYC"},
        };

        List<Customer> customers = new List<Customer>()
        {
            new Customer(){CId=111,CName="Paras",BillAmount=2238.11},
            new Customer(){CId=112,CName="Benjamin",BillAmount=2256.56},
            new Customer(){CId=113,CName="Stokes",BillAmount=3363.32},
            new Customer(){CId=114,CName="Jos",BillAmount=500.55},
        };
        public IActionResult Index()
        {
            //return View("Index",emps);
            CdacViewModel dac= new CdacViewModel() { allEmpsRecords=emps,allCustomerRecords= customers };
            return View(dac);
        }
        public IActionResult Index3()
        {
            //return View("Index",emps);
            ArrayList arr = new ArrayList() { emps, customers };
            return View(arr);
        }
        public IActionResult Index2()
        {
            //return View("Index",emps);
            return View(emps);
        }
        public IActionResult Index1()
        {
            List<string> fruits = new List<string> { "Apple", "Banana", "Kiwi" };

            ViewBag.Fruits = fruits;

            return View();
        }
    }
}

using _01Demo_EFCore.DAL;
using _01Demo_EFCore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _01Demo_EFCore.Controllers
{
    public class HomeController : Controller
    {
        private CdacDbContext _dbContext = null;
        public HomeController(CdacDbContext context)
        {
            _dbContext = context;
        }
        public IActionResult GetCustomerData()
        {
            var result=_dbContext.customers.ToList();
            return View(result);
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

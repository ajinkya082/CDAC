using _09Demo_ConnectedAdoNET.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _09Demo_ConnectedAdoNET.Controllers
{
    public class HomeController : Controller
    {
        private readonly CdacDbContext _dbContext;
        public HomeController(CdacDbContext context)
        {
            _dbContext = context;       
        }
        public IActionResult GetEmpData()
        {
            var emps = _dbContext.SelectEmpRecords();
            return View(emps);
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

using _10Demo_MVCFilters.Filters;
using _10Demo_MVCFilters.ModelBinders;
using _10Demo_MVCFilters.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _10Demo_MVCFilters.Controllers
{
    //[AuthFilter]
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Demo()
        {
            return View();
        }
        public IActionResult GetData([ModelBinder(typeof(EmpModelBinder))]List<Emp>emps)
        {
            return null;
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

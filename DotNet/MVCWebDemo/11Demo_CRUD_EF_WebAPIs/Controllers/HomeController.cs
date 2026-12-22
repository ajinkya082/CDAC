using _11Demo_CRUD_EF_WebAPIs.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _11Demo_CRUD_EF_WebAPIs.Controllers
{
    public class HomeController : Controller
    {
        private readonly YCPDbContext _dbContext;
        public HomeController(YCPDbContext context)
        {
            _dbContext = context;
        }
        public IActionResult Index()
        {
            var result = _dbContext.emps.ToList();
            return View(result);
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        public IActionResult Create(Emp empTOBeInserted)
        {
            _dbContext.emps.Add(empTOBeInserted);
            _dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        //Edit Method
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var emp = _dbContext.emps.Find(id);
            return View(emp);
        }

        [HttpPost]
        public IActionResult Edit(Emp empTOBeEdited)
        {
            var empFound = _dbContext.emps.Find(empTOBeEdited.Id);
            empFound.Name = empTOBeEdited.Name;
            empFound.Address = empTOBeEdited.Address;
            _dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        //Delete Method
        
        public IActionResult Delete(int id)
        {
            var emp = _dbContext.emps.Find(id);
            _dbContext.emps.Remove(emp);
            _dbContext.SaveChanges();
            return RedirectToAction("Index");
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

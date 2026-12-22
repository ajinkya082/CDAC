using _08Demo_LayoutPages.Models;
using Microsoft.AspNetCore.Mvc;

namespace _08Demo_LayoutPages.Controllers
{
    public class HomeController : Controller
    {
        List<Product> products = new List<Product>()
            {
                new Product(){Id=1,Name="Iphone",Description="Iphone 18pro",ImageUrl="~/Images/iphone 18pro.jpeg",Prices=164000.00},
                new Product(){Id=2,Name="Doll",Description="Doll",ImageUrl="~/Images/doll.jpeg",Prices=150.00},
                new Product(){Id=3,Name="Reno 15",Description="Mobile 256GB",ImageUrl="~/Images/reno15.jpeg",Prices=50000.00},
                new Product(){Id=4,Name="Pixel 10 pro",Description="Mobile-Google",ImageUrl="~/Images/pixel10pro.jpeg",Prices=150000.00},
            };
        public IActionResult Index()
        {
            ViewBag.Title = "Home";
            return View();
        }
        public IActionResult About()
        {
            ViewBag.Title = "About";
            return View();
        }
        public IActionResult Contact()
        {
            ViewBag.Title = "Contact";
            return View();
        }
        public IActionResult GetEmpData()
        {
            List<Emp> emps = new List<Emp>()
            {
                new Emp(){Id=11,Name="Paris Kamble" ,Address="Pari Universe"},
                new Emp(){Id=12,Name="Raman Singh" ,Address="Punjab Universe"},
                new Emp(){Id=13,Name="King Kong" ,Address="Other Universe"},
            };
            return View(emps);
        }

        public IActionResult GetProducts()
        {
            return View(products);
        }
        public IActionResult ShowProduct(int id)
        {
            var product = products.Find(p => p.Id == id);
            ProductViewModel vm = new ProductViewModel()
            {
                Product = product,
                CategoryName = "Electronics",
                isInStock = true,
                Message = "Grab New Year's Discount Offer: 50%!!"
            };
            return View(vm);
        }
    }
}

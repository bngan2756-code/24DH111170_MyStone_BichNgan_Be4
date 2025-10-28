using System;
using System.Linq;
using System.Web.Mvc;
using _24DH111170_MyStone.Models;

namespace _24DH111170_MyStone.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // GET: Admin/Home
        public ActionResult Index()
        {
            ViewBag.TotalProducts = db.Products.Count();
            ViewBag.TotalCategories = db.Categories.Count();
            ViewBag.TotalUsers = db.Users.Count();
            ViewBag.MonthlyRevenue = db.Products.Any()
                ? db.Products.Sum(p => (decimal?)p.ProductPrice * 10) ?? 0
                : 0;
                                    var categoryStats = db.Categories
                                  .Select(c => new
                                  {
                                      Name = c.CategoryName,
                                      Count = c.Products.Count()
                                  })
                                  .ToList();

            ViewBag.CategoryNames = categoryStats.Select(x => x.Name).ToList();
            ViewBag.ProductCounts = categoryStats.Select(x => x.Count).ToList();

          
            var random = new Random();
            var last6Months = Enumerable.Range(0, 6)
                .Select(i => DateTime.Now.AddMonths(-i))
                .OrderBy(d => d)
                .ToList();
            ViewBag.Months = last6Months.Select(m => m.ToString("MM/yyyy")).ToList();
            ViewBag.RevenueData = last6Months.Select(_ => random.Next(50, 200)).ToList();
            ViewBag.TopProducts = db.Products
                                    .OrderByDescending(p => p.ProductPrice)
                                    .Take(5)
                                    .ToList();

            return View();
        }
    }
}

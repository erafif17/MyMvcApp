using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcApp2.Data;
using MyMvcApp2.Models;
using System.Diagnostics;

namespace MyMvcApp2.Controllers
{
    public class HomeController(AppDbContext context) : Controller
    {
        private readonly AppDbContext _context = context;

        public async Task<IActionResult> Index()
        {
            var employeeList = await _context.Employees.AsNoTracking().ToListAsync();
            var viewmodel = new HomeIndexViewModel
            {
                Employees = employeeList
            };

            return View(viewmodel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

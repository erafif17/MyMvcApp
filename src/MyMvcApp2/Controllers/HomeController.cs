using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyMvcApp2.Data;
using MyMvcApp2.Entities;
using MyMvcApp2.Models;
using System.Diagnostics;

namespace MyMvcApp2.Controllers
{
    public class HomeController(AppDbContext context) : Controller
    {
        private readonly AppDbContext _context = context;

        [HttpGet]
        public async Task<IActionResult> IndexAsync()
        {
            var employeeList = await _context
                .Employees
                .AsNoTracking()
                .Select(x => new EmployeeViewModel
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Department = x.Department,
                })
                .ToListAsync();
            var viewmodel = new HomeIndexViewModel
            {
                Employees = employeeList
            };

            return View(viewmodel);
        }

        [HttpGet]
        public IActionResult CreateEmployee()
        {
            var departments = new List<string> { "Research and Development", "Product Management", "Support", "Engineering", "Legal", "Sales", "Training" };
            var departmentListItem = departments.Order().Select(x => new SelectListItem
            {
                Value = x,
                Text = x,
            });

            ViewBag.Departments = departmentListItem;

            return PartialView("_CreateEmployeeModal");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployeeAsync(EmployeeCreateViewModel submissionModel)
        {
            var employee = new Employee
            {
                FirstName = submissionModel.FirstName,
                LastName = submissionModel.LastName,
                Department = submissionModel.Department,
            };

            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();

            var viewmodel = new EmployeeViewModel
            {
                Id = employee.Id,
                FirstName = submissionModel.FirstName,
                LastName = submissionModel.LastName,
                Department = submissionModel.Department,
            };

            Response.Headers.Append("HX-Trigger", "employee-created");

            return PartialView("_CreateEmployee", viewmodel);
        }

        [HttpGet]
        public async Task<IActionResult> DetailsEmployeeAsync(int id)
        {
            var employee = await _context
                .Employees
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new EmployeeViewModel
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Department = x.Department
                })
                .FirstOrDefaultAsync();

            if (employee is null)
            {
                return NotFound();
            }

            return PartialView("_DetailsEmployeeModal", employee);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteEmployeeAsync(int id)
        {
            var employee = await _context
                .Employees
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new EmployeeViewModel
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Department = x.Department
                })
                .FirstOrDefaultAsync();

            if (employee is null)
            {
                return NotFound();
            }

            return PartialView("_DeleteEmployeeModal", employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("DeleteEmployee")]
        public async Task<IActionResult> DeleteEmployeeConfirmedAsync(int id)
        {
            var employee = await _context
                .Employees
                .FindAsync(id);

            if (employee is null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            Response.Headers.Append("HX-Trigger", "employee-deleted");

            return PartialView("_DeleteEmployee");
        }

        [HttpGet]
        public async Task<IActionResult> EditEmployeeAsync(int id)
        {
            var employee = await _context
                .Employees
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new EmployeeViewModel
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Department = x.Department
                })
                .FirstOrDefaultAsync();

            if (employee is null)
            {
                return NotFound();
            }

            return PartialView("_EditEmployeeModal", employee);
        }

        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

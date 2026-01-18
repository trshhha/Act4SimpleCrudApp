using Microsoft.AspNetCore.Mvc;
using Act4SimpleCrudApp.Models;
using Act4SimpleCrudApp.Data;
using Act4SimpleCrudApp.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Act4SimpleCrudApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeeController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;

        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddEmployeeViewModel viewModel)
        {
            var employee = new Employee
            {
                Id = Guid.NewGuid(),
                Name = viewModel.Name,
                Email = viewModel.Email,
                EmployeeNumber = viewModel.EmployeeNumber,
                IsActive = viewModel.IsActive
            };

            await dbContext.Employees.AddAsync(employee);
            await dbContext.SaveChangesAsync();

            return View();
        }

        [HttpGet]

        public async Task<IActionResult> List()
        {
            var employee = await dbContext.Employees.ToListAsync();
            return View(employee);
        }
    }
}
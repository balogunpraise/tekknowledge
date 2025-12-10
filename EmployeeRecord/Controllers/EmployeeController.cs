using EmployeeRecord.Data;
using EmployeeRecord.Models;
using EmployeeRecord.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EmployeeRecord.Controllers
{
    public class EmployeeController : Controller
    {
        private ApplicationContext _context;
        public EmployeeController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees
                .Include(x => x.Department).ToListAsync();
            var result = employees.Select(x => new EmployeeVm
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                Department = x.Department.Name
            }).ToList();
            @ViewBag.Employees = result;
            return View();
        }


        [HttpPost]
        public async Task<ActionResult> Index(EmployeeVm request)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Invalid input";
                return RedirectToAction("Index");
            }
            else
            {
                var deptId = 1;
                if (!string.IsNullOrWhiteSpace(request.Department))
                {
                    var dept = await _context.Departments
                    .FirstOrDefaultAsync(x => x.Name.ToLower() == request.Department.ToLower());
                    deptId = dept.Id;
                }
                
                var employee = new Employee
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email,
                    DepartmentId = deptId
                };
                await _context.Employees.AddAsync(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }



        }


        // Http Methods: 
        //HttpGet, HttpPost, HttpPut, HttpDelete, HttpPatch 


        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _context.Employees
                .Include(x => x.Department).FirstOrDefaultAsync(x => x.Id == id);
            if (employee == null)
            {
                return NotFound();
            }

            var employeeVm = new EmployeeVm
            {
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                Department = employee.Department.Name

            };
            return View(employeeVm);
        }

        [HttpPatch]
        public async Task<IActionResult> Edit(int id, EmployeeVm request)
        {
            
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Invalid input";
                return View();
            }

            var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
            if (employee == null)
            {
                ViewBag.Error = "Employee not found";
                return View();
            }

            employee.FirstName = request.FirstName;
            employee.LastName = request.LastName;
            employee.Email = request.Email;

            _context.Update(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);
            if (employee == null)
            {
                ViewBag.Error = "Employee not found";
                return View();
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}

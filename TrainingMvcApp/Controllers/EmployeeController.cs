using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EFTrainingLibrary.Models;
using EFTrainingLibrary.Repos;
using Microsoft.AspNetCore.Authorization;
using TrainingMvcApp.Filters;

namespace TrainingMvcApp.Controllers
{
    [Authorize]
    [TypeFilter(typeof(CustomExceptionFilter))]
    public class EmployeeController : Controller
    {
        IEmployeeRepository employeeRepo;
        public EmployeeController(IEmployeeRepository repository)
        {
            employeeRepo = repository;
        }
        // GET: EmployeeController
        public async Task<ActionResult> Index()
        {
            List<Employee> employees = await employeeRepo.GetAllEmployeesAsync();
            return View(employees);
        }

        // GET: EmployeeController/Details/5
        public async  Task<ActionResult> Details(int eid)
        {
            Employee emp = await employeeRepo.GetEmployeeAsync(eid);
            return View(emp);
        }

        // GET: EmployeeController/Create
        public async Task<ActionResult> Create()
        {
            return View();
        }

        // POST: EmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Employee employee)
        {
            
                await employeeRepo.NewEmployeeAsync(employee);
                return RedirectToAction(nameof(Index));
           
        }

        // GET: EmployeeController/Edit/5
        [Route("Employee/Edit/{eid}")]

        public async Task< ActionResult> Edit(int eid)
        {
            Employee emp = await employeeRepo.GetEmployeeAsync(eid);
            return View(emp);
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Employee/Edit/{eid}")]
        public async  Task<ActionResult> Edit(int eid,Employee employee)
        {
            
                await employeeRepo.UpdateEmployeeAsync(eid, employee);
                return RedirectToAction(nameof(Index));
            
        }

        // GET: EmployeeController/Delete/5
        [Route("Employee/Delete/{eid}")]
        [Authorize(Roles = "Admin")]
        public async  Task<ActionResult> Delete(int eid)
        {
            Employee emp = await employeeRepo.GetEmployeeAsync(eid);
            return View(emp);
        }

        // POST: EmployeeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]

        [Route("Employee/Delete/{eid}")]
        public async Task<ActionResult> Delete(int eid, IFormCollection collection)
        {
           
            
                await employeeRepo.DeleteEmployeeAsync(eid);
                return RedirectToAction(nameof(Index));
            
            
        }
    }
}

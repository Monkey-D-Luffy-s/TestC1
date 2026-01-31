using Microsoft.AspNetCore.Mvc;
using TestC1MVC.Models;
using TestC1MVC.Repo.RepoContracts;

namespace TestC1MVC.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly IEmpRepo _empRepo;
        public EmployeesController(IEmpRepo empRepo)
        {
            _empRepo = empRepo;
        }
        public async Task<IActionResult> Employees()
        {
            List<Employees> empList = await _empRepo.GetAllEmployeesAsync();
            return View(empList);
        }

        public async Task<IActionResult> EmployeeDetails(Guid id)
        {
            if(id == Guid.Empty)
            {
                return BadRequest();
            }
            Employees? emp = await _empRepo.GetEmployeeByIDAsync(id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }

        public IActionResult AddEmployee()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee(Employees employee)
        {
            if (ModelState.IsValid)
            {
                await _empRepo.AddEmployeeAsync(employee);
                return RedirectToAction("Employees");
            }
            return View(employee);
        }

        public async Task<IActionResult> UpdateEmployee(Guid id)
        {
            if(Guid.Empty == id)
            {
                return BadRequest();
            }
            Employees? emp = await _empRepo.GetEmployeeByIDAsync(id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployee(Employees employee)
        {
            if (ModelState.IsValid)
            {
                Employees? updatedEmp = await _empRepo.UpdateEmployeeAsync(employee);
                if (updatedEmp == null)
                {
                    return NotFound();
                }
                return RedirectToAction("Employees");
            }
            return View(employee);
        }


        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            if(id == Guid.Empty)
            {
                return BadRequest();
            }
            bool isDeleted = await _empRepo.DeleteEmployeeAsync(id);
            if (!isDeleted)
            {
                return NotFound();
            }
            return RedirectToAction("Employees");
        }
    }
}

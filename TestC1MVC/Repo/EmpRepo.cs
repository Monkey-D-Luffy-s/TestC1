using TestC1MVC.Models;
using TestC1MVC.Repo.RepoContracts;
using TestC1MVC.Data;
using Microsoft.EntityFrameworkCore;

namespace TestC1MVC.Repo
{
    public class EmpRepo : IEmpRepo
    {
        private readonly EmployeeDbContext _context;
        public EmpRepo(EmployeeDbContext context)
        {
            _context = context;
        }
        public async Task<Employees?> AddEmployeeAsync(Employees employee)
        {
            employee.EmployeeID = Guid.NewGuid();
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task<bool> DeleteEmployeeAsync(Guid EmpID)
        {
            Employees existingEmployee = await _context.Employees.FindAsync(EmpID);
            if (existingEmployee == null) return false;

            _context.Employees.Remove(existingEmployee);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Employees>> GetAllEmployeesAsync()
        {
            return await _context.Employees.AsNoTracking().ToListAsync();
        }

        public async Task<Employees?> GetEmployeeByIDAsync(Guid EmpID)
        {
            return await _context.Employees.FindAsync(EmpID);
        }

        public async Task<Employees?> UpdateEmployeeAsync(Employees employee)
        {
            Employees existingEmployee = await _context.Employees.FindAsync(employee.EmployeeID);

            if (existingEmployee == null) return null;

            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Desingation = employee.Desingation;
            existingEmployee.DepartmentID = employee.DepartmentID;
            existingEmployee.Age = employee.Age;
            await _context.SaveChangesAsync();
            return existingEmployee;
        }
    }
}

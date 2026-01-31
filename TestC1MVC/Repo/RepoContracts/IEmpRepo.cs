using TestC1MVC.Models;

namespace TestC1MVC.Repo.RepoContracts
{
    public interface IEmpRepo
    {
        Task<List<Employees>> GetAllEmployeesAsync();

        Task<Employees?> GetEmployeeByIDAsync(Guid EmpID);

        Task<Employees?> AddEmployeeAsync(Employees employee);

        Task<Employees?> UpdateEmployeeAsync( Employees employee);

        Task<bool> DeleteEmployeeAsync(Guid EmpID);
    }
}

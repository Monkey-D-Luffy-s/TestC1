using System.ComponentModel.DataAnnotations;

namespace TestC1MVC.Models
{
    public class Employees
    {
        [Key]
        public Guid EmployeeID { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
    
        public string Desingation { get; set; }
        public string DepartmentID { get; set; }

        public int Age { get; set; }

    }
}

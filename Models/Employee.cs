using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerApp.Models
{
    public class Employee
    {
        public int Id { get; set; } // primary key

        [Required]
        [Display(Name = "Full Name")] // changes label shown on page from FullName to Full Name
        public string FullName { get; set; }

        [Required]
        public string Department { get; set; }

        [Range(1, 1000000)] // salary must be between 1-1000000
        public decimal Salary { get; set; }
    }
}
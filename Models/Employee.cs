using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerApp.Models
{
    public class Employee
    {
        public int Id { get; set; } // primary key

        [Required]
        [Display(Name = "Full Name")] // changes label shown on page from FullName to Full Name
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Range(1, 1000000)] // salary must be between 1-1000000
        public decimal Salary { get; set; }

        // --- NEW BUSINESS LOGIC FOR TESTING ---
        public decimal CalculateAnnualBonus()
        {
            if (Salary < 0)
            {
                throw new ArgumentException("Salary cannot be negative.");
            }

            return Salary * 0.10m; // Bonus is 10% of the salary
        }
    }
}
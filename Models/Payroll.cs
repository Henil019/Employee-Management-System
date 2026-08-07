using System;
using System.ComponentModel.DataAnnotations;

namespace EMS.Models
{
    public class Payroll
    {
        public int PayrollId { get; set; }

        [Required(ErrorMessage = "Payroll Code is required")]
        [Display(Name = "Payroll Code")]
        public string PayrollCode { get; set; }

        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Please select an Employee")]
        [Display(Name = "Employee")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Basic Salary is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Basic Salary cannot be negative")]
        [Display(Name = "Basic Salary")]
        public decimal BasicSalary { get; set; }

        [Required(ErrorMessage = "Bonus is required. Enter 0 if none.")]
        [Range(0, double.MaxValue, ErrorMessage = "Bonus cannot be negative")]
        public decimal Bonus { get; set; }

        [Required(ErrorMessage = "Deduction is required. Enter 0 if none.")]
        [Range(0, double.MaxValue, ErrorMessage = "Deduction cannot be negative")]
        public decimal Deduction { get; set; }

        [Display(Name = "Net Salary")]
        public decimal NetSalary { get; set; }

        [Required(ErrorMessage = "Salary Month is required")]
        [Display(Name = "Salary Month")]
        public string SalaryMonth { get; set; }

        [Required(ErrorMessage = "Salary Year is required")]
        [Display(Name = "Salary Year")]
        public int SalaryYear { get; set; }

        [Display(Name = "Payment Status")]
        public string PaymentStatus { get; set; }

        [Display(Name = "Payment Date")]
        public DateTime? PaymentDate { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        // Helper properties for views
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
    }
}

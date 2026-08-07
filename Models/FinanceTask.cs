using System;
using System.ComponentModel.DataAnnotations;

namespace EMS.Models
{
    public class FinanceTask
    {
        public int TaskId { get; set; }

        public int CompanyId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(255)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required(ErrorMessage = "Finance Role is required")]
        [Display(Name = "Finance Role")]
        public string FinanceRole { get; set; }

        [Required(ErrorMessage = "Assign to Employee is required")]
        [Display(Name = "Assigned To")]
        public int AssignedToEmployeeId { get; set; }

        public string Status { get; set; }

        [Required(ErrorMessage = "Due Date is required")]
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DueDate { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        // Helper properties for views
        public string AssignedToEmployeeName { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace EMS.Models
{
    public class ProjectAssignment
    {
        public int AssignmentId { get; set; }
        
        [Required(ErrorMessage = "Please select a Project")]
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Please select an Employee")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; }

        public DateTime AssignedDate { get; set; }

        // Helper properties for displaying in Views
        public string ProjectName { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }

        public string ProjectStatus { get; set; }
        public DateTime? ProjectStartDate { get; set; }
        public DateTime? ProjectEndDate { get; set; }
        public string ProjectDescription { get; set; }
    }
}

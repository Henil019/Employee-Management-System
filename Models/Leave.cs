using System;
using System.ComponentModel.DataAnnotations;

namespace EMS.Models
{
    public class Leave
    {
        public int LeaveId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Please Select Leave Type")]
        public string LeaveType { get; set; }

        [Required(ErrorMessage = "Please Select From Date")]
        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; }

        [Required(ErrorMessage = "Please Select To Date")]
        [DataType(DataType.Date)]
        public DateTime ToDate { get; set; }

        public int TotalDays { get; set; }

        [Required(ErrorMessage = "Please Enter Reason")]
        [StringLength(500)]
        public string Reason { get; set; }

        public string Status { get; set; }

        public int? ApprovedBy { get; set; }

        public DateTime? ApprovedDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
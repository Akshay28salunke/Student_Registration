using System.ComponentModel.DataAnnotations;

namespace Student_Registration.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string? FirstName { get; set; }
        
        [Required]
        public string? LastName { get; set; }

        [Required]
        public string? Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? Gender { get; set; }
       
        //public int DepartmentId { get; set; }
        //public string PhotoOfPath { get; set; }
    }
}

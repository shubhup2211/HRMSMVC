using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace HRMSMVC.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        public string? ProfilePhoto { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Designation is required.")]
        public int DesignationId { get; set; }

        [Required(ErrorMessage = "Manager is required.")]
        public int ManagerId { get; set; }

        [Required(ErrorMessage = "Date of Joining is required.")]
        [DataType(DataType.Date)]
        public DateTime DOJ { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; }

        public DateTime? CreatedAt { get; set; }/* = DateTime.UtcNow;*/

        public DateTime? ModifyAt { get; set; }
    }
}

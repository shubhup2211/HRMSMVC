using System.ComponentModel.DataAnnotations;

namespace HRMSMVC.Models
{
    public class Manager
    {
        [Key]
        public int ManagerId { get; set; }

        [Required(ErrorMessage = "Manager Name is required.")]
        public string ManagerName { get; set; }

        [Required(ErrorMessage = "Department is required.")]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; }

        public DateTime? CreatedAt { get; set; }/* = DateTime.UtcNow;*/

        public DateTime? ModifyAt { get; set; }
    }
}

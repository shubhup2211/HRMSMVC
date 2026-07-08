using System.ComponentModel.DataAnnotations;

namespace HRMSMVC.Models
{
    public class Designation
    {
        [Key]
        public int DesignationId { get; set; }

        [Required(ErrorMessage = "Designation Name is required.")]
        public string DesignationName { get; set; }

        [Required(ErrorMessage = "Department is required.")]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; }

        public DateTime? CreatedAt { get; set; }/* = DateTime.UtcNow;*/

        public DateTime? ModifyAt { get; set; }
    }
}

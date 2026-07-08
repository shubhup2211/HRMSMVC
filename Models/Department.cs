using System.ComponentModel.DataAnnotations;

namespace HRMSMVC.Models
{
    public class Department
    {
       
        public int Id { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? ModifyAt { get; set; }
    }
}

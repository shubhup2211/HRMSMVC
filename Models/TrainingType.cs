using System.ComponentModel.DataAnnotations;

namespace HRMSMVC.Models
{
    public class TrainingType
    {
        [Key]
        public int TrainingTypeId { get; set; }

        [Required(ErrorMessage = "Training Type is required.")]
        public string Type { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? ModifyAt { get; set; }
    }
}

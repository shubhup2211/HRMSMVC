using System.ComponentModel.DataAnnotations;

namespace HRMSMVC.Models
{
    public class Training
    {
        [Key]
        public int TrainingId { get; set; }

        [Required(ErrorMessage = "Trainer is required.")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage = "Training Type is required.")]
        public int TrainingTypeId { get; set; }

        [Required(ErrorMessage = "Employee is required.")]
        public int EmployeeId { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; }

        [Required(ErrorMessage = "Start Date is required.")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End Date is required.")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? ModifyAt { get; set; }
    }
}

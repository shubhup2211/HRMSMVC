namespace HRMSMVC.Models
{
    public class TrainingCombine
    {
        public List<Training>? TrainingList { get; set; }
        public Training Training { get; set; }

        public List<Trainer>? TrainerList { get; set; }
        public List<TrainingType>? TrainingTypeList { get; set; }
        public List<Employee>? EmployeeList { get; set; }
    }
}

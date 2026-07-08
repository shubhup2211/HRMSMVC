namespace HRMSMVC.Models
{
    public class DesignationCombine
    {
        public List<Designation>? DesignationList { get; set; }

        public Designation Designations { get; set; }

        public List<Department>? DepartmentList { get; set; }

        public List<Employee>? EmployeeList { get; set; }
    }
}

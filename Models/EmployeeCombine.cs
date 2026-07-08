namespace HRMSMVC.Models
{
    public class EmployeeCombine
    {
        public List<Employee>? EmployeeList { get; set; }

        public Employee Employees { get; set; }

        public List<Role>? RoleList { get; set; }

        public List<Manager>? ManagerList { get; set; }

        public List<Department>? DepartmentList { get; set; }

        public List<Designation>? DesignationList { get; set; }
    }
}

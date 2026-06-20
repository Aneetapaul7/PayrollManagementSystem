namespace PayrollManagementSystem.Models
{
    public class EmployeeModel
    {
        public int EmployeeId { get; set; }

        public string? EmployeeName { get; set; }

        public string? Address { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public DateTime JoinDate { get; set; }

        public decimal BasicSalary { get; set; }

        public int DepartmentId { get; set; }

        public int LoginId { get; set; }

        public string? DepartmentName { get; set; }
    }
}

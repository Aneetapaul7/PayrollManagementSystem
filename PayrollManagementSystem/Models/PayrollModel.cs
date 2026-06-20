namespace PayrollManagementSystem.Models
{
    public class PayrollModel
    {

        public int PayrollId { get; set; }

        public int EmployeeId { get; set; }

        public int PayrollMonth { get; set; }

        public int PayrollYear { get; set; }

        public decimal BasicSalary { get; set; }

        public decimal Allowance { get; set; }

        public decimal Deduction { get; set; }

        public decimal NetSalary { get; set; }

        public DateTime GeneratedDate { get; set; }

        public string? EmployeeName { get; set; }
    }
}

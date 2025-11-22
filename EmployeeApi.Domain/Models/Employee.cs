namespace EmployeeApi.Domain.Models
{
    public class Employee : EmployeeBase
    {
        public Guid Id { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime UpdatedDate { get; set; }
    }

    public class AddEmployeeRequest : EmployeeBase
    {

    }

    public class EmployeeBase
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Department { get; set; }
        public double Salary { get; set; }
    }
}
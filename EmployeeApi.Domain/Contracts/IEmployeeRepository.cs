using EmployeeApi.Domain.Models;

namespace EmployeeApi.Domain.Contracts
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        Task<IEnumerable<Employee>> GetByDepartment(string department);
    }
}
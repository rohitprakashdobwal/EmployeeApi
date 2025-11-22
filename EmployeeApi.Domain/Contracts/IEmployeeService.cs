using EmployeeApi.Domain.Models;

namespace EmployeeApi.Domain.Contracts
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee> GetByIdAsync(Guid id);
        Task<Employee> CreateAsync(Employee emp);
        Task UpdateAsync(Employee emp);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<Employee>> GetByDepartmentAsync(string department);
    }
}
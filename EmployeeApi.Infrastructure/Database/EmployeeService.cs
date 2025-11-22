using EmployeeApi.Domain.Contracts;
using EmployeeApi.Domain.Models;

namespace EmployeeApi.Infrastructure.Database
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork uow;

        public EmployeeService(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync() => await uow.Employees.GetAllAsync();

        public async Task<Employee> GetByIdAsync(Guid id) => await uow.Employees.GetByIdAsync(id);

        public async Task<Employee> CreateAsync(Employee emp)
        {
            emp.Id = emp.Id == Guid.Empty ? Guid.NewGuid() : emp.Id;
            emp.CreatedDate = DateTime.UtcNow;
            emp.UpdatedDate = DateTime.UtcNow;
            await uow.Employees.AddAsync(emp);
            await uow.SaveAsync();
            return emp;
        }

        public async Task UpdateAsync(Employee emp)
        {
            var existing = await uow.Employees.GetByIdAsync(emp.Id);
            if (existing == null) throw new KeyNotFoundException("Employee not found");


            // map fields (simple manual map shown)
            existing.Name = emp.Name;
            existing.Email = emp.Email;
            existing.Phone = emp.Phone;
            existing.Department = emp.Department;
            existing.Salary = emp.Salary;
            existing.UpdatedDate = DateTime.UtcNow;


            uow.Employees.Update(existing);
            await uow.SaveAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var existing = await uow.Employees.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException("Employee not found");
            uow.Employees.Delete(existing);
            await uow.SaveAsync();
        }

        public async Task<IEnumerable<Employee>> GetByDepartmentAsync(string department)
        {
            return await uow.Employees.GetByDepartment(department);
        }
    }
}
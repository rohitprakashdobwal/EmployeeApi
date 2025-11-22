using EmployeeApi.Domain.Contracts;
using EmployeeApi.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Data.Repository
{
    public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
    {
        private readonly AppDbContext context;

        public EmployeeRepository(AppDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Employee>> GetByDepartment(string department)
        {
            return await context.Employees.Where(e => e.Department == department).ToListAsync();
        }
    }
}
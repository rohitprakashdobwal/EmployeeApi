using EmployeeApi.Data.Repository;
using EmployeeApi.Domain.Contracts;

namespace EmployeeApi.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext context;

        private EmployeeRepository employeeRepository;

        private ContactMessageRepository contactMessageRepository;

        public UnitOfWork(AppDbContext context)
        {
            this.context = context;
        }

        public IEmployeeRepository Employees => employeeRepository ??= new EmployeeRepository(context);

        public IContactMessageRepository ContactMessage => contactMessageRepository??= new ContactMessageRepository(context);

        public async Task<int> SaveAsync()
        {
            // update UpdatedDate for tracked entities that have the property
            var entries = context.ChangeTracker.Entries()
            .Where(e => (e.State == Microsoft.EntityFrameworkCore.EntityState.Added || e.State == Microsoft.EntityFrameworkCore.EntityState.Modified));


            foreach (var entry in entries)
            {
                var prop = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "UpdatedDate");
                if (prop != null) prop.CurrentValue = DateTime.UtcNow;


                var createdProp = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "CreatedDate");
                if (createdProp != null && entry.State == Microsoft.EntityFrameworkCore.EntityState.Added)
                    createdProp.CurrentValue = DateTime.UtcNow;
            }

            return await context.SaveChangesAsync();
        }

        public void Dispose()
        {
            context.Dispose();
        }
    }
}
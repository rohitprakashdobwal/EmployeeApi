using EmployeeApi.Domain.Contracts;
using EmployeeApi.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Data.Repository
{
    public class ContactMessageRepository : Repository<ContactMessage>, IContactMessageRepository
    {
        private readonly AppDbContext context;

        public ContactMessageRepository(AppDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<ContactMessage>> GetMessage(string email)
        {
            return await context.ContactMessage.Where(e => e.Email == email).ToListAsync();
        }

    }
}
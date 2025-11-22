using EmployeeApi.Domain.Models;

namespace EmployeeApi.Domain.Contracts
{
    public interface IContactMessageRepository : IRepository<ContactMessage>
    {
        Task<IEnumerable<ContactMessage>> GetMessage(string email);
    }
}
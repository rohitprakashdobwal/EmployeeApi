using EmployeeApi.Domain.Models;

namespace EmployeeApi.Domain.Contracts
{
    public interface IContactMessageService
    {
        Task<IEnumerable<ContactMessage>> GetAllAsync();

        Task<IEnumerable<ContactMessage>> GetAsync(string email);

        Task<ContactMessage> CreateAsync(ContactMessage emp);
      
        Task DeleteAsync(Guid id); 
    }
}
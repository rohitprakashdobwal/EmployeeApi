using EmployeeApi.Domain.Contracts;
using EmployeeApi.Domain.Models;

namespace EmployeeApi.Infrastructure.Database
{
    public class ContactMessageService : IContactMessageService
    {
        private readonly IUnitOfWork uow;

        public ContactMessageService(IUnitOfWork uow)
        {
            this.uow = uow;
        }

        public async Task<IEnumerable<ContactMessage>> GetAllAsync() => await uow.ContactMessage.GetAllAsync();

        public async Task<ContactMessage> GetByIdAsync(Guid id) => await uow.ContactMessage.GetByIdAsync(id);

        public async Task<ContactMessage> CreateAsync(ContactMessage message)
        {
            message.Id = message.Id == Guid.Empty ? Guid.NewGuid() : message.Id;
            message.CreatedDate = DateTime.UtcNow;
            message.UpdatedDate = DateTime.UtcNow;
            await uow.ContactMessage.AddAsync(message);
            await uow.SaveAsync();
            return message;
        }

        public async Task UpdateAsync(ContactMessage message)
        {
            var existing = await uow.ContactMessage.GetByIdAsync(message.Id);

            if (existing == null) throw new KeyNotFoundException("Message not found");

            // map fields (simple manual map shown)
            existing.FullName = message.FullName;
            existing.Email = message.Email;
            existing.Message = message.Message;
            existing.UpdatedDate = DateTime.UtcNow;

            uow.ContactMessage.Update(existing);
            await uow.SaveAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var existing = await uow.ContactMessage.GetByIdAsync(id);
            if (existing == null) throw new KeyNotFoundException("Message not found");
            uow.ContactMessage.Delete(existing);
            await uow.SaveAsync();
        }

        public async Task<IEnumerable<ContactMessage>> GetAsync(string email)
        {
            return await uow.ContactMessage.GetMessage(email);
        }
    }
}
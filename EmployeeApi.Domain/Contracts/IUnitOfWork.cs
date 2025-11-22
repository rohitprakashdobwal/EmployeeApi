namespace EmployeeApi.Domain.Contracts
{
    public interface IUnitOfWork : IDisposable
    {
        IEmployeeRepository Employees { get; }

        IContactMessageRepository ContactMessage { get; }  

        Task<int> SaveAsync();
    }
}

namespace EmployeeApi.Domain.Models
{
    public class ContactMessage : AddContactMessageRequest
    {
        public Guid Id { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime UpdatedDate { get; set; }
    }

    public class AddContactMessageRequest
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Message { get; set; }
    }
}
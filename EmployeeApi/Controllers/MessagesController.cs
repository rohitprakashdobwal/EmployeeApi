using EmployeeApi.Domain.Contracts;
using EmployeeApi.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly IContactMessageService _service;


        public MessagesController(IContactMessageService service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());


        [HttpGet("{email}")]
        public async Task<IActionResult> Get(string email)
        {
            var emp = await _service.GetAsync(email);
            if (emp == null) return NotFound();
            return Ok(emp);
        }


        [HttpPost]
        public async Task<IActionResult> Create(AddContactMessageRequest request)
        {
            ContactMessage newEmp = new ContactMessage
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName,
                Email = request.Email,
                Message = request.Message,

                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            var created = await _service.CreateAsync(newEmp);

            return CreatedAtAction(nameof(Get), new { email = created.Email }, created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
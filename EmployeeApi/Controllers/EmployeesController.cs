using EmployeeApi.Domain.Contracts;
using EmployeeApi.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;


        public EmployeesController(IEmployeeService service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var emp = await _service.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }


        [HttpPost]
        public async Task<IActionResult> Create(AddEmployeeRequest request)
        {
            Employee newEmp = new Employee
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                Department = request.Department,
                Salary = request.Salary,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            var created = await _service.CreateAsync(newEmp);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, Employee emp)
        {
            if (id != emp.Id) return BadRequest();
            await _service.UpdateAsync(emp);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}

using EmployeeMigrations.Data;
using EmployeeMigrations.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeMigrations.Data;   
using EmployeeMigrations.Models;  

namespace WebApiPractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

       
        [HttpGet]
        public IActionResult Get()
        {
            var employees = _context.Employees
                                    .AsNoTracking()
                                    .ToList();
            return Ok(employees);
        }

        
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var employee = _context.Employees
                                   .AsNoTracking()
                                   .FirstOrDefault(e => e.Id == id);

            if (employee == null)
                return NotFound(new { message = $"Employee with ID {id} not found." });

            return Ok(employee);
        }

        
        [HttpPost]
        public IActionResult Post([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            _context.Employees.Add(employee);
            _context.SaveChanges();

           
            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }

       
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Employee employee)
        {
            if (employee.Id != 0 && employee.Id != id)
                return BadRequest(new { message = "Id in URL and payload do not match." });

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var existing = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (existing == null)
                return NotFound(new { message = $"Employee with ID {id} not found." });

           
            existing.Name = employee.Name;
            existing.Department = employee.Department;
            existing.DateOfBirth = employee.DateOfBirth;
            existing.DateOfJoining = employee.DateOfJoining;

            _context.SaveChanges();

           
            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (existing == null)
                return NotFound(new { message = $"Employee with ID {id} not found." });

            _context.Employees.Remove(existing);
            _context.SaveChanges();

            return NoContent();
        }
    }
}

using EmployeeMongo.Interfaces;
using EmployeeMongo.Models;
using EmployeeMongo.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DemoMongo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly ISqlService _sqlService;
        private readonly IMongoService _mongoService;

        public EmployeeController(ISqlService sqlService, IMongoService mongoService)
        {
            _sqlService = sqlService;
            _mongoService = mongoService;
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] Employee employee)
        {
            // 1. Add employee to SQL
            var sqlSuccess = await _sqlService.AddEmployeeAsync(employee);
            if (!sqlSuccess)
            {
                return StatusCode(500, "SQL insert failed");
            }

            try
            {
                // 2. Fetch project and insert into MongoDB
                await InsertOrReplaceMongoData(employee.Id, employee);
                return Ok(true);
            }
            catch (Exception)
            {
              
                await _sqlService.DeleteEmployeeAsync(employee.Id);
                return StatusCode(500, "MongoDB insert failed, SQL transaction rolled back.");
            }
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Employee employee)
        {
            if (id != employee.Id)
            {
                return BadRequest("ID mismatch");
            }

            // 1. Update employee in SQL
            var updated = await _sqlService.UpdateEmployeeAsync(employee);
            if (!updated)
            {
                return StatusCode(500, "SQL update failed");
            }

            // 2. Update employee in MongoDB
            await InsertOrReplaceMongoData(id, employee);
            return Ok(true);
        }

        [HttpPut("replace/{id}")]
        public async Task<IActionResult> Replace(int id, [FromBody] Employee employee)
        {
            if (id != employee.Id)
            {
                return BadRequest("ID mismatch");
            }

            // 1. Replace/Upsert employee in SQL
            var replaced = await _sqlService.ReplaceEmployeeAsync(employee);
            if (!replaced)
            {
                return StatusCode(500, "SQL replace failed");
            }

            // 2. Replace/Upsert employee in MongoDB
            await InsertOrReplaceMongoData(id, employee);
            return Ok(true);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // 1. Delete from SQL
            var deleted = await _sqlService.DeleteEmployeeAsync(id);
            if (!deleted)
            {
                return StatusCode(500, "SQL delete failed");
            }

            // 2. Delete from MongoDB
            var mongoDeleted = await _mongoService.DeleteByEmployeeIdAsync(id);
            return Ok(mongoDeleted);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var data = await _mongoService.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _mongoService.GetByEmployeeIdAsync(id);
            if (data == null)
            {
                return NotFound();
            }

            return Ok(data);
        }

        // Helper method to consolidate MongoDB logic
        private async Task InsertOrReplaceMongoData(int id, Employee employee)
        {
            var project = await _sqlService.GetProjectByEmployeeIdAsync(id);
            if (project == null)
            {
                throw new InvalidOperationException("No project found for employee");
            }

            var combined = new EmployeeProject
            {
                EmployeeId = employee.Id,
                Name = employee.Name,
                Department = employee.Department,
                Salary = employee.Salary,
                Projectmdo = project
            };

            await _mongoService.ReplaceByEmployeeIdAsync(id, combined);
        }
    }
}
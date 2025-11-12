using CompanyApi.Data;
using CompanyApi.Models;
using CompanyApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

using System.Linq;
using System.Threading.Tasks;

namespace CompanyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _empRepo;
        private readonly ApplicationDbContext _db;

        public EmployeesController(IEmployeeRepository empRepo, ApplicationDbContext db)
        {
            _empRepo = empRepo;
            _db = db;
        }

        // GET: api/employees
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var list = await _empRepo.GetAllAsync();
            return Ok(list);
        }

        // GET: api/employees/{id}
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var emp = await _empRepo.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        // GET: api/employees/department/{deptId}
        [HttpGet("department/{deptId}")]
        [Authorize]
        public async Task<IActionResult> GetByDepartment(int deptId)
        {
            var list = await _empRepo.GetByDepartmentAsync(deptId);
            return Ok(list);
        }

        // POST: api/employees
        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Create([FromBody] EmployeeCreateDto dto)
        {
            if (dto == null) return BadRequest();

            var emp = new Employee
            {
                Name = dto.Name,
                DateOfJoin = dto.DateOfJoin,
                Salary = dto.Salary,
                YearsOfExperience = dto.YearsOfExperience,
                DepartmentId = dto.DepartmentId,
                CreatedAt = DateTime.UtcNow,
                LastUpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            var created = await _empRepo.CreateAsync(emp);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/employees/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeUpdateDto dto)
        {
            var existing = await _empRepo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            existing.Name = dto.Name ?? existing.Name;
            existing.DateOfJoin = dto.DateOfJoin ?? existing.DateOfJoin;
            existing.Salary = dto.Salary ?? existing.Salary;
            existing.YearsOfExperience = dto.YearsOfExperience ?? existing.YearsOfExperience;
            existing.DepartmentId = dto.DepartmentId ?? existing.DepartmentId;
            existing.LastUpdatedAt = DateTime.UtcNow;

            await _empRepo.UpdateAsync(existing);
            return NoContent();
        }

        // DELETE: api/employees/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _empRepo.SoftDeleteAsync(id);
            return NoContent();
        }

        // GET: api/employees/count
        [HttpGet("count")]
        [Authorize]
        public async Task<IActionResult> GetTotalCount()
        {
            var total = await _empRepo.GetTotalCountAsync();
            return Ok(new { TotalEmployees = total });
        }


    }

    public record EmployeeCreateDto(
        string Name,
        DateTime DateOfJoin,
        decimal Salary,
        int YearsOfExperience,
        int DepartmentId
    );

    public record EmployeeUpdateDto(
        string Name,
        DateTime? DateOfJoin,
        decimal? Salary,
        int? YearsOfExperience,
        int? DepartmentId
    );
}

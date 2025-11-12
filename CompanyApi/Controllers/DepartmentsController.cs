using CompanyApi.Data;
using CompanyApi.Models;
using CompanyApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CompanyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentRepository _deptRepo;
        private readonly ApplicationDbContext _db;

        public DepartmentsController(IDepartmentRepository deptRepo, ApplicationDbContext db)
        {
            _deptRepo = deptRepo;
            _db = db;
        }

        // GET: api/departments
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var depts = await _deptRepo.GetAllAsync();
            return Ok(depts);
        }

        // GET: api/departments/{id}
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> Get(int id)
        {
            var dept = await _deptRepo.GetByIdAsync(id);
            if (dept == null) return NotFound();
            return Ok(dept);
        }

        // POST: api/departments
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] DepartmentCreateDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Department name is required.");

            var dept = new Department
            {
                Name = dto.Name,
                CreatedAt = System.DateTime.UtcNow,
                LastUpdatedAt = System.DateTime.UtcNow
            };

            var created = await _deptRepo.CreateAsync(dept);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // PUT: api/departments/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] DepartmentUpdateDto dto)
        {
            var existing = await _deptRepo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Name = dto.Name ?? existing.Name;
            existing.LastUpdatedAt = System.DateTime.UtcNow;
            await _deptRepo.UpdateAsync(existing);
            return NoContent();
        }

        // DELETE: api/departments/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {

            await _deptRepo.SoftDeleteAsync(id);
            return NoContent();
        }

    }


    public record DepartmentCreateDto(string Name);
    public record DepartmentUpdateDto(string Name);
}

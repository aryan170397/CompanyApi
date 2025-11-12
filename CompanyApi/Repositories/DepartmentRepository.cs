using CompanyApi.Data;
using CompanyApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CompanyApi.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _db;
        public DepartmentRepository(ApplicationDbContext db) => _db = db;

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            try
            {
                return await _db.Departments.Include(d => d.Employees.Where(e => !e.IsDeleted)).ToListAsync();
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error in DepartmentRepository.GetAllAsync: {ex}");
                throw;
            }
        }

        public async Task<Department> GetByIdAsync(int id)
        {
            try
            {
                return await _db.Departments.Include(d => d.Employees.Where(e => !e.IsDeleted)).FirstOrDefaultAsync(d => d.Id == id);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error in DepartmentRepository.GetByIdAsync (id={id}): {ex}");
                throw;
            }
        }

        public async Task<Department> CreateAsync(Department dept)
        {
            try
            {
                dept.CreatedAt = dept.LastUpdatedAt = System.DateTime.UtcNow;
                _db.Departments.Add(dept);
                await _db.SaveChangesAsync();
                return dept;
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error in DepartmentRepository.CreateAsync: {ex}");
                throw;
            }
        }

        public async Task UpdateAsync(Department dept)
        {
            try
            {
                dept.LastUpdatedAt = System.DateTime.UtcNow;
                _db.Departments.Update(dept);
                await _db.SaveChangesAsync();
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error in DepartmentRepository.UpdateAsync (id={dept?.Id}): {ex}");
                throw;
            }
        }

        public async Task SoftDeleteAsync(int id)
        {
            try
            {
                var dept = await _db.Departments.FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);
                if (dept == null) return;

                dept.IsDeleted = true;
                dept.LastUpdatedAt = System.DateTime.UtcNow;

                _db.Departments.Update(dept);
                await _db.SaveChangesAsync();
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error in DepartmentRepository.SoftDeleteAsync (id={id}): {ex}");
                throw;
            }
        }
    }
}

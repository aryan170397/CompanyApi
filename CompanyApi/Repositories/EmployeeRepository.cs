using CompanyApi.Data;
using CompanyApi.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CompanyApi.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _db;

        public EmployeeRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            try
            {
                return await _db.Employees
                                .Where(e => !e.IsDeleted)
                                .Include(e => e.Department)
                                .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error in EmployeeRepository.GetAllAsync: {ex}");
                throw;
            }
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            try
            {
                return await _db.Employees
                                .Include(e => e.Department)
                                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error in EmployeeRepository.GetByIdAsync (id={id}): {ex}");
                throw;
            }
        }

        public async Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId)
        {
            try
            {
                return await _db.Employees
                                .Where(e => !e.IsDeleted && e.DepartmentId == departmentId)
                                .Include(e => e.Department)
                                .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error in EmployeeRepository.GetByDepartmentAsync (departmentId={departmentId}): {ex}");
                throw;
            }
        }

        public async Task<Employee> CreateAsync(Employee employee)
        {
            try
            {
                employee.CreatedAt = DateTime.UtcNow;
                employee.LastUpdatedAt = DateTime.UtcNow;
                employee.IsDeleted = false;

                _db.Employees.Add(employee);
                await _db.SaveChangesAsync();
                return employee;
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error in EmployeeRepository.CreateAsync: {ex}");
                throw;
            }
        }

        public async Task UpdateAsync(Employee employee)
        {
            try
            {
                var existing = await _db.Employees
                                        .FirstOrDefaultAsync(e => e.Id == employee.Id && !e.IsDeleted);
                if (existing == null)
                    throw new InvalidOperationException($"Employee with id {employee.Id} not found.");

                existing.Name = employee.Name;
                existing.DateOfJoin = employee.DateOfJoin;
                existing.Salary = employee.Salary;
                existing.YearsOfExperience = employee.YearsOfExperience;
                existing.DepartmentId = employee.DepartmentId;
                existing.LastUpdatedAt = DateTime.UtcNow;

                _db.Employees.Update(existing);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error in EmployeeRepository.UpdateAsync (id={employee?.Id}): {ex}");
                throw;
            }
        }

        public async Task SoftDeleteAsync(int id)
        {
            try
            {
                var employee = await _db.Employees.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
                if (employee == null)
                    return;

                employee.IsDeleted = true;
                employee.LastUpdatedAt = DateTime.UtcNow;

                _db.Employees.Update(employee);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error in EmployeeRepository.SoftDeleteAsync (id={id}): {ex}");
                throw;
            }
        }

        public async Task<int> GetTotalCountAsync()
        {
            try
            {
                return await _db.Employees.CountAsync(e => !e.IsDeleted);
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error in EmployeeRepository.GetTotalCountAsync: {ex}");
                throw;
            }
        }
    }
}

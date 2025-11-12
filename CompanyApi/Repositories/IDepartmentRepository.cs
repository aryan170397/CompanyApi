using CompanyApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CompanyApi.Repositories
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllAsync();
        Task<Department> GetByIdAsync(int id);
        Task<Department> CreateAsync(Department dept);
        Task UpdateAsync(Department dept);     
        Task SoftDeleteAsync(int id);
    }
}

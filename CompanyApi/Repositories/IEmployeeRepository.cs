using CompanyApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CompanyApi.Repositories
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee> GetByIdAsync(int id);
        Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId);
        Task<Employee> CreateAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task SoftDeleteAsync(int id);
        Task<int> GetTotalCountAsync();
       
    }
}

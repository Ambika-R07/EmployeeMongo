using EmployeeMongo.Models;

namespace EmployeeMongo.Interfaces
{
    public interface ISqlService
    {
        Task<bool> AddEmployeeAsync(Employee employee);
        Task<bool> UpdateEmployeeAsync(Employee employee);
        Task<bool> ReplaceEmployeeAsync(Employee employee);
        Task<bool> DeleteEmployeeAsync(int id);
        Task<Projectmdo?> GetProjectByEmployeeIdAsync(int employeeId);
    }
}

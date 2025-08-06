using EmployeeMongo.Models;

namespace EmployeeMongo.Services.Interfaces
{
    public interface IMongoService
    {
        Task InsertAsync(EmployeeProject data);
        Task<bool> ReplaceByEmployeeIdAsync(int employeeId, EmployeeProject updated);
        Task<bool> DeleteByEmployeeIdAsync(int employeeId);
        Task<List<EmployeeProject>> GetAllAsync();
        Task<EmployeeProject?> GetByEmployeeIdAsync(int employeeId);
    }
}

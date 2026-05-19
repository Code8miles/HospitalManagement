using HospitalManagement.DTOs;

namespace HospitalManagement.Service {
    public interface IEmployeeService {
        Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync();
        Task<EmployeeDto?> GetEmployeeByIdAsync(int id);
        Task AddEmployeeAsync(EmployeeDto employeeDto);
        Task UpdateEmployeeAsync(EmployeeDto employeeDto);
        Task<Dictionary<string, int>> GetDepartmentStatsAsync();
        Task DeleteEmployeeAsync(int id);

        
        Task<int> GetTotalCountAsync();
        }
    }
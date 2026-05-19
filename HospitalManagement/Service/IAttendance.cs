// Service/IAttendanceService.cs
using HospitalManagement.DTOs;

namespace HospitalManagement.Service {
    public interface IAttendanceService {
        Task<IEnumerable<AttendanceDto>> GetAllAttendancesAsync();
        Task<AttendanceDto?> GetAttendanceByIdAsync(int id);
        Task AddAttendanceAsync(AttendanceDto dto);
        Task UpdateAttendanceAsync(AttendanceDto dto);
        Task DeleteAttendanceAsync(int id);
        }
    }
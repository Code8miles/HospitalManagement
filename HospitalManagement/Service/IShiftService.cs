using HospitalManagement.DTOs;

namespace HospitalManagement.Service {
    public interface IShiftService {

        Task<IEnumerable<ShiftDto>> GetShiftsAsync();
        Task<ShiftDto> GetShiftByIdAsync(int id);
        Task AddShiftAsync(ShiftDto shift);
        Task UpdateShiftAsync(ShiftDto shift);
        Task DeleteShiftAsync(int id);
        Task<int> GetActiveShiftCountAsync();
        }
    }

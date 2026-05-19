// Service/IFinanceService.cs
using HospitalManagement.DTOs;

namespace HospitalManagement.Service {
    public interface IFinanceService {
        Task<IEnumerable<FinanceDto>> GetAllFinancesAsync();
        Task<FinanceDto?> GetFinanceByIdAsync(int id);
        Task AddFinanceAsync(FinanceDto dto);
        Task UpdateFinanceAsync(FinanceDto dto);
        Task DeleteFinanceAsync(int id);

        
        Task<decimal> GetTotalBillAsync();
        Task<decimal> GetTotalPaidAsync();

        }
    }
// Service/IAdmissionService.cs
using HospitalManagement.DTOs;

namespace HospitalManagement.Service {
    public interface IAdmissionService {
        Task<IEnumerable<AdmissionDto>> GetAllPatientsAsync();
        Task<AdmissionDto?> GetPatientByIdAsync(int id);
        Task AdmitPatientAsync(AdmissionDto dto);
        Task UpdatePatientAsync(AdmissionDto dto);
        Task DischargePatientAsync(int id);
        Task<int> GetTotalAdmittedAsync(); 
        }
    }
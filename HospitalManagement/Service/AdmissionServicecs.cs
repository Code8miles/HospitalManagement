// Service/AdmissionService.cs
using AutoMapper;
using HospitalManagement.Data;
using HospitalManagement.DTOs;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Service {
    public class AdmissionService : IAdmissionService {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AdmissionService(AppDbContext context, IMapper mapper) {
            _context = context;
            _mapper = mapper;
            }

        public async Task<int> GetTotalAdmittedAsync() =>
    await _context.Patients.CountAsync();

        public async Task<IEnumerable<AdmissionDto>> GetAllPatientsAsync() {
            var patients = await _context.Patients
                .AsNoTracking()
                .Include(p => p.Medications)
                .ToListAsync();
            return _mapper.Map<IEnumerable<AdmissionDto>>(patients);
            }

        public async Task<AdmissionDto?> GetPatientByIdAsync(int id) {
            var patient = await _context.Patients
                .Include(p => p.Medications)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (patient == null) return null;
            return _mapper.Map<AdmissionDto>(patient);
            }

        public async Task AdmitPatientAsync(AdmissionDto dto) {
         
            foreach (var med in dto.Medications) {
                var item = await _context.StoreItems.FindAsync(med.StoreItemId);
                if (item == null)
                    throw new InvalidOperationException(
                        $"Store item '{med.ItemName}' not found.");
                if (med.Quantity > item.QuantityLeft)
                    throw new InvalidOperationException(
                        $"Not enough stock for '{item.Name}'. " +
                        $"Requested: {med.Quantity}, Available: {item.QuantityLeft}.");
                }

           
            var patient = _mapper.Map<Patient>(dto);
            patient.DateAdmitted = DateTime.Now;

            
            foreach (var med in dto.Medications) {
                var item = await _context.StoreItems.FindAsync(med.StoreItemId);

               
                item!.QuantityCollected += med.Quantity;
                item.QuantityLeft -= med.Quantity;

                patient.Medications.Add(new PatientMedication
                    {
                    StoreItemId = med.StoreItemId,
                    ItemName = item.Name,
                    Quantity = med.Quantity,
                    Description = med.Description
                    });
                }

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();
            }

        public async Task UpdatePatientAsync(AdmissionDto dto) {
            var patient = await _context.Patients
                .Include(p => p.Medications)
                .FirstOrDefaultAsync(p => p.Id == dto.Id);

            if (patient == null)
                throw new InvalidOperationException("Patient record not found.");

        
            foreach (var old in patient.Medications) {
                var item = await _context.StoreItems.FindAsync(old.StoreItemId);
                if (item != null) {
                    item.QuantityCollected -= old.Quantity;
                    item.QuantityLeft += old.Quantity;
                    }
                }

           
            _context.PatientMedications.RemoveRange(patient.Medications);

            
            patient.FullName = dto.FullName;
            patient.Age = dto.Age;
            patient.Phone = dto.Phone;
            patient.Address = dto.Address;
            patient.Complaint = dto.Complaint;
            patient.Observation = dto.Observation;

            // ✅ Add new medications and deduct from store
            foreach (var med in dto.Medications) {
                var item = await _context.StoreItems.FindAsync(med.StoreItemId);
                if (item == null)
                    throw new InvalidOperationException(
                        $"Store item '{med.ItemName}' not found.");
                if (med.Quantity > item.QuantityLeft)
                    throw new InvalidOperationException(
                        $"Not enough stock for '{item.Name}'. " +
                        $"Available: {item.QuantityLeft}.");

                item.QuantityCollected += med.Quantity;
                item.QuantityLeft -= med.Quantity;

                patient.Medications.Add(new PatientMedication
                    {
                    StoreItemId = med.StoreItemId,
                    ItemName = item.Name,
                    Quantity = med.Quantity,
                    Description = med.Description
                    });
                }

            await _context.SaveChangesAsync();
            }

        public async Task DischargePatientAsync(int id) {
            var patient = await _context.Patients
                .Include(p => p.Medications)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
                throw new InvalidOperationException("Patient not found.");

            // ✅ Restore stock on discharge
            foreach (var med in patient.Medications) {
                var item = await _context.StoreItems.FindAsync(med.StoreItemId);
                if (item != null) {
                    item.QuantityCollected -= med.Quantity;
                    item.QuantityLeft += med.Quantity;
                    }
                }

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            }
        }
    }
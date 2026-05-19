
using AutoMapper;
using HospitalManagement.DTOs;
using HospitalManagement.Models;

namespace HospitalManagement.Mappings {
    public class MappingProfile : Profile {
        public MappingProfile() {
           
            CreateMap<Employee, EmployeeDto>();
            CreateMap<EmployeeDto, Employee>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            
            CreateMap<StoreItem, StoreItemDto>();
            CreateMap<StoreItemDto, StoreItem>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.QuantityCollected, opt => opt.Ignore())
                .ForMember(dest => dest.QuantityLeft, opt => opt.Ignore())
                .ForMember(dest => dest.Collections, opt => opt.Ignore());

           
            CreateMap<StoreCollection, StoreCollectionDto>();
            CreateMap<StoreCollectionDto, StoreCollection>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.StoreItem, opt => opt.Ignore());

            
            CreateMap<Finance, FinanceDto>();
            CreateMap<FinanceDto, Finance>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Balance, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore());

            
            CreateMap<Attendance, AttendanceDto>();
            CreateMap<AttendanceDto, Attendance>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.TotalHours, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore());

           
            CreateMap<Shift, ShiftDto>();
            CreateMap<ShiftDto, Shift>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            
            CreateMap<Patient, AdmissionDto>()
                .ForMember(dest => dest.Medications,
                    opt => opt.MapFrom(src => src.Medications));

            CreateMap<AdmissionDto, Patient>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Medications, opt => opt.Ignore());

            CreateMap<PatientMedication, MedicationItemDto>();
            CreateMap<MedicationItemDto, PatientMedication>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PatientId, opt => opt.Ignore())
                .ForMember(dest => dest.Patient, opt => opt.Ignore())
                .ForMember(dest => dest.StoreItem, opt => opt.Ignore());
            }
        }
    }
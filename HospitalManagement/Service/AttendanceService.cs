// Service/AttendanceService.cs
using AutoMapper;
using HospitalManagement.Data;
using HospitalManagement.DTOs;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Service {
    public class AttendanceService : IAttendanceService {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AttendanceService(AppDbContext context, IMapper mapper) {
            _context = context;
            _mapper = mapper;
            }

        public async Task<IEnumerable<AttendanceDto>> GetAllAttendancesAsync() {
            var attendances = await _context.Attendances.AsNoTracking().ToListAsync();
            return _mapper.Map<IEnumerable<AttendanceDto>>(attendances);
            }

        public async Task<AttendanceDto?> GetAttendanceByIdAsync(int id) {
            var attendance = await _context.Attendances.FindAsync(id); 
            if (attendance == null) return null;
            return _mapper.Map<AttendanceDto>(attendance);
            }

        public async Task AddAttendanceAsync(AttendanceDto dto) {
            var attendance = _mapper.Map<Attendance>(dto); 
            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();
            }

        public async Task UpdateAttendanceAsync(AttendanceDto dto) {
            var attendance = await _context.Attendances.FindAsync(dto.Id); 
            if (attendance == null)
                throw new InvalidOperationException("Attendance record not found.");

            _mapper.Map(dto, attendance);
            await _context.SaveChangesAsync();
            }

        public async Task DeleteAttendanceAsync(int id) {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance == null)
                throw new InvalidOperationException("Attendance record not found.");

            _context.Attendances.Remove(attendance); 
            await _context.SaveChangesAsync();
            }
        }
    }
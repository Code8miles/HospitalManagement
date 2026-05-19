using AutoMapper;
using HospitalManagement.Data;
using HospitalManagement.DTOs;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Service {
    public class ShiftService : IShiftService {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ShiftService(AppDbContext context, IMapper mapper) {
            _context = context;
            _mapper = mapper;
            }

        public async Task<int> GetActiveShiftCountAsync() =>
    await _context.Shifts.CountAsync();
        public async Task AddShiftAsync(ShiftDto dto) {
          
            var shift = _mapper.Map<Shift>(dto);

            _context.Shifts.Add(shift);
            await _context.SaveChangesAsync();
            }

        public async Task DeleteShiftAsync(int id) {
            var shift = await _context.Shifts.FindAsync(id);
            if (shift == null)
                throw new InvalidOperationException("No record found");

            _context.Shifts.Remove(shift);
          
            await _context.SaveChangesAsync();
            }

        public async Task<ShiftDto> GetShiftByIdAsync(int id) {
            
            var shift = await _context.Shifts.FindAsync(id);
            if (shift == null)
                throw new InvalidDataException("No record found");

            return _mapper.Map<ShiftDto>(shift);
            }

        public async Task<IEnumerable<ShiftDto>> GetShiftsAsync() {
            var shifts = await _context.Shifts.AsNoTracking().ToListAsync();
            return _mapper.Map<IEnumerable<ShiftDto>>(shifts);
            }

        public async Task UpdateShiftAsync(ShiftDto dto) {
            var shift = await _context.Shifts.FindAsync(dto.Id);
            if (shift == null)
                throw new InvalidOperationException("No record found");

            
            _mapper.Map(dto, shift);
            await _context.SaveChangesAsync();
            }
        }
    }
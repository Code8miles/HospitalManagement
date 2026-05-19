// Service/FinanceService.cs
using AutoMapper;
using HospitalManagement.Data;
using HospitalManagement.DTOs;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Service {
    public class FinanceService : IFinanceService {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public FinanceService(AppDbContext context, IMapper mapper) {
            _context = context;
            _mapper = mapper;
            }



        public async Task<decimal> GetTotalBillAsync() =>
    await _context.Finances.SumAsync(f => (decimal)f.TotalBill);

        public async Task<decimal> GetTotalPaidAsync() =>
            await _context.Finances.SumAsync(f => (decimal)f.AmountPaid);
        public async Task<IEnumerable<FinanceDto>> GetAllFinancesAsync() {
            var finances = await _context.Finances.AsNoTracking().ToListAsync();
            return _mapper.Map<IEnumerable<FinanceDto>>(finances);
            }

        public async Task<FinanceDto?> GetFinanceByIdAsync(int id) {
            var finance = await _context.Finances.FindAsync(id);
            if (finance == null) return null;
            return _mapper.Map<FinanceDto>(finance);
            }

        public async Task AddFinanceAsync(FinanceDto dto) {
            if (await _context.Finances.AnyAsync(i => i.Name == dto.Name))
                throw new InvalidOperationException("A record with this name already exists.");

            var finance = _mapper.Map<Finance>(dto);
            _context.Finances.Add(finance);
            await _context.SaveChangesAsync();
            }

        public async Task UpdateFinanceAsync(FinanceDto dto) {
            // ✅ Allow same name only if it belongs to the same record
            if (await _context.Finances.AnyAsync(i => i.Name == dto.Name && i.Id != dto.Id))
                throw new InvalidOperationException("A record with this name already exists.");

            var finance = await _context.Finances.FindAsync(dto.Id);
            if (finance == null)
                throw new InvalidOperationException("No record found.");

            _mapper.Map(dto, finance);
            await _context.SaveChangesAsync();
            }

        public async Task DeleteFinanceAsync(int id) {
            var finance = await _context.Finances.FindAsync(id);
            if (finance == null)
                throw new InvalidOperationException("No record found.");

            _context.Finances.Remove(finance);
            await _context.SaveChangesAsync();
            }
        }
    }
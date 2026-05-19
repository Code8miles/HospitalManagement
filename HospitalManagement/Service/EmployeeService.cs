// EmployeeService.cs
using AutoMapper;
using HospitalManagement.Data;
using HospitalManagement.DTOs;
using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Service {
    public class EmployeeService : IEmployeeService {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public EmployeeService(AppDbContext context, IMapper mapper) {
            _context = context;
            _mapper = mapper;
            }

        public async Task<int> GetTotalCountAsync() =>
    await _context.Employees.CountAsync();

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync() {
            var employees = await _context.Employees.ToListAsync();
            return _mapper.Map<List<EmployeeDto>>(employees);
            
            }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id) {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return null;
            return _mapper.Map<EmployeeDto>(employee);
            }

        public async Task AddEmployeeAsync(EmployeeDto employeeDto) {
            if (await _context.Employees.AnyAsync(e => e.Email == employeeDto.Email))
                throw new InvalidOperationException("Email already exists.");

            var employee = _mapper.Map<Employee>(employeeDto);
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            }

        public async Task UpdateEmployeeAsync(EmployeeDto employeeDto) {
            if (await _context.Employees.AnyAsync(e =>
                e.Email == employeeDto.Email && e.Id != employeeDto.Id))
                throw new InvalidOperationException("Email already exists.");

            var employee = await _context.Employees.FindAsync(employeeDto.Id);
            if (employee == null)
                throw new InvalidOperationException("Employee not found.");

            _mapper.Map(employeeDto, employee);
            await _context.SaveChangesAsync();
            }

        public async Task<Dictionary<string, int>> GetDepartmentStatsAsync() {
            var employees = await GetAllEmployeesAsync();
            return employees
                .Where(e => !string.IsNullOrWhiteSpace(e.Department))
                .GroupBy(e => e.Department!.ToUpper())
                .ToDictionary(g => g.Key, g => g.Count());
            }

        public async Task DeleteEmployeeAsync(int id) {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                throw new InvalidOperationException("Employee not found.");

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            }
        }
    }
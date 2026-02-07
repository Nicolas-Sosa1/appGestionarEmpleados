using appGestionarEmpleados.Domain.Entities;
using appGestionarEmpleados.Domain.Interfaces;
using appGestionarEmpleados.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace appGestionarEmpleados.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }
    }
}

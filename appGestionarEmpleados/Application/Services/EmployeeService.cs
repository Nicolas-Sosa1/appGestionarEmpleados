using appGestionarEmpleados.Application.DTOs;
using appGestionarEmpleados.Domain.Interfaces;

namespace appGestionarEmpleados.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task CreateAsync(CreateEmployeeDto dto)
        {
            var employee = new Domain.Entities.Employee(
                dto.Name,
                dto.Email,
                dto.HireDate
            );

            await _employeeRepository.AddAsync(employee);
        }

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            var employees = await _employeeRepository.GetAllAsync();

            return employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                HireDate = e.HireDate
            }).ToList();
        }
    }
}

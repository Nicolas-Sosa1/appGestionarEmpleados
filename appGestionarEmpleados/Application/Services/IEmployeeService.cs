using appGestionarEmpleados.Application.DTOs;
using System.Threading.Tasks;

namespace appGestionarEmpleados.Application.Services
{
    public interface IEmployeeService
    {
        Task CreateAsync(CreateEmployeeDto dto);
        Task<List<EmployeeDto>> GetAllAsync();
    }
}

using appGestionarEmpleados.Domain.Entities;

namespace appGestionarEmpleados.Domain.Interfaces
{
    public interface IEmployeeRepository
    {
        Task AddAsync(Employee employee);
        Task<List<Employee>> GetAllAsync();
    }
}

using Microsoft.EntityFrameworkCore;
using appGestionarEmpleados.Domain.Entities;

namespace appGestionarEmpleados.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}


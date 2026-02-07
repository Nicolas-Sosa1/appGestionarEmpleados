using System.ComponentModel.DataAnnotations;

namespace appGestionarEmpleados.Application.DTOs
{
    public class CreateEmployeeDto
    {
        [Required]
        public string Name { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public DateTime HireDate { get; set; }
    }
}

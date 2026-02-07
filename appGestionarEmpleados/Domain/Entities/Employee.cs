namespace appGestionarEmpleados.Domain.Entities
{
    public class Employee
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public DateTime HireDate { get; private set; }

        protected Employee() { }

        public Employee(string name, string email, DateTime hireDate)
        {
            Name = name;
            Email = email;
            HireDate = hireDate;
        }
    }
}

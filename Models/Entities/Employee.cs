namespace Act4SimpleCrudApp.Models.Entities
{
    public class Employee
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string EmployeeNumber { get; set; }
        public bool IsActive { get; set; }
    }
}
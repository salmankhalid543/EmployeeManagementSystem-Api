using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Models
{
    public class AddEmployeeDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public string? Phone { get; set; }
        [Precision(18, 2)]
        public decimal Salary { get; set; }

    }
}

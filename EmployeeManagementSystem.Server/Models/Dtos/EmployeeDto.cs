namespace EmployeeManagementSystem.Server.Models.Dtos
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Designation { get; set; } 
        public DateTime JoiningDate { get; set; }
        public bool IsActive { get; set; }
        public decimal Salary { get; set; }

        public string? ImageUrl { get; set; }
        public IFormFile? image { get; set; }

        public string SkillsJson { get; set; } = null!;
    }
    public class SkillDto
    {
        public string SkillName { get; set; } = null!;
        public decimal YearsOfExperience { get; set; }
        public string Level { get; set; } = null!;
    }

}

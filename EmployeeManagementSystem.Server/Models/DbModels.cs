using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EmployeeManagementSystem.Server.Models
{
    public class Skill
    {
        public int Id { get; set; }
        public string SkillName { get; set; } 
        public decimal YearsOfExperience { get; set; }
        public string Level { get; set; } = null!;

        public int EmployeeId { get; set; }
    }
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string Designation { get; set; }
        public DateTime JoiningDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; }
        public decimal Salary { get; set; }
        public string? ImageUrl { get; set; }

        public List<Skill> Skills { get; set; } = new List<Skill>();
    }
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Skill> Skills { get; set; }
    }

}

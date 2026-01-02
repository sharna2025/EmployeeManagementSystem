using EmployeeManagementSystem.Server.Models;
using EmployeeManagementSystem.Server.Models.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace EmployeeManagementSystem.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public EmployeesController(AppDbContext db, IWebHostEnvironment webHostEnvironment)
        {
            _db = db;
            _webHostEnvironment = webHostEnvironment;
        }

        // -------------------- GET ALL --------------------
        //[HttpGet]
        //public async Task<ActionResult<List<Employee>>> Get()
        //{
        //    return await _db.Employees
        //                    .Include(e => e.Skills)
        //                    .ToListAsync();
        //}

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            // Include(e => e.Skills) na dile list-e skills dekhabe na
            return await _db.Employees.Include(e => e.Skills).ToListAsync();
        }

        // -------------------- GET BY ID --------------------
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> Get(int id)
        {
            var employee = await _db.Employees
                                    .Include(e => e.Skills)
                                    .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
                return NotFound();

            return employee;
        }

        // -------------------- POST --------------------
        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Post([FromForm] EmployeeDto employee)
        {
            // ---------- Image Upload ----------
            if (employee.image != null)
            {
                try
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueFileName = Guid.NewGuid() + "_" + Path.GetFileName(employee.image.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await employee.image.CopyToAsync(stream);
                    }

                    employee.ImageUrl = $"/uploads/{uniqueFileName}";
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = "Error uploading image", error = ex.Message });
                }
            }

            // ---------- Deserialize Skills ----------
            List<SkillDto> skillsDto = new();
            if (!string.IsNullOrWhiteSpace(employee.SkillsJson))
            {
                skillsDto = JsonConvert.DeserializeObject<List<SkillDto>>(employee.SkillsJson);
            }

            // ---------- Employee Master ----------
            var addEmp = new Employee
            {
                Name = employee.Name,
                Designation = employee.Designation,
                JoiningDate = employee.JoiningDate,
                IsActive = employee.IsActive,
                Salary = employee.Salary,
                ImageUrl = employee.ImageUrl
            };

            _db.Employees.Add(addEmp);
            await _db.SaveChangesAsync();

            // ---------- Employee Details ----------
            addEmp.Skills = skillsDto.Select(s => new Skill
            {
                SkillName = s.SkillName,
                Level = s.Level,
                YearsOfExperience = s.YearsOfExperience,
                EmployeeId = addEmp.Id
            }).ToList();

            await _db.SaveChangesAsync();

            return Ok(addEmp);
        }
        
        [HttpPut("{id}")]
        public async Task<ActionResult<Employee>> Put(int id, [FromForm] EmployeeDto employeeDto)
        {
            var existingEmployee = await _db.Employees
                                            .Include(e => e.Skills)
                                            .FirstOrDefaultAsync(e => e.Id == id);

            if (existingEmployee == null)
                return NotFound("Employee not found");

            // ---------- Update Master ----------
            existingEmployee.Name = employeeDto.Name;
            existingEmployee.Designation = employeeDto.Designation;
            existingEmployee.JoiningDate = employeeDto.JoiningDate;
            existingEmployee.IsActive = employeeDto.IsActive;
            existingEmployee.Salary = employeeDto.Salary;

            // ---------- Image Upload ----------
            if (employeeDto.image != null)
            {
                try
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid() + "_" + Path.GetFileName(employeeDto.image.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await employeeDto.image.CopyToAsync(fileStream);
                    }

                    existingEmployee.ImageUrl = "/uploads/" + uniqueFileName;
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = "Error uploading image", error = ex.Message });
                }
            }

            // ---------- Deserialize SkillsJson ----------
            List<Skill> incomingSkills = new();
            if (!string.IsNullOrWhiteSpace(employeeDto.SkillsJson))
            {
                try
                {
                    var skillDtos = JsonConvert.DeserializeObject<List<SkillDto>>(employeeDto.SkillsJson);
                    if (skillDtos != null)
                    {
                        incomingSkills = skillDtos.Select(s => new Skill
                        {
                            SkillName = s.SkillName,
                            Level = s.Level,
                            YearsOfExperience = s.YearsOfExperience,
                            EmployeeId = existingEmployee.Id
                        }).ToList();
                    }
                }
                catch
                {
                    return BadRequest("Invalid SkillsJson format.");
                }
            }

            // ---------- Remove skills not in incomingSkills ----------
            var incomingSkillNames = incomingSkills.Select(s => s.SkillName).ToList();
            var skillsToRemove = existingEmployee.Skills
                                                 .Where(s => !incomingSkillNames.Contains(s.SkillName))
                                                 .ToList();
            _db.Skills.RemoveRange(skillsToRemove);

            // ---------- Add or Update incoming skills ----------
            foreach (var skill in incomingSkills)
            {
                var existingSkill = existingEmployee.Skills
                                                    .FirstOrDefault(s => s.SkillName == skill.SkillName);
                if (existingSkill != null)
                {
                    // Update existing
                    existingSkill.Level = skill.Level;
                    existingSkill.YearsOfExperience = skill.YearsOfExperience;
                }
                else
                {
                    // Add new
                    _db.Skills.Add(skill);
                }
            }

            await _db.SaveChangesAsync();
            return Ok(existingEmployee);
        }



        // -------------------- DELETE --------------------
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var employee = await _db.Employees
                                    .Include(e => e.Skills)
                                    .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
                return NotFound();

            _db.Skills.RemoveRange(employee.Skills);
            _db.Employees.Remove(employee);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }

}

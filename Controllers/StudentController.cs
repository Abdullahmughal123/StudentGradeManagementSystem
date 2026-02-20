using Microsoft.AspNetCore.Mvc;
using StudentGradeManagementApi.DTOs;
using StudentGradeManagementApi.Services;

namespace StudentGradeManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllStudents());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetStudentById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentDto dto)
        {
            return Ok(await _service.CreateStudent(dto));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateStudentDto dto)
        {
            return Ok(await _service.UpdateStudent(id, dto));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteStudent(id);
            return Ok("Student deleted successfully.");
        }
    }
}
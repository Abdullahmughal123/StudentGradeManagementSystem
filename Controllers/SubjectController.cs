using Microsoft.AspNetCore.Mvc;
using StudentGradeManagementApi.DTOs;
using StudentGradeManagementApi.Services;

namespace StudentGradeManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectService _service;

        public SubjectsController(ISubjectService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllSubjects());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetSubjectById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSubjectDto dto)
        {
            return Ok(await _service.CreateSubject(dto));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateSubjectDto dto)
        {
            return Ok(await _service.UpdateSubject(id, dto));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteSubject(id);
            return Ok("Subject deleted successfully.");
        }
    }
}
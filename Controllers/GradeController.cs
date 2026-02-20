using Microsoft.AspNetCore.Mvc;
using StudentGradeManagementApi.DTOs;
using StudentGradeManagementApi.Services;

namespace StudentGradeManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradesController : ControllerBase
    {
        private readonly IGradeService _service;

        public GradesController(IGradeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllGrades());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _service.GetGradeById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateGradeDto dto)
        {
            return Ok(await _service.CreateGrade(dto));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateGradeDto dto)
        {
            return Ok(await _service.UpdateGrade(id, dto));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteGrade(id);
            return Ok("Grade deleted successfully.");
        }
    }
}
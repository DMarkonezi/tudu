namespace api.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using api.DTOs.Subject;
    using api.Services;

    [ApiController]
    [Route("api/[controller]")]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectsController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        // [HttpGet]
        // public async Task<ActionResult<IEnumerable<SubjectDto>>> GetAll()
        // {
        //     var subjects = await _subjectService.GetAllSubjectsAsync();
        //     return Ok(subjects);
        // }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SubjectDto>>> GetAll([FromQuery] string userId)
        {
            var categories = await _subjectService.GetSubjectsByUserAsync(userId);
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SubjectDto>> GetById(int id)
        {
            var subject = await _subjectService.GetSubjectAsync(id);
            return Ok(subject);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<SubjectDto>>> GetByCategory(int categoryId)
        {
            var subjects = await _subjectService.GetSubjectsByCategoryAsync(categoryId);
            return Ok(subjects);
        }

        [HttpPost]
        public async Task<ActionResult<SubjectDto>> Create(CreateSubjectRequest request)
        {
            var subject = await _subjectService.CreateSubjectAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = subject.Id }, subject);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateSubjectRequest request)
        {
            await _subjectService.UpdateSubjectAsync(id, request);
            var updatedSubject = await _subjectService.GetSubjectAsync(id);
            return Ok(updatedSubject);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _subjectService.DeleteSubjectAsync(id);
            return NoContent();
        }
    }
}
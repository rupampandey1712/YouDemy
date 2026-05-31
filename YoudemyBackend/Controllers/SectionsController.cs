using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YoudemyBackend.Data;
using YoudemyBackend.DTOs.Courses;
using YoudemyBackend.Models;
using YoudemyBackend.Repositories;

namespace YoudemyBackend.Controllers
{
    [ApiController]
    public class SectionsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public SectionsController(IUnitOfWork uow) => _uow = uow;

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost("api/courses/{courseId:guid}/sections")]
        public async Task<IActionResult> Create(Guid courseId, CreateSectionDto dto)
        {
            if (!await _uow.Courses.AnyAsync(c => c.Id == courseId)) return NotFound();
            var section = new Section { Id = Guid.NewGuid(), CourseId = courseId, Title = dto.Title, Order = dto.Order };
            _uow.Sections.Add(section);
            await _uow.SaveChangesAsync();
            return Ok(section);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPut("api/sections/{sectionId:guid}")]
        public async Task<IActionResult> Update(Guid sectionId, CreateSectionDto dto)
        {
            var section = await _uow.Sections.GetByIdAsync(sectionId);
            if (section is null) return NotFound();
            section.Title = dto.Title;
            section.Order = dto.Order;
            await _uow.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpDelete("api/sections/{sectionId:guid}")]
        public async Task<IActionResult> Delete(Guid sectionId)
        {
            var section = await _uow.Sections.GetByIdAsync(sectionId);
            if (section is null) return NotFound();
            _uow.Sections.Remove(section);
            await _uow.SaveChangesAsync();
            return NoContent();
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YoudemyBackend.Data;
using YoudemyBackend.DTOs.Courses;
using YoudemyBackend.Models;
using YoudemyBackend.Repositories;
using YoudemyBackend.Services;
using YoudemyBackend.DTOs.YouTube;

namespace YoudemyBackend.Controllers
{
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly YouTubeService _youtube;

        public LessonsController(IUnitOfWork uow, YouTubeService youtube)
        {
            _uow = uow;
            _youtube = youtube;
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost("api/courses/{courseId:guid}/sections/{sectionId:guid}/lessons")]
        public async Task<IActionResult> Create(Guid courseId, Guid sectionId, CreateLessonDto dto)
        {
            if (!await _uow.Sections.AnyAsync(s => s.CourseId == courseId && s.Id == sectionId)) return NotFound();
            var metadata = await _youtube.GetMetadataAsync(new YouTubeMetadataRequest { Url = dto.YouTubeUrl });
            var lesson = new Lesson
            {
                Id = Guid.NewGuid(),
                CourseId = courseId,
                SectionId = sectionId,
                Title = string.IsNullOrWhiteSpace(metadata.Title) ? dto.Title : metadata.Title,
                Description = dto.Description,
                YouTubeUrl = dto.YouTubeUrl,
                YouTubeVideoId = metadata.VideoId,
                YouTubeThumbnailUrl = metadata.ThumbnailUrl,
                DurationSeconds = metadata.DurationSeconds,
                Order = dto.Order
            };
            _uow.Lessons.Add(lesson);
            await _uow.SaveChangesAsync();
            return Ok(lesson);
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPut("api/lessons/{lessonId:guid}")]
        public async Task<IActionResult> Update(Guid lessonId, CreateLessonDto dto)
        {
            var lesson = await _uow.Lessons.GetByIdAsync(lessonId);
            if (lesson is null) return NotFound();
            var metadata = await _youtube.GetMetadataAsync(new YouTubeMetadataRequest { Url = dto.YouTubeUrl });
            lesson.Title = dto.Title;
            lesson.Description = dto.Description;
            lesson.YouTubeUrl = dto.YouTubeUrl;
            lesson.YouTubeVideoId = metadata.VideoId;
            lesson.YouTubeThumbnailUrl = metadata.ThumbnailUrl;
            lesson.DurationSeconds = metadata.DurationSeconds ?? lesson.DurationSeconds;
            lesson.Order = dto.Order;
            lesson.UpdatedAt = DateTime.UtcNow;
            await _uow.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpDelete("api/lessons/{lessonId:guid}")]
        public async Task<IActionResult> Delete(Guid lessonId)
        {
            var lesson = await _uow.Lessons.GetByIdAsync(lessonId);
            if (lesson is null) return NotFound();
            lesson.IsDeleted = true;
            await _uow.SaveChangesAsync();
            return NoContent();
        }
    }
}

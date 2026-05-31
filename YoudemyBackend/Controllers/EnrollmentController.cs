using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using YoudemyBackend.Data;
using YoudemyBackend.DTOs;
using YoudemyBackend.Models;
using YoudemyBackend.Repositories;
using YoudemyBackend.Services;

namespace YoudemyBackend.Controllers
{
    [Authorize]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly ProgressService _progress;

        public EnrollmentController(IUnitOfWork uow, ProgressService progress)
        {
            _uow = uow;
            _progress = progress;
        }

        [HttpPost("api/courses/{courseId:guid}/enroll")]
        public async Task<IActionResult> Enroll(Guid courseId)
        {
            var userId = CurrentUserId();
            if (!await _uow.Courses.AnyAsync(c => c.Id == courseId && c.Status == CourseStatus.Published)) return NotFound();
            if (!await _uow.Enrollments.AnyAsync(e => e.UserId == userId && e.CourseId == courseId))
            {
                _uow.Enrollments.Add(new Enrollment { Id = Guid.NewGuid(), UserId = userId, CourseId = courseId });
                var course = await _uow.Courses.GetByIdAsync(courseId);
                if (course is not null) course.EnrolledCount += 1;
                await _uow.SaveChangesAsync();
            }
            return Ok(await _progress.GetProgressAsync(userId, courseId));
        }

        [HttpGet("api/me/enrollments")]
        public async Task<IActionResult> Mine([FromServices] CourseQueryService courses)
        {
            var userId = CurrentUserId();
            var enrolledIds = await _uow.Enrollments.Query().Where(e => e.UserId == userId).Select(e => e.CourseId).ToListAsync();
            var list = await courses.CoursesWithGraph().Where(c => enrolledIds.Contains(c.Id)).ToListAsync();
            return Ok(list.Select(courses.ToDto));
        }

        [HttpPost("api/progress/complete-lesson")]
        public async Task<IActionResult> Complete(CompleteLessonRequest request)
        {
            return Ok(await _progress.CompleteLessonAsync(CurrentUserId(), request.CourseId, request.LessonId));
        }

        [HttpGet("api/progress/{courseId:guid}")]
        public async Task<IActionResult> Progress(Guid courseId)
        {
            return Ok(await _progress.GetProgressAsync(CurrentUserId(), courseId));
        }

        private Guid CurrentUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}

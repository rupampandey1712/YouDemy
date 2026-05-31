using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using YoudemyBackend.Data;
using YoudemyBackend.DTOs.Courses;
using YoudemyBackend.Models;
using YoudemyBackend.Repositories;
using YoudemyBackend.Services;

namespace YoudemyBackend.Controllers
{
    [ApiController]
    [Route("api/courses")]
    public class CoursesController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly CourseQueryService _courses;

        public CoursesController(IUnitOfWork uow, CourseQueryService courses)
        {
            _uow = uow;
            _courses = courses;
        }

        [HttpGet]
        public async Task<IActionResult> GetCourses([FromQuery] CourseListQuery query)
        {
            var courses = _uow.Courses.Query();
            if (!User.IsInRole("Admin") && !User.IsInRole("Instructor"))
            {
                courses = courses.Where(c => c.Status == CourseStatus.Published);
            }
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.ToLower();
                courses = courses.Where(c => c.Title.ToLower().Contains(term) || c.Description.ToLower().Contains(term) || c.Tags.Any(t => t.Tag.ToLower().Contains(term)));
            }
            if (query.CategoryId.HasValue) courses = courses.Where(c => c.CategoryId == query.CategoryId);
            if (query.Level.HasValue) courses = courses.Where(c => c.Level == query.Level);
            if (query.MinRating.HasValue) courses = courses.Where(c => c.RatingAverage >= query.MinRating);
            if (!string.IsNullOrWhiteSpace(query.Topic)) courses = courses.Where(c => c.Tags.Any(t => t.Tag == query.Topic));

            var list = await _courses.CoursesWithGraph().Where(c => courses.Select(x => x.Id).Contains(c.Id)).OrderByDescending(c => c.UpdatedAt).ToListAsync();
            var mapped = list.Select(_courses.ToDto).Where(c => !query.MaxDurationSeconds.HasValue || c.DurationSeconds <= query.MaxDurationSeconds).ToList();
            return Ok(mapped);
        }

        [HttpGet("{slug}")]
        public async Task<IActionResult> GetCourse(string slug)
        {
            var course = await _uow.Courses.GetBySlugWithGraphAsync(slug);
            if (course is null) return NotFound();
            if (course.Status != CourseStatus.Published && !User.IsInRole("Admin") && !User.IsInRole("Instructor")) return NotFound();
            return Ok(_courses.ToDto(course));
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateCourse(CreateCourseDto dto)
        {
            var userId = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null) return Unauthorized();

            var baseSlug = CourseQueryService.Slugify(dto.Title);
            var slug = baseSlug;
            var suffix = 2;
            while (await _uow.Courses.QueryWithGraph(includeDeleted: true).AnyAsync(c => c.Slug == slug))
            {
                slug = $"{baseSlug}-{suffix++}";
            }

            var course = new Course
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                ShortDescription = dto.ShortDescription,
                Description = dto.Description,
                CategoryId = dto.CategoryId,
                InstructorId = Guid.Parse(userId),
                Slug = slug,
                Status = CourseStatus.Draft,
                Level = dto.Level,
                Language = dto.Language,
                ThumbnailUrl = dto.ThumbnailUrl
            };

            _uow.Courses.Add(course);
            foreach (var tag in dto.Tags.Where(t => !string.IsNullOrWhiteSpace(t)).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                _uow.CourseTags.Add(new CourseTag { Id = Guid.NewGuid(), CourseId = course.Id, Tag = tag.Trim().ToLowerInvariant() });
            }
            await _uow.SaveChangesAsync();
            return Ok(_courses.ToDto((await _uow.Courses.GetByIdWithGraphAsync(course.Id))!));
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCourse(Guid id, UpdateCourseDto dto)
        {
            var course = await _uow.Courses.Query().Include(c => c.Tags).FirstOrDefaultAsync(c => c.Id == id);
            if (course is null) return NotFound();
            if (!CanEdit(course)) return Forbid();

            course.Title = dto.Title;
            course.ShortDescription = dto.ShortDescription;
            course.Description = dto.Description;
            course.CategoryId = dto.CategoryId;
            course.Language = dto.Language;
            course.Level = dto.Level;
            course.ThumbnailUrl = dto.ThumbnailUrl;
            course.UpdatedAt = DateTime.UtcNow;
            if (dto.Status.HasValue && User.IsInRole("Admin")) course.Status = dto.Status.Value;

            _uow.CourseTags.RemoveRange(course.Tags);
            foreach (var tag in dto.Tags.Where(t => !string.IsNullOrWhiteSpace(t)).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                _uow.CourseTags.Add(new CourseTag { Id = Guid.NewGuid(), CourseId = course.Id, Tag = tag.Trim().ToLowerInvariant() });
            }
            await _uow.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCourse(Guid id)
        {
            var course = await _uow.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (course is null) return NotFound();
            if (!CanEdit(course)) return Forbid();
            course.IsDeleted = true;
            course.UpdatedAt = DateTime.UtcNow;
            await _uow.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "Instructor,Admin")]
        [HttpPost("{id:guid}/publish")]
        public async Task<IActionResult> SubmitForReview(Guid id)
        {
            var course = await _uow.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (course is null) return NotFound();
            if (!CanEdit(course)) return Forbid();
            course.Status = CourseStatus.PendingReview;
            await _uow.SaveChangesAsync();
            return Ok(course.Status);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:guid}/approve")]
        public async Task<IActionResult> Approve(Guid id) => await SetStatus(id, CourseStatus.Published);

        [Authorize(Roles = "Admin")]
        [HttpPost("{id:guid}/reject")]
        public async Task<IActionResult> Reject(Guid id) => await SetStatus(id, CourseStatus.Rejected);

        private bool CanEdit(Course course)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return User.IsInRole("Admin") || (userId is not null && course.InstructorId == Guid.Parse(userId));
        }

        private async Task<IActionResult> SetStatus(Guid id, CourseStatus status)
        {
            var course = await _uow.Courses.FirstOrDefaultAsync(c => c.Id == id);
            if (course is null) return NotFound();
            course.Status = status;
            course.UpdatedAt = DateTime.UtcNow;
            await _uow.SaveChangesAsync();
            return Ok(new { course.Id, course.Status });
        }
    }
}

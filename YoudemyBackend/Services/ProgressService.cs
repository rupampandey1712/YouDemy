using Microsoft.EntityFrameworkCore;
using YoudemyBackend.Data;
using YoudemyBackend.DTOs;
using YoudemyBackend.Models;
using YoudemyBackend.Repositories;

namespace YoudemyBackend.Services
{
    public class ProgressService
    {
        private readonly IUnitOfWork _uow;

        public ProgressService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ProgressResponse> CompleteLessonAsync(Guid userId, Guid courseId, Guid lessonId)
        {
            var enrollment = await _uow.Enrollments.FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);
            if (enrollment is null)
            {
                enrollment = new Enrollment { Id = Guid.NewGuid(), UserId = userId, CourseId = courseId };
                _uow.Enrollments.Add(enrollment);
            }

            var exists = await _uow.CompletedLessons.AnyAsync(c => c.UserId == userId && c.LessonId == lessonId);
            if (!exists)
            {
                _uow.CompletedLessons.Add(new CompletedLesson
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    CourseId = courseId,
                    LessonId = lessonId
                });
            }

            enrollment.LastLessonId = lessonId;
            enrollment.UpdatedAt = DateTime.UtcNow;
            await _uow.SaveChangesAsync();
            return await GetProgressAsync(userId, courseId);
        }

        public async Task<ProgressResponse> GetProgressAsync(Guid userId, Guid courseId)
        {
            var total = await _uow.Lessons.Query().CountAsync(l => l.CourseId == courseId);
            var completed = await _uow.CompletedLessons.Query()
                .Where(c => c.UserId == userId && c.CourseId == courseId)
                .Select(c => c.LessonId)
                .ToListAsync();
            var enrollment = await _uow.Enrollments.FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);
            var percent = total == 0 ? 0 : Math.Round((double)completed.Count / total * 100, 2);
            if (enrollment is not null && Math.Abs(enrollment.ProgressPercent - percent) > 0.01)
            {
                enrollment.ProgressPercent = percent;
                enrollment.UpdatedAt = DateTime.UtcNow;
                await _uow.SaveChangesAsync();
            }

            return new ProgressResponse
            {
                CourseId = courseId,
                ProgressPercent = percent,
                LastLessonId = enrollment?.LastLessonId,
                CompletedLessonIds = completed
            };
        }
    }
}

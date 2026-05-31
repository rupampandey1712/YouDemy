using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using YoudemyBackend.Agents;
using YoudemyBackend.Data;
using YoudemyBackend.DTOs;
using YoudemyBackend.Models;
using YoudemyBackend.Repositories;
using YoudemyBackend.Services;

namespace YoudemyBackend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/ai")]
    public class AiController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly TutorAgent _tutor;
        private readonly QuizAgent _quiz;
        private readonly SummaryAgent _summary;
        private readonly RecommendationAgent _recommendation;
        private readonly LearningPathAgent _learningPath;
        private readonly ProgressCoachAgent _coach;
        private readonly CourseQueryService _courses;

        public AiController(IUnitOfWork uow, TutorAgent tutor, QuizAgent quiz, SummaryAgent summary, RecommendationAgent recommendation, LearningPathAgent learningPath, ProgressCoachAgent coach, CourseQueryService courses)
        {
            _uow = uow;
            _tutor = tutor;
            _quiz = quiz;
            _summary = summary;
            _recommendation = recommendation;
            _learningPath = learningPath;
            _coach = coach;
            _courses = courses;
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat(AiChatRequest request)
        {
            var context = await BuildLessonContext(request.CourseId, request.LessonId, request.Message);
            var answer = await _tutor.RunAsync(context, HttpContext.RequestAborted);
            var conversation = await SaveConversation(request, answer);
            return Ok(new AiTextResponse { ConversationId = conversation.Id, Content = answer });
        }

        [HttpPost("summarize-lesson")]
        public async Task<IActionResult> Summarize(LessonAiRequest request)
        {
            var context = await BuildLessonContext(null, request.LessonId, null, request.Format);
            var result = await _summary.RunAsync(context, HttpContext.RequestAborted);
            var lesson = await _uow.Lessons.GetByIdAsync(request.LessonId);
            if (lesson is not null)
            {
                lesson.AiSummary = result;
                lesson.UpdatedAt = DateTime.UtcNow;
                await _uow.SaveChangesAsync();
            }
            return Ok(new AiTextResponse { Content = result });
        }

        [HttpPost("generate-flashcards")]
        public async Task<IActionResult> Flashcards(LessonAiRequest request)
        {
            var context = await BuildLessonContext(null, request.LessonId, null, "flashcards");
            return Ok(new AiTextResponse { Content = await _summary.RunAsync(context, HttpContext.RequestAborted) });
        }

        [HttpPost("generate-quiz")]
        public async Task<IActionResult> GenerateQuiz(LessonAiRequest request)
        {
            var context = await BuildLessonContext(null, request.LessonId, null);
            var result = await _quiz.RunAsync(context, HttpContext.RequestAborted);
            return Ok(new AiTextResponse { Content = result });
        }

        [HttpPost("recommend-courses")]
        public async Task<IActionResult> Recommend(RecommendCoursesRequest request)
        {
            var catalog = await CatalogJson();
            var result = await _recommendation.RunAsync(new CourseCatalogContext(request.Goal, request.SkillLevel, catalog, request.Interests), HttpContext.RequestAborted);
            return Ok(new AiTextResponse { Content = result });
        }

        [HttpPost("create-learning-path")]
        public async Task<IActionResult> LearningPath(LearningPathRequest request)
        {
            var catalog = await CatalogJson();
            var result = await _learningPath.RunAsync(new CourseCatalogContext(request.Goal, request.SkillLevel, catalog), HttpContext.RequestAborted);
            return Ok(new AiTextResponse { Content = result });
        }

        [HttpPost("progress-coach")]
        public async Task<IActionResult> ProgressCoach([FromBody] Guid courseId)
        {
            var userId = CurrentUserId();
            var user = await _uow.Users.GetByIdAsync(userId);
            var course = await _uow.Courses.GetByIdWithGraphAsync(courseId);
            if (course is null) return NotFound();
            var enrollment = await _uow.Enrollments.FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);
            var completedLessonIds = await _uow.CompletedLessons.Query().Where(c => c.UserId == userId && c.CourseId == courseId).Select(c => c.LessonId).ToListAsync();
            var completed = course.Sections.SelectMany(s => s.Lessons).Where(l => completedLessonIds.Contains(l.Id)).Select(l => l.Title).ToList();
            var lastLesson = course.Sections.SelectMany(s => s.Lessons).FirstOrDefault(l => l.Id == enrollment?.LastLessonId)?.Title;
            var result = await _coach.RunAsync(new ProgressContext(user?.Name ?? "Student", course.Title, enrollment?.ProgressPercent ?? 0, completed, lastLesson, null), HttpContext.RequestAborted);
            return Ok(new AiTextResponse { Content = result });
        }

        private async Task<LessonContext> BuildLessonContext(Guid? courseId, Guid? lessonId, string? question, string? format = null)
        {
            var lesson = lessonId.HasValue
                ? await _uow.Lessons.Query().Include(l => l.Course).FirstOrDefaultAsync(l => l.Id == lessonId)
                : null;
            var resolvedCourse = lesson?.Course ?? (courseId.HasValue ? await _uow.Courses.GetByIdAsync(courseId.Value) : null);
            var notes = lesson is null
                ? null
                : string.Join("\n", await _uow.Notes.Query().Where(n => n.UserId == CurrentUserId() && n.LessonId == lesson.Id).Select(n => n.Content).ToListAsync());
            return new LessonContext(
                resolvedCourse?.Title ?? "Unknown course",
                lesson?.Title ?? "Unknown lesson",
                lesson?.Description,
                lesson?.AiSummary,
                notes,
                question,
                format);
        }

        private async Task<AiConversation> SaveConversation(AiChatRequest request, string answer)
        {
            var userId = CurrentUserId();
            var conversation = request.ConversationId.HasValue
                ? await _uow.AiConversations.Query().Include(c => c.Messages).FirstOrDefaultAsync(c => c.Id == request.ConversationId && c.UserId == userId)
                : null;
            if (conversation is null)
            {
                conversation = new AiConversation { Id = Guid.NewGuid(), UserId = userId, CourseId = request.CourseId, LessonId = request.LessonId };
                _uow.AiConversations.Add(conversation);
            }
            conversation.Messages.Add(new AiMessage { Id = Guid.NewGuid(), Role = AiMessageRole.User, Content = request.Message });
            conversation.Messages.Add(new AiMessage { Id = Guid.NewGuid(), Role = AiMessageRole.Assistant, Content = answer });
            conversation.UpdatedAt = DateTime.UtcNow;
            await _uow.SaveChangesAsync();
            return conversation;
        }

        private async Task<string> CatalogJson()
        {
            var courses = await _courses.CoursesWithGraph().Where(c => c.Status == CourseStatus.Published).ToListAsync();
            return JsonSerializer.Serialize(courses.Select(c => new { c.Id, c.Title, c.ShortDescription, c.Level, Category = c.Category?.Name, Tags = c.Tags.Select(t => t.Tag) }));
        }

        private Guid CurrentUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}

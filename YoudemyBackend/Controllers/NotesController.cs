using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using YoudemyBackend.Data;
using YoudemyBackend.DTOs;
using YoudemyBackend.Models;
using YoudemyBackend.Repositories;

namespace YoudemyBackend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/notes")]
    public class NotesController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public NotesController(IUnitOfWork uow) => _uow = uow;

        [HttpPost]
        public async Task<IActionResult> Create(UpsertNoteRequest request)
        {
            var note = new Note
            {
                Id = Guid.NewGuid(),
                UserId = CurrentUserId(),
                CourseId = request.CourseId,
                LessonId = request.LessonId,
                Content = request.Content
            };
            _uow.Notes.Add(note);
            await _uow.SaveChangesAsync();
            return Ok(ToDto(note));
        }

        [HttpGet("lesson/{lessonId:guid}")]
        public async Task<IActionResult> ByLesson(Guid lessonId)
        {
            var userId = CurrentUserId();
            var notes = await _uow.Notes.Query().Where(n => n.UserId == userId && n.LessonId == lessonId).OrderByDescending(n => n.UpdatedAt).ToListAsync();
            return Ok(notes.Select(ToDto));
        }

        [HttpPut("{noteId:guid}")]
        public async Task<IActionResult> Update(Guid noteId, UpsertNoteRequest request)
        {
            var note = await _uow.Notes.FirstOrDefaultAsync(n => n.Id == noteId && n.UserId == CurrentUserId());
            if (note is null) return NotFound();
            note.Content = request.Content;
            note.UpdatedAt = DateTime.UtcNow;
            await _uow.SaveChangesAsync();
            return Ok(ToDto(note));
        }

        [HttpDelete("{noteId:guid}")]
        public async Task<IActionResult> Delete(Guid noteId)
        {
            var note = await _uow.Notes.FirstOrDefaultAsync(n => n.Id == noteId && n.UserId == CurrentUserId());
            if (note is null) return NotFound();
            _uow.Notes.Remove(note);
            await _uow.SaveChangesAsync();
            return NoContent();
        }

        private Guid CurrentUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private static NoteResponse ToDto(Note note) => new()
        {
            Id = note.Id,
            CourseId = note.CourseId,
            LessonId = note.LessonId,
            Content = note.Content,
            CreatedAt = note.CreatedAt,
            UpdatedAt = note.UpdatedAt
        };
    }
}

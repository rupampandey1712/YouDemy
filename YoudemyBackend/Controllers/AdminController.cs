using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YoudemyBackend.Data;
using YoudemyBackend.Repositories;

namespace YoudemyBackend.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public AdminController(IUnitOfWork uow) => _uow = uow;

        [HttpGet]
        public async Task<IActionResult> Analytics()
        {
            return Ok(new
            {
                users = await _uow.Users.Query().CountAsync(),
                courses = await _uow.Courses.QueryWithGraph(includeDeleted: true).CountAsync(),
                publishedCourses = await _uow.Courses.Query().CountAsync(),
                enrollments = await _uow.Enrollments.Query().CountAsync(),
                quizAttempts = await _uow.QuizAttempts.Query().CountAsync()
            });
        }

        [HttpGet("users")]
        public async Task<IActionResult> Users()
        {
            return Ok(await _uow.Users.Query().OrderByDescending(u => u.CreatedAt).Select(u => new { u.Id, u.Name, u.Email, u.Role, u.CreatedAt }).ToListAsync());
        }

        [HttpGet("courses")]
        public async Task<IActionResult> Courses()
        {
            return Ok(await _uow.Courses.QueryWithGraph(includeDeleted: true).OrderByDescending(c => c.UpdatedAt).Select(c => new { c.Id, c.Title, c.Status, c.Instructor!.Name, c.EnrolledCount, c.IsDeleted }).ToListAsync());
        }
    }
}

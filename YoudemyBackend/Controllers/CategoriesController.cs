using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YoudemyBackend.Data;
using YoudemyBackend.Models;
using YoudemyBackend.Repositories;
using YoudemyBackend.Services;

namespace YoudemyBackend.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public CategoriesController(IUnitOfWork uow) => _uow = uow;

        [HttpGet]
        public async Task<IActionResult> All() => Ok(await _uow.Categories.Query().OrderBy(c => c.Name).ToListAsync());

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            category.Id = Guid.NewGuid();
            category.Slug = CourseQueryService.Slugify(string.IsNullOrWhiteSpace(category.Slug) ? category.Name : category.Slug);
            _uow.Categories.Add(category);
            await _uow.SaveChangesAsync();
            return Ok(category);
        }
    }
}

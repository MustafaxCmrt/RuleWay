using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApiProject.Data;
using MyApiProject.Dtos;
using MyApiProject.Entities;

namespace MyApiProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _context.Categories.ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CategoryDTo dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest("Kategori adı boş olamaz.");
            }

            var cat = new Category
            {
                Name = dto.Name,
                MinStock = dto.MinStock
            };

            _context.Categories.Add(cat);
            await _context.SaveChangesAsync();

            return Ok(cat);
        }
    }
}
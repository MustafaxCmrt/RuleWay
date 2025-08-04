using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApiProject.Data;
using MyApiProject.Dtos;
using MyApiProject.Entities;

namespace MyApiProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProductsController(AppDbContext c)
        {
            _context = c;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _context.Products.Include(m => m.Category).ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Post(ProductDto p)
        {
            if (p.Title == null || p.Title.Length > 200)
            {
                return BadRequest("title boş ya da uzun");
            }

            var cat = await _context.Categories.FirstOrDefaultAsync(m => m.Id == p.CategoryId);
            if (cat == null)
            {
                return BadRequest("kategori yok");
            }

            var publish = false;
            if (p.Stock >= cat.MinStock)
            {
                publish = true;
            }

            var pr = new Product();
            pr.Title = p.Title;
            pr.Description = p.Description;
            pr.StockAmount = p.Stock;
            pr.CategoryId = p.CategoryId;
            pr.IsPublished = publish;

            _context.Products.Add(pr);
            await _context.SaveChangesAsync();

            return Ok(pr);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductDto dto)
        {
            var p = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
            if (p == null)
            {
                return NotFound();
            }

            if (dto.Title == null || dto.Title.Length > 200)
            {
                return BadRequest();
            }

            var c = await _context.Categories.FindAsync(dto.CategoryId);
            if (c == null)
            {
                return BadRequest("kategori yok");
            }

            bool yayindaMi = dto.Stock >= c.MinStock;

            p.Title = dto.Title;
            p.Description = dto.Description;
            p.StockAmount = dto.Stock;
            p.CategoryId = dto.CategoryId;
            p.IsPublished = yayindaMi;

            await _context.SaveChangesAsync();
            return Ok(p);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var urun = await _context.Products.FindAsync(id);
            if (urun == null)
            {
                return NotFound("ürün yok");
            }

            _context.Products.Remove(urun);
            await _context.SaveChangesAsync();
            return Ok(" Ürün silindi");
        }

        [HttpPost("filter")]
        public async Task<IActionResult> Filtre(ProductFilterDto f)
        {
            var q = _context.Products.Include(m => m.Category).AsQueryable();

            if (!string.IsNullOrEmpty(f.Keyword))
            {
                q = q.Where(p =>
                    p.Title.Contains(f.Keyword) ||
                    (p.Description != null && p.Description.Contains(f.Keyword)) ||
                    (p.Category != null && p.Category.Name.Contains(f.Keyword)));
            }

            if (f.MinStock.HasValue)
            {
                q = q.Where(m => m.StockAmount >= f.MinStock.Value);
            }

            if (f.MaxStock.HasValue)
            {
                q = q.Where(m => m.StockAmount <= f.MaxStock.Value);
            }

            var sonuc = await q.ToListAsync();
            return Ok(sonuc);
        }
    }
}
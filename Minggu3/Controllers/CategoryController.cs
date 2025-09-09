using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Minggu3.Data;
using Minggu3.DTO;
using Minggu3.Entities;

namespace Minggu3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context) {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var categories = await _context.Categories.ToListAsync();
                return Ok(new
                {
                    Status = true,
                    Message = "Category berhasil ditampilkan",
                    Data = categories
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = false,
                    Message = ex.Message,
                    Data = ex.StackTrace
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDTO categoryDTO)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {

                var checkCategory = await _context.Categories.Where( c => c.Name == categoryDTO.Name ).FirstOrDefaultAsync();
                if (checkCategory != null)
                {
                    return BadRequest(new
                    {
                        Status = false,
                        Message = "Kategori tersebut sudah ada di database, tidak boleh sama"
                    });
                }

                var newCategory = new Category
                {
                    Name = categoryDTO.Name,
                    Description = categoryDTO.Description,
                };

                _context.Add(newCategory);
                await _context.SaveChangesAsync();

                return Ok(newCategory);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDTO categoryDTO)
        {
            try
            {
                var category = await _context.Categories.FindAsync(id);
                if (category == null)
                {
                    return NotFound(new
                    {
                        Status = false,
                        Message = "Caegory tidak ditemukan"
                    });
                }
                category.Name = categoryDTO.Name;
                category.Description = categoryDTO.Description;

                _context.Update(category);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = true,
                    Data = category
                });
            }catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var category = await _context.Categories.FindAsync(id);
                if (category == null)
                {
                    return BadRequest(new
                    {
                        Status = false,
                        Message = "Category tidak ditemukan"
                    });
                }

                _context.Remove(category);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = true,
                    Message = "Category berhasil dihapus"
                });

            }
            catch(Exception ex)
            {
                return BadRequest(new
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }
    }
}

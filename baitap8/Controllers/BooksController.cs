using BookAPI.Data;
using BookAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly BookDbContext _context;
        private readonly IWebHostEnvironment _env;

        public BooksController(BookDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: api/books
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _context.Books.Include(b => b.Category).ToListAsync();
            return Ok(books);
        }

        // GET: api/books/search?keyword=abc
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword = "")
        {
            var books = await _context.Books
                .Include(b => b.Category)
                .Where(b => b.Title.Contains(keyword) || b.Author!.Contains(keyword))
                .ToListAsync();
            return Ok(books);
        }

        // GET: api/books/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _context.Books.Include(b => b.Category)
                                           .FirstOrDefaultAsync(b => b.BookID == id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        // POST: api/books  (multipart/form-data)
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] BookFormDto dto)
        {
            // ✅ Validate CategoryID tồn tại
            if (!dto.CategoryID.HasValue)
            {
                return BadRequest(new { message = "Vui lòng chọn CategoryID!" });
            }

            var categoryExists = await _context.Categories.FindAsync(dto.CategoryID);
            if (categoryExists == null)
            {
                var availableCats = await _context.Categories.Select(c => new { c.CategoryID, c.CategoryName }).ToListAsync();
                return BadRequest(new
                {
                    message = $"CategoryID {dto.CategoryID} không tồn tại!",
                    availableCategories = availableCats
                });
            }

            string? imagePath = null;

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                // Tạo thư mục nếu chưa có
                var folder = Path.Combine(_env.WebRootPath ?? "wwwroot", "Content", "ImageBooks");
                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.ImageFile.FileName);
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.ImageFile.CopyToAsync(stream);
                }

                // ✅ Lưu path tương đối để serve static file
                imagePath = "/Content/ImageBooks/" + fileName;
            }

            var book = new Book
            {
                Title = dto.Title?.Trim(),
                Author = dto.Author?.Trim(),
                Price = dto.Price,
                Description = dto.Description?.Trim(),
                CategoryID = dto.CategoryID,
                ImagePath = imagePath
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return Ok(book);
        }

        // PUT: api/books/5  (application/json)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Book updated)
        {
            // ✅ Validate CategoryID tồn tại
            if (updated.CategoryID.HasValue)
            {
                var categoryExists = await _context.Categories.FindAsync(updated.CategoryID);
                if (categoryExists == null)
                {
                    return BadRequest(new { message = $"CategoryID {updated.CategoryID} không tồn tại!" });
                }
            }

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            book.Title = updated.Title?.Trim() ?? book.Title;
            book.Author = updated.Author?.Trim() ?? book.Author;
            book.Price = updated.Price ?? book.Price;
            book.Description = updated.Description?.Trim() ?? book.Description;
            book.CategoryID = updated.CategoryID ?? book.CategoryID;

            if (!string.IsNullOrEmpty(updated.ImagePath))
                book.ImagePath = updated.ImagePath;

            await _context.SaveChangesAsync();
            return Ok(book);
        }

        // DELETE: api/books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            // ✅ Xóa file ảnh nếu có
            if (!string.IsNullOrEmpty(book.ImagePath))
            {
                try
                {
                    var relativePath = book.ImagePath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
                    var filePath = Path.Combine(_env.WebRootPath ?? "wwwroot", relativePath);

                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
                catch
                {
                    // Log lỗi nếu cần, nhưng không throw để vẫn xóa được book
                }
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa thành công" });
        }
    }

    // DTO dùng để nhận form-data có kèm file ảnh
    public class BookFormDto
    {
        public string Title { get; set; } = "";
        public string? Author { get; set; }
        public decimal? Price { get; set; }
        public string? Description { get; set; }
        public int? CategoryID { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
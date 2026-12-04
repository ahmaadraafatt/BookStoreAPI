using BookStoreAPI.Data;
using BookStoreAPI.DTOs;
using BookStoreAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> CreateBook([FromBody] CreateBookDTO bookdto)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == bookdto.CategoryId);
            if (!categoryExists)
            {
                return BadRequest("Invalid category ID");
            }
            var book = new Book
            {
                Title = bookdto.Title,
                Description = bookdto.Description,
                Price = bookdto.Price,
                CategoryId = bookdto.CategoryId,
                PublishedDate = bookdto.PublishedDate
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetBookById), new { id = book.BookId }, book);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await _context.Books.AsNoTracking().ToListAsync();
            return Ok(books);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] UpdateBookDTO bookdto)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == bookdto.CategoryId);
            if (!categoryExists)
            {
                return BadRequest("Invalid category ID");
            }
            book.Title = bookdto.Title;
            book.Description = bookdto.Description;
            book.Price = bookdto.Price;
            book.CategoryId = bookdto.CategoryId;
            book.PublishedDate = bookdto.PublishedDate;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

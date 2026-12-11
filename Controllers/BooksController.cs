using BookStoreAPI.Data;
using BookStoreAPI.DTOs;
using BookStoreAPI.DTOs.BookAuthorsDTO;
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
        [HttpPost("{id}/authors")]
        public async Task<IActionResult> AddAuthorsToBook(int id, [FromBody] AddAuthorsToBookDTO addAuthorsDto)
        {
            var authorIds = addAuthorsDto.AuthorIds.Distinct().ToList();
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            var authors = await _context.Authors.Where(a => authorIds.Contains(a.AuthorId)).ToListAsync();
            if (authors.Count != authorIds.Count)
            {
                return BadRequest("One or more author IDs are invalid");
            }
            var existingAuthorIds = await _context.BookAuthors
                .Where(ba => ba.BookId == id)
                .Select(ba => ba.AuthorId)
                .ToListAsync();
            var newBookAuthors = new List<BookAuthor>();

            foreach (var author in authors)
            {
                if (!existingAuthorIds.Contains(author.AuthorId))
                {
                    newBookAuthors.Add(new BookAuthor
                    {
                        BookId = id,
                        AuthorId = author.AuthorId
                    });
                }
            }

            if (newBookAuthors.Count == 0)
            {
                return Conflict("All authors are already assigned to this book.");
            }

            _context.BookAuthors.AddRange(newBookAuthors);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpGet("{id}/authors")]
        public async Task<IActionResult> GetAuthorsByBookId(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            var authors = await _context.BookAuthors
                .AsNoTracking()
                .Where(ba => ba.BookId == id)
                .Select(ba => ba.Author)
                .ToListAsync();
            return Ok(authors);
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchBooks(string? nameOfBook, decimal? minPrice, decimal? maxPrice, int? categoryId, int pageNumber = 1, int pageSize = 10)
        {
            var query = _context.Books.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(nameOfBook))
            {
                query = query.Where(b => b.Title.Contains(nameOfBook));
            }
            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
            {
                return BadRequest("Minimum price cannot exceed maximum price.");
            }
            if (minPrice.HasValue)
            {
                query = query.Where(b => b.Price >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(b => b.Price <= maxPrice.Value);
            }
            if (categoryId.HasValue)
            {
                query = query.Where(b => b.CategoryId == categoryId.Value);
            }
            if (pageNumber < 1 || pageSize < 1)
            {
                return BadRequest("Page number and page size must be greater than 0.");
            }
            if (pageSize > 100)
            {
                return BadRequest("Page size cannot exceed 100.");
            }
            var totalCount = await query.CountAsync();
            query = query.OrderBy(b => b.BookId);
            query = query.Skip((pageNumber - 1) * pageSize)
                         .Take(pageSize);
            var books = await query.ToListAsync();
            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            return Ok(new { books, totalCount, pageNumber, pageSize, totalPages });
        }
        [HttpDelete("{id}/authors/{authorId}")]
        public async Task<IActionResult> RemoveAuthorFromBook(int id, int authorId)
        {
            var bookAuthor = await _context.BookAuthors
                .FirstOrDefaultAsync(ba => ba.BookId == id && ba.AuthorId == authorId);
            if (bookAuthor == null)
            {
                return NotFound();
            }
            _context.BookAuthors.Remove(bookAuthor);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

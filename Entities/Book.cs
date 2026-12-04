using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.Entities
{
    public class Book
    {
        public int BookId { get; set; }
        [Required]
        [StringLength(200)]
        public string Title { get; set; }
        [StringLength(500)]
        public string? Description { get; set; }
        [Required]
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public DateTime? PublishedDate { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.Entities
{
    public class Author
    {
        public int AuthorId { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        public string? Bio { get; set; }
        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    }
}

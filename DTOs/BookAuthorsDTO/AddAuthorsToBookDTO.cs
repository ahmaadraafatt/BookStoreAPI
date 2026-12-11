using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.DTOs.BookAuthorsDTO
{
    public class AddAuthorsToBookDTO
    {
        [Required]
        [MinLength(1, ErrorMessage = "At least one author ID must be provided.")]
        public List<int> AuthorIds { get; set; } = new();
    }
}
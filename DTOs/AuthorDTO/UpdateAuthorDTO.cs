using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.DTOs.AuthorDTO
{
    public class UpdateAuthorDTO
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(1000)]
        public string? Bio { get; set; }
    }
}

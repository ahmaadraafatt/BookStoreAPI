using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.DTOs
{
    public class CreateBookDTO
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; }
        [StringLength(500)]
        public string? Description { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be a positive integer.")]
        public int CategoryId { get; set; }
        public DateTime? PublishedDate { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.DTOs.CategoryDTO
{
    public class UpdateCategoryDTO
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
    }
}

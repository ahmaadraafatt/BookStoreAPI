using System.ComponentModel.DataAnnotations;

namespace BookStoreAPI.DTOs.CategoryDTO
{
    public class CreateCategoryDTO
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
    }
}

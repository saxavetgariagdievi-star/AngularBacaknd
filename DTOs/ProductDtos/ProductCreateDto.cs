using System.ComponentModel.DataAnnotations;

namespace RestorantApi.DTOs.ProductDtos
{
    public class ProductCreateDto
    {
        [Required(ErrorMessage = "Product Name is required.")]
        [MaxLength(100, ErrorMessage = "Product Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;
        [MaxLength(500, ErrorMessage = "Product Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;
        [Range(0, 100000, ErrorMessage = "Price must be between 0 and 100,000.")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "MenuId is required.")]
        public int MenuId { get; set; }
        public bool IsActive { get; set; }
    }
}
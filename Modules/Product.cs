using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestorantApi.Modules
{
    public class Product
    {
        public int Id { get; set; } // Auto-increment üçün EF Core default olaraq OK

        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(100, ErrorMessage = "Product Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Product Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        [Range(0, 100000, ErrorMessage = "Price must be between 0 and 100,000.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "MenuId is required.")]
        public int MenuId { get; set; } // <- MenuId əvvəl IsActive-dən sonra gəlməlidir

        public bool IsActive { get; set; } = true; // <- doğru tipi boolean

        public Menu Menu { get; set; } = null!;
    }
}
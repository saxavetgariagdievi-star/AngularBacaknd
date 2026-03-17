using System.ComponentModel.DataAnnotations;

namespace RestorantApi.DTOs.MenuDtos
{
    public class MenuUpdateDto
    {
        [Required(ErrorMessage = "Menu Name is required.")]
        [MaxLength(100, ErrorMessage = "Menu Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Menu Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

}
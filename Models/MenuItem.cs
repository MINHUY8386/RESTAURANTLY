using System.ComponentModel.DataAnnotations;

namespace RestaurantlyMvc.Models
{
    public class MenuItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên món")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [StringLength(50)]
        public string Price { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mô tả")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = "starters"; // starters | salads | specialty

        [Required(ErrorMessage = "Vui lòng chọn hình ảnh")]
        public string ImageUrl { get; set; } = string.Empty;

        // Extra feature: soft "featured" flag not present in the tutorial, used on homepage highlights
        public bool IsFeatured { get; set; }

        public static readonly Dictionary<string, string> CategoryLabels = new()
        {
            { "starters", "Khai vị" },
            { "salads", "Salad" },
            { "specialty", "Đặc sản" }
        };
    }
}

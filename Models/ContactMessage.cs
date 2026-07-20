using System.ComponentModel.DataAnnotations;

namespace RestaurantlyMvc.Models
{
    public enum ContactMessageStatus
    {
        Unread,
        Read,
        Replied
    }

    public class ContactMessage
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ContactMessageStatus Status { get; set; } = ContactMessageStatus.Unread;

        // Extra feature: store admin reply text + timestamp (the tutorial has no reply system)
        public string? ReplyText { get; set; }
        public DateTime? RepliedAt { get; set; }
    }
}

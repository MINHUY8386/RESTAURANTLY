using System.ComponentModel.DataAnnotations;

namespace RestaurantlyMvc.Models.ViewModels
{
    public class PreOrderLineInput
    {
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }
    }

    public class BookTableViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên của bạn")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn ngày")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Vui lòng chọn giờ")]
        [DataType(DataType.Time)]
        public TimeSpan Time { get; set; }

        [Range(1, 100, ErrorMessage = "Số người phải lớn hơn 0")]
        public int Guests { get; set; } = 1;

        public string? Message { get; set; }

        public string TableLocation { get; set; } = "Bất kỳ";

        public string PreOrderMode { get; set; } = "later"; // later | preorder

        // "menuItemId:quantity,menuItemId:quantity"
        public string? PreOrderItemsRaw { get; set; }

        public List<MenuItem> AllMenuItems { get; set; } = new();
    }

    public record BankAppLink(string AppName, string Url);

    public class PaymentViewModel
    {
        public Reservation Reservation { get; set; } = new();
        public string Method { get; set; } = "qr"; // qr | card
        public string QrImageUrl { get; set; } = string.Empty;
        public string RestaurantName { get; set; } = "Restaurantly";
        public string BankCode { get; set; } = string.Empty;
        public string BankAccountNumber { get; set; } = string.Empty;
        public string BankAccountName { get; set; } = string.Empty;
        public List<BankAppLink> BankAppDeeplinks { get; set; } = new();
    }
}

using System.ComponentModel.DataAnnotations;

namespace RestaurantlyMvc.Models
{
    public enum ReservationStatus
    {
        Pending,
        Confirmed,
        Completed,
        Cancelled
    }

    public enum PreOrderMode
    {
        Later,
        PreOrder
    }

    public class Reservation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn ngày")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn giờ")]
        public TimeSpan Time { get; set; }

        [Range(1, 100, ErrorMessage = "Số khách phải lớn hơn 0")]
        public int Guests { get; set; }

        public string? Message { get; set; }

        public string TableLocation { get; set; } = "Bất kỳ";

        public PreOrderMode PreOrderMode { get; set; } = PreOrderMode.Later;

        public List<ReservationPreOrderItem> PreOrderItems { get; set; } = new();

        public decimal DepositAmount { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

        public bool IsPaid { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Extra feature: link a reservation to a registered customer account (nullable = guest booking)
        public int? UserAccountId { get; set; }
        public UserAccount? UserAccount { get; set; }
    }

    public class ReservationPreOrderItem
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public Reservation? Reservation { get; set; }

        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}

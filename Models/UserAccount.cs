using System.ComponentModel.DataAnnotations;

namespace RestaurantlyMvc.Models
{
    public enum UserRole
    {
        Customer,
        Staff,
        Admin
    }

    public enum UserStatus
    {
        Active,
        Blocked
    }

    public class UserAccount
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [StringLength(30)]
        public string Phone { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.Customer;

        public UserStatus Status { get; set; } = UserStatus.Active;

        public int TotalReservations { get; set; }

        public decimal TotalSpent { get; set; }

        // Stored as salted hash (extra security feature vs. the plaintext password in the tutorial)
        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;

        // True when this account was auto-created from a guest booking (no password set by the user yet).
        // Registering later with the same email "claims"/upgrades this account instead of being blocked.
        public bool IsGuestAccount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

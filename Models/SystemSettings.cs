using System.ComponentModel.DataAnnotations;

namespace RestaurantlyMvc.Models
{
    public class SystemSettings
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string RestaurantName { get; set; } = "Restaurantly";

        [Required, StringLength(250)]
        public string Address { get; set; } = "75 Hàng Bông, Quận Hoàn Kiếm, Hà Nội";

        [Required, StringLength(50)]
        public string Phone { get; set; } = "024 3938 1234";

        [Required, EmailAddress]
        public string Email { get; set; } = "lienhe@restaurantly.vn";

        public string OpenHours { get; set; } = "Thứ Hai - Thứ Bảy:\n11:00 Sáng - 23:00 Tối";

        public string? FacebookUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? TwitterUrl { get; set; }

        // Extra feature: configurable deposit rate per guest (VND)
        [Range(0, 10_000_000)]
        public decimal DepositPerGuest { get; set; } = 200000;

        // Real bank account used to generate the VietQR payment code on the Payment page.
        // BankCode must be a VietQR bank short-code (e.g. "bidv", "vcb", "mbbank"...).
        [Required, StringLength(30)]
        public string BankCode { get; set; } = "bidv";

        [Required, StringLength(30)]
        public string BankAccountNumber { get; set; } = "8893420561";

        [Required, StringLength(100)]
        public string BankAccountName { get; set; } = "LE NGUYEN MINH HUY";
    }
}

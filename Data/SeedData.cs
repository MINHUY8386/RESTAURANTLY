using RestaurantlyMvc.Models;

namespace RestaurantlyMvc.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            db.Database.EnsureCreated();

            if (!db.SystemSettings.Any())
            {
                db.SystemSettings.Add(new SystemSettings
                {
                    RestaurantName = "Restaurantly",
                    Address = "75 Hàng Bông, Quận Hoàn Kiếm, Hà Nội",
                    Phone = "024 3938 1234",
                    Email = "lienhe@restaurantly.vn",
                    OpenHours = "Thứ Hai - Thứ Bảy:\n11:00 Sáng - 23:00 Tối",
                    FacebookUrl = "https://facebook.com/restaurantly.vn",
                    InstagramUrl = "https://instagram.com/restaurantly.vn",
                    TwitterUrl = "https://x.com/restaurantly_vn",
                    DepositPerGuest = 200000,
                    BankCode = "bidv",
                    BankAccountNumber = "8893420561",
                    BankAccountName = "LE NGUYEN MINH HUY"
                });
            }

            if (!db.MenuItems.Any())
            {
                db.MenuItems.AddRange(
                    new MenuItem { Name = "Súp tôm hùm", Price = "120.000đ", Description = "Món súp tôm hùm thơm ngon với kem tươi", Category = "starters", ImageUrl = "https://images.unsplash.com/photo-1604152135912-04a022e23696?q=80&w=200&auto=format&fit=crop" },
                    new MenuItem { Name = "Bánh mì bơ tỏi", Price = "50.000đ", Description = "Bánh mì nướng giòn rụm với bơ và tỏi", Category = "starters", ImageUrl = "https://images.unsplash.com/photo-1509440159596-0249088772ff?q=80&w=200&auto=format&fit=crop" },
                    new MenuItem { Name = "Chả cua", Price = "150.000đ", Description = "Chả cua chiên giòn phục vụ kèm sốt tartar", Category = "starters", ImageUrl = "https://images.unsplash.com/photo-1621852004158-f3bc188ace2d?q=80&w=200&auto=format&fit=crop" },
                    new MenuItem { Name = "Salad Caesar", Price = "90.000đ", Description = "Salad tươi mát với sốt Caesar đặc trưng", Category = "salads", ImageUrl = "https://images.unsplash.com/photo-1550304943-4f24f54ddde9?q=80&w=200&auto=format&fit=crop" },
                    new MenuItem { Name = "Gà nướng kiểu Ý", Price = "200.000đ", Description = "Gà nướng với phô mai provolone và pesto đỏ", Category = "specialty", ImageUrl = "https://images.unsplash.com/photo-1432139555190-58524dae6a55?q=80&w=200&auto=format&fit=crop", IsFeatured = true },
                    new MenuItem { Name = "Salad Hy Lạp", Price = "95.000đ", Description = "Rau bina tươi, xà lách romaine, cà chua và oliu", Category = "salads", ImageUrl = "https://images.unsplash.com/photo-1540189549336-e6e99c3679fe?q=80&w=200&auto=format&fit=crop" },
                    new MenuItem { Name = "Bò bít tết", Price = "350.000đ", Description = "Thịt bò nướng thượng hạng kèm khoai tây chiên", Category = "specialty", ImageUrl = "https://images.unsplash.com/photo-1600891964092-4316c288032e?q=80&w=200&auto=format&fit=crop", IsFeatured = true },
                    new MenuItem { Name = "Mì Ý hải sản", Price = "250.000đ", Description = "Mì Ý sốt cà chua với hải sản tươi sống", Category = "specialty", ImageUrl = "https://images.unsplash.com/photo-1563379926898-05f4575a45d8?q=80&w=200&auto=format&fit=crop" },
                    new MenuItem { Name = "Salad cá ngừ", Price = "110.000đ", Description = "Cá ngừ tươi trộn với rau xanh và sốt mè rang", Category = "salads", ImageUrl = "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?q=80&w=200&auto=format&fit=crop" },
                    new MenuItem { Name = "Cá hồi nướng", Price = "280.000đ", Description = "Cá hồi nướng kèm sốt chanh leo chua ngọt", Category = "specialty", ImageUrl = "https://images.unsplash.com/photo-1485921325833-c519f76c4927?q=80&w=200&auto=format&fit=crop" },
                    new MenuItem { Name = "Súp nấm truffle", Price = "180.000đ", Description = "Súp kem nấm thơm lừng hương truffle", Category = "starters", ImageUrl = "https://images.unsplash.com/photo-1547592166-23ac45744acd?q=80&w=200&auto=format&fit=crop" },
                    new MenuItem { Name = "Tôm cuộn bacon", Price = "160.000đ", Description = "Tôm sú cuộn thịt ba chỉ xông khói áp chảo", Category = "starters", ImageUrl = "https://images.unsplash.com/photo-1559742811-822873691fc8?q=80&w=200&auto=format&fit=crop" }
                );
            }

            if (!db.StaffItems.Any())
            {
                db.StaffItems.AddRange(
                    new StaffItem { Name = "Nguyễn Văn A", Position = "Bếp trưởng", Email = "a.nguyen@example.com", Phone = "0901234567", ImageUrl = "https://images.unsplash.com/photo-1577219491135-ce391730fb2c?q=80&w=200&auto=format&fit=crop" },
                    new StaffItem { Name = "Trần Thị B", Position = "Quản lý nhà hàng", Email = "b.tran@example.com", Phone = "0912345678", ImageUrl = "https://images.unsplash.com/photo-1583394838336-acd977736f90?q=80&w=200&auto=format&fit=crop" }
                );
            }

            if (!db.UserAccounts.Any())
            {
                var salt = PasswordHasher.GenerateSalt();
                db.UserAccounts.Add(new UserAccount
                {
                    Name = "Quản trị viên",
                    Email = "admin@restaurantly.vn",
                    Phone = "0999888777",
                    Role = UserRole.Admin,
                    Status = UserStatus.Active,
                    PasswordSalt = salt,
                    PasswordHash = PasswordHasher.Hash("admin123", salt)
                });
            }

            db.SaveChanges();
        }
    }
}

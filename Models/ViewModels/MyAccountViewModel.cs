using RestaurantlyMvc.Models;

namespace RestaurantlyMvc.Models.ViewModels
{
    public class MyAccountViewModel
    {
        public UserAccount CurrentUser { get; set; } = new();
        public List<Reservation> Reservations { get; set; } = new();
        public List<ContactMessage> Messages { get; set; } = new();
    }
}

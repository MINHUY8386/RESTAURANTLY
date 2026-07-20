namespace RestaurantlyMvc.Models.ViewModels
{
    public class RevenuePoint
    {
        public string Label { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int OrderCount { get; set; }
    }

    public class RevenueDataResult
    {
        public List<RevenuePoint> Points { get; set; } = new();
        public decimal Total { get; set; }
        public int TotalOrders { get; set; }
    }
}

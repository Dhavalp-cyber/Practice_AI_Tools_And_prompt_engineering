namespace PatelFashionHub.Models
{
    public class Cart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        
        public decimal Subtotal => Items.Sum(item => item.Subtotal);
        
        public decimal ShippingCost => Subtotal > 500 ? 0 : 50; // Free shipping over 500
        
        public decimal Tax => Subtotal * 0.10m; // 10% tax
        
        public decimal Total => Subtotal + ShippingCost + Tax;
        
        public int TotalItems => Items.Sum(item => item.Quantity);
    }
}

namespace E_Commerce.Models
{
    public class Order
    {

            public int Id { get; set; }
            public int UserId { get; set; }
            public User User { get; set; }
            public decimal Total { get; set; }
            public string Status { get; set; } = "Pending"; // Pending, Shipped, Delivered
            public DateTime CreatedAt { get; set; } = DateTime.Now;
            public List<OrderItem> OrderItems { get; set; }
        }

        public class OrderItem
        {
            public int Id { get; set; }
            public int OrderId { get; set; }
            public Order Order { get; set; }
            public int ProductId { get; set; }
            public Product Product { get; set; }
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }
}

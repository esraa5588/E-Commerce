
namespace E_Commerce.DAL
{
    public class Product : IAuditEntity
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Count { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public ICollection<CartItem> CartItems { get; set; } = new HashSet<CartItem>();

        public ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }
}

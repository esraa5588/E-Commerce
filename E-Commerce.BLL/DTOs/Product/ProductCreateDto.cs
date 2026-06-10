namespace E_Commerce.BLL
{
    public class ProductCreateDto
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public decimal Price { get; set; }
        public int Count { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
    }
}
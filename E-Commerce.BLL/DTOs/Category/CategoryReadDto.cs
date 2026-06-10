namespace E_Commerce.BLL
{
    public class CategoryReadDto
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? ImageUrl { get; set; }
       // public ICollection<ProductReadDto> Products { get; set; } = new HashSet<ProductReadDto>();
    }
}
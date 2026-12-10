namespace WebApplication1.Application.DTO
{
    public record ProductDto
    {
        public string Name { get; init; } = "";
        public decimal Price { get; init; }
        public int Stock { get; init; }
        public bool IsActive { get; init; }
    }
}

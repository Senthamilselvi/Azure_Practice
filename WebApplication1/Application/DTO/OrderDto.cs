namespace WebApplication1.Application.DTO
{
    public record OrderDto
    {
        public int ProductId { get; init; }
        public int Quantity { get; init; }
        public decimal TotalPrice { get; set; }
        public string PaymentMode { get; init; } = "";
    }
}

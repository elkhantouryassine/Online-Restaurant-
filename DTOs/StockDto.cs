namespace RestautAppFinal.DTOs
{
    public class StockDto
    {
        public string Product { get; set; } = null!;
        public string? Description { get; set; }
        public int Quantity { get; set; }
        public byte[]? Image { get; set; }
        public decimal? Price { get; set; }
    }
}

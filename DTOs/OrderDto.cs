namespace RestautAppFinal.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public bool IsTakeaway { get; set; }
        public decimal Price { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string DishName { get; set; } = null!;
    }
}

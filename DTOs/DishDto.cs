using RestautAppFinal.DTOs;
using System.ComponentModel.DataAnnotations;

namespace RestautAppFinal.DTOs
{
    public class DishDto
    {
        [Required]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public byte[]? Image { get; set; }
        public decimal Price { get; set; }
        public bool IsPromotion { get; set; }

        public List<DishProductDto> Ingredients { get; set; } = new();
    }
}

using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RestautAppFinal.DTOs
{
    public class TaskDto
    {
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Description { get; set; }
        public int UserId { get; set; }

        [BindNever]
        [ValidateNever]
        public string? UserName { get; set; }
        public string State { get; set; } = "todo";
    }
}

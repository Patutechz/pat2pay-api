using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Card
{
    public class UpdateCardStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty; // Active, Blocked
    }
}
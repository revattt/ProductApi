using System.ComponentModel.DataAnnotations;

namespace ProductApi.Dtos
{
    public class UpdateOrderStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;

    }
}

using System.ComponentModel.DataAnnotations;

namespace RoomsBooking.Requests;

public class CreateServiceRequest
{
    [Required(ErrorMessage = "Назва послуги обов'язкова")]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Ціна повинна бути більше 0")]
    public decimal Price { get; set; }
}

public class CreateRoomRequest
{
    [Required(ErrorMessage = "Назва залу обов'язкова")]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(1, 10000, ErrorMessage = "Місткість повинна бути від 1 до 10000 осіб")]
    public int Capacity { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Годинна ставка повинна бути більше 0")]
    public decimal HourlyRate { get; set; }

    public List<CreateServiceRequest> Services { get; set; } = new();
}

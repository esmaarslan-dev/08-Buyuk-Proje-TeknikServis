using System.ComponentModel.DataAnnotations;

namespace TeknikServis.Entities.DTOs;

public class TicketCreateDto
{
    [Required(ErrorMessage = "Arıza açıklaması zorunludur.")]
    [MinLength(10, ErrorMessage = "Arıza açıklaması en az 10 karakter olmalıdır.")]
    public string ProblemDescription {get; set;} = string.Empty;

    [Required]
    public int DeviceId {get; set;}
}
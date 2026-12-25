using System.ComponentModel.DataAnnotations;

namespace TeknikServis.Entities.DTOs;

public class DeviceCreateDto
{
    [Required(ErrorMessage = "Marka alanı zorunludur.")]
    public string Brand {get; set;} = string.Empty;

    [Required(ErrorMessage = "Model alanı zorunludur.")]
    public string Model {get; set;} = string.Empty;

    [Required(ErrorMessage = "Seri numarası zorunludur.")]
    public string SerialNumber {get; set;} = string.Empty;

    [Required]
    public int UserId {get; set;}
}
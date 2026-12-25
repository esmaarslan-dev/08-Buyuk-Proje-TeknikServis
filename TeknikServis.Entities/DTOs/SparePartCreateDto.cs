using System.ComponentModel.DataAnnotations;

namespace TeknikServis.Entities.DTOs;

public class SparePartCreateDto
{
    [Required(ErrorMessage = "Parça adı zorunludur.")]
    public string PartName {get; set;} = string.Empty;

    [Required(ErrorMessage = "Parça kodu zorunludur.")]
    public string PartCode {get; set;} = string.Empty;

    [Range(0, 100000, ErrorMessage = "Stok adedi 0 veya daha büyük olmalıdır.")]
    public int Stockquantity {get; set;}

    [Range(0.01, 1000000, ErrorMessage = "Birim fiyat 0'dan büyük olmalıdır.")]
    public decimal UnitPrice {get; set;}
}
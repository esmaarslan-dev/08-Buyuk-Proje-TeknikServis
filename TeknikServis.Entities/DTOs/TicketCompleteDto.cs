using System.ComponentModel.DataAnnotations;

namespace TeknikServis.Entities.DTOs;

public class TicketCompleteDto
{
    [Range(0, 1000000, ErrorMessage = "servis ücreti 0 veya daha büyük olmalıdır.")]
    public decimal ServiceFee {get; set;}

    public int? SparePartId {get; set;}
}
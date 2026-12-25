using TeknikServis.Entities;
using TeknikServis.Entities.DTOs;

namespace TeknikServis.Business.Abstract;

public interface ISparePartService
{
    Task<SparePart> AddSparePartAsync(SparePartCreateDto dto);
    Task<List<SparePart>> GetAllActivePartsAsync();
}
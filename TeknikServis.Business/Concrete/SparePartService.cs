using Microsoft.EntityFrameworkCore;
using TeknikServis.Business.Abstract;
using TeknikServis.DataAccess;
using TeknikServis.Entities;
using TeknikServis.Entities.DTOs;

namespace TeknikServis.Business.Concrete;

public class SparePartService : ISparePartService
{
    private readonly AppDbContext _context;

    public SparePartService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SparePart> AddSparePartAsync(SparePartCreateDto dto)
    {
        bool codeExists = await _context.SpareParts.AnyAsync(p => p.PartCode == dto.PartCode && p.IsActive);
        if (codeExists)
        throw new InvalidOperationException("Bu parça kodu zaten stokta kayıtlı. ");

        var part = new SparePart
        {
            PartName = dto.PartName,
            PartCode = dto.PartCode,
            StockQuantity = dto.Stockquantity,
            UnitPrice = dto.UnitPrice
        };

        await _context.SpareParts.AddAsync(part);
        await _context.SaveChangesAsync();
        return part;
    }

    public async Task<List<SparePart>> GetAllActivePartsAsync()
    {
        return await _context.SpareParts
        .Where(p => p.IsActive)
        .ToListAsync();
    }
}
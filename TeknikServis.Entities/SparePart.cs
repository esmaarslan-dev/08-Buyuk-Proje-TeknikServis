namespace TeknikServis.Entities;

public class SparePart : BaseEntity
{
    public string PartName {get; set;} = string.Empty;
    public string PartCode {get; set;} = string.Empty;
    public int StockQuantity {get; set;}
    public decimal UnitPrice {get; set;}
}
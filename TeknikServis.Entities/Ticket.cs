namespace TeknikServis.Entities;

public class Ticket : BaseEntity
{
    public string ProblemDescription {get; set;} = string.Empty;
    public string Status {get; set;} = "Pending";
    public decimal ServiceFee {get; set;}

    public int DeviceId {get; set;}
    public Device? Device {get; set;}

    public int? SparePartId {get; set;}
    public SparePart? SparePart {get; set;}
}